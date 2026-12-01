using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace XSSocket.Tests;

/// <summary>
/// A stand-in for XSOverlay's WebSocket API server. It accepts one client and exposes the raw JSON that client sends.
/// </summary>
public sealed class FakeXSOverlay : IAsyncDisposable
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    private readonly WebApplication _app;
    private readonly Channel<JsonElement> _received = Channel.CreateUnbounded<JsonElement>();
    private readonly TaskCompletionSource<WebSocket> _connected = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TaskCompletionSource _closed = new(TaskCreationOptions.RunContinuationsAsynchronously);

    private FakeXSOverlay(WebApplication app) => _app = app;

    /// <summary>The port the server listens on.</summary>
    public int Port { get; private set; }

    /// <summary>The <c>client</c> query parameter of the connection.</summary>
    public string? ClientName { get; private set; }

    public static async Task<FakeXSOverlay> StartAsync()
    {
        var port = FreePort();
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        // Like XSOverlay, listen on both IPv4 and IPv6 loopback so "localhost" connects immediately.
        builder.WebHost.ConfigureKestrel(options => options.ListenLocalhost(port));

        var app = builder.Build();
        var server = new FakeXSOverlay(app);
        app.UseWebSockets();
        app.Run(server.HandleAsync);
        await app.StartAsync();

        server.Port = port;
        return server;
    }

    private static int FreePort()
    {
        var listener = new TcpListener(IPAddress.IPv6Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    /// <summary>The next message the client sent, as raw JSON.</summary>
    public async Task<JsonElement> ReceiveAsync()
    {
        using var timeout = new CancellationTokenSource(Timeout);
        return await _received.Reader.ReadAsync(timeout.Token);
    }

    /// <summary>The next message's <c>jsonData</c>, parsed.</summary>
    public static JsonElement JsonData(JsonElement message) =>
        JsonDocument.Parse(message.GetProperty("jsonData").GetString()!).RootElement;

    /// <summary>Sends a message the way XSOverlay does: <c>jsonData</c> is a JSON string inside the envelope.</summary>
    public async Task SendAsync(string command, object? data = null, string? raw = null)
    {
        var socket = await _connected.Task.WaitAsync(Timeout);
        var envelope = new
        {
            sender = "xsoverlay",
            target = ClientName,
            command,
            jsonData = data switch
            {
                null => null,
                string json => json,
                _ => JsonSerializer.Serialize(data),
            },
            rawData = raw,
        };
        await socket.SendAsync(JsonSerializer.SerializeToUtf8Bytes(envelope), WebSocketMessageType.Text, true, CancellationToken.None);
    }

    /// <summary>Sends raw text as a message.</summary>
    public async Task SendRawAsync(string text)
    {
        var socket = await _connected.Task.WaitAsync(Timeout);
        await socket.SendAsync(Encoding.UTF8.GetBytes(text), WebSocketMessageType.Text, true, CancellationToken.None);
    }

    /// <summary>Closes the connection from the server side.</summary>
    public async Task CloseAsync()
    {
        var socket = await _connected.Task.WaitAsync(Timeout);
        await socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None);
        await _closed.Task.WaitAsync(Timeout);
    }

    private async Task HandleAsync(HttpContext context)
    {
        if (!context.WebSockets.IsWebSocketRequest)
        {
            context.Response.StatusCode = 404;
            return;
        }

        ClientName = context.Request.Query["client"];
        using var socket = await context.WebSockets.AcceptWebSocketAsync();
        _connected.TrySetResult(socket);

        var buffer = new byte[64 * 1024];
        using var content = new MemoryStream();
        try
        {
            while (socket.State is WebSocketState.Open or WebSocketState.CloseSent)
            {
                content.SetLength(0);
                WebSocketReceiveResult result;
                do
                {
                    result = await socket.ReceiveAsync(buffer, context.RequestAborted);
                    if (result.MessageType == WebSocketMessageType.Close)
                        return;
                    content.Write(buffer, 0, result.Count);
                } while (!result.EndOfMessage);

                await _received.Writer.WriteAsync(JsonDocument.Parse(content.ToArray()).RootElement.Clone());
            }
        }
        catch (Exception e) when (e is WebSocketException or OperationCanceledException)
        {
        }
        finally
        {
            _closed.TrySetResult();
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _app.StopAsync();
        await _app.DisposeAsync();
    }
}
