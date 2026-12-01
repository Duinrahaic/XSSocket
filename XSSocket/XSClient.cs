using System.Net.WebSockets;
using System.Text.Json;

namespace XSSocket;

/// <summary>
/// A client for the XSOverlay WebSocket API.
/// </summary>
public sealed partial class XSClient : IAsyncDisposable, IDisposable
{
    /// <summary>XSOverlay's default WebSocket port.</summary>
    public const int DefaultPort = 42070;

    private const int ReceiveBufferSize = 16 * 1024;

    private readonly SemaphoreSlim _sendLock = new(1, 1);
    private readonly Dictionary<string, Action<XSMessage>> _handlers;

    private ClientWebSocket? _socket;
    private CancellationTokenSource? _connection;
    private Task? _receiveLoop;

    /// <param name="clientName">
    /// The name XSOverlay routes replies to. Other applications can message this client by targeting this name.
    /// </param>
    /// <param name="port">The WebSocket port configured in XSOverlay's <c>ExternalMessageAPIConfig.json</c>.</param>
    public XSClient(string clientName, int port = DefaultPort)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(clientName);
        ArgumentOutOfRangeException.ThrowIfLessThan(port, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(port, 65535);
        ClientName = clientName;
        Port = port;
        _handlers = CreateHandlers();
    }

    /// <summary>The name this client connects as.</summary>
    public string ClientName { get; }

    /// <summary>The port this client connects to.</summary>
    public int Port { get; }

    /// <summary>The current connection state.</summary>
    public WebSocketState State => _socket?.State ?? WebSocketState.None;

    /// <summary>Whether the connection is open.</summary>
    public bool IsConnected => State == WebSocketState.Open;

    /// <summary>Raised when the connection opens or closes.</summary>
    public event Action<WebSocketState>? StateChanged;

    /// <summary>Raised for every message received, before any typed event.</summary>
    public event Action<XSMessage>? MessageReceived;

    /// <summary>Raised when a received message cannot be read, or when an event handler throws.</summary>
    public event Action<string, Exception>? ReceiveError;

    /// <summary>
    /// Connects to XSOverlay. Returns once the connection is open; messages are received in the background.
    /// </summary>
    public async Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        if (_socket is { State: WebSocketState.Open or WebSocketState.Connecting })
            throw new InvalidOperationException("The client is already connected.");

        await DisconnectAsync().ConfigureAwait(false);

        var socket = new ClientWebSocket();
        var uri = new Uri($"ws://localhost:{Port}/?client={Uri.EscapeDataString(ClientName)}");
        try
        {
            await socket.ConnectAsync(uri, cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            socket.Dispose();
            throw;
        }

        _socket = socket;
        _connection = new CancellationTokenSource();
        StateChanged?.Invoke(socket.State);
        _receiveLoop = ReceiveLoopAsync(socket, _connection.Token);
    }

    /// <summary>
    /// Closes the connection.
    /// </summary>
    public async Task DisconnectAsync()
    {
        var socket = _socket;
        var connection = _connection;
        var receiveLoop = _receiveLoop;
        if (socket is null)
            return;

        _socket = null;
        _connection = null;
        _receiveLoop = null;

        if (socket.State == WebSocketState.Open)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(2));
            try
            {
                await socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "", timeout.Token).ConfigureAwait(false);
            }
            catch (Exception e) when (e is WebSocketException or OperationCanceledException)
            {
                socket.Abort();
            }
        }

        connection?.Cancel();
        if (receiveLoop is not null)
            await receiveLoop.ConfigureAwait(false);

        socket.Dispose();
        connection?.Dispose();
    }

    /// <summary>
    /// Sends any command. Use this for commands without a dedicated method.
    /// </summary>
    /// <param name="command">The command name. See <see cref="XSCommands"/>.</param>
    /// <param name="data">Serialized into the message's <c>jsonData</c>.</param>
    /// <param name="raw">Sent as the message's <c>rawData</c>.</param>
    /// <param name="target">The recipient. See <see cref="XSTargets"/>.</param>
    /// <param name="cancellationToken">Cancels the send.</param>
    public async Task SendAsync(string command, object? data = null, string? raw = null,
        string target = XSTargets.XSOverlay, CancellationToken cancellationToken = default)
    {
        var socket = _socket;
        if (socket is not { State: WebSocketState.Open })
            throw new InvalidOperationException("The client is not connected.");

        var message = new XSMessage
        {
            Sender = ClientName,
            Target = target,
            Command = command,
            JsonData = data is null ? null : JsonSerializer.Serialize(data, data.GetType(), XSJson.Options),
            RawData = raw,
        };
        var bytes = JsonSerializer.SerializeToUtf8Bytes(message, XSJson.Options);

        await _sendLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await socket.SendAsync(bytes, WebSocketMessageType.Text, true, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _sendLock.Release();
        }
    }

    private async Task ReceiveLoopAsync(ClientWebSocket socket, CancellationToken cancellationToken)
    {
        var buffer = new byte[ReceiveBufferSize];
        using var content = new MemoryStream();
        try
        {
            while (socket.State == WebSocketState.Open)
            {
                content.SetLength(0);
                ValueWebSocketReceiveResult result;
                do
                {
                    result = await socket.ReceiveAsync(buffer.AsMemory(), cancellationToken).ConfigureAwait(false);
                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        if (socket.State == WebSocketState.CloseReceived)
                            await socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None)
                                .ConfigureAwait(false);
                        return;
                    }

                    content.Write(buffer, 0, result.Count);
                } while (!result.EndOfMessage);

                if (result.MessageType == WebSocketMessageType.Text)
                    Receive(content.GetBuffer().AsSpan(0, (int)content.Length));
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (WebSocketException)
        {
            // The connection dropped. StateChanged reports the final state below.
        }
        finally
        {
            StateChanged?.Invoke(socket.State);
        }
    }

    private void Receive(ReadOnlySpan<byte> utf8)
    {
        XSMessage? message = null;
        try
        {
            message = JsonSerializer.Deserialize<XSMessage>(utf8, XSJson.Options)
                      ?? throw new JsonException("Received a null message.");
            MessageReceived?.Invoke(message);
            if (_handlers.TryGetValue(message.Command, out var handler))
                handler(message);
        }
        catch (Exception e)
        {
            ReceiveError?.Invoke(message?.Command ?? "", e);
        }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        await DisconnectAsync().ConfigureAwait(false);
        _sendLock.Dispose();
    }

    /// <inheritdoc />
    public void Dispose() => DisposeAsync().AsTask().GetAwaiter().GetResult();
}
