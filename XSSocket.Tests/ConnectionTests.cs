using System.Net.WebSockets;
using XSSocket.Models;

namespace XSSocket.Tests;

/// <summary>
/// Connection lifecycle and error handling.
/// </summary>
public sealed class ConnectionTests : XSClientTest
{
    [Fact]
    public void Client_connects_with_its_name_in_the_query()
    {
        Assert.Equal(ClientName, Server.ClientName);
        Assert.True(Client.IsConnected);
        Assert.Equal(WebSocketState.Open, Client.State);
    }

    [Fact]
    public async Task Client_names_are_escaped_in_the_url()
    {
        await using var server = await FakeXSOverlay.StartAsync();
        await using var client = new XSClient("My App & Co", server.Port);
        await client.ConnectAsync();

        Assert.Equal("My App & Co", server.ClientName);
    }

    [Fact]
    public async Task Server_closing_the_connection_is_reported()
    {
        var state = await Raised<WebSocketState>(h => Client.StateChanged += h, Server.CloseAsync);

        Assert.Equal(WebSocketState.Closed, state);
        Assert.False(Client.IsConnected);
    }

    [Fact]
    public async Task Sending_after_disconnecting_throws()
    {
        await Client.DisconnectAsync();

        Assert.Equal(WebSocketState.None, Client.State);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Client.RecenterAsync());
    }

    [Fact]
    public async Task Connecting_twice_throws()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() => Client.ConnectAsync());
    }

    [Fact]
    public async Task Client_can_reconnect_after_disconnecting()
    {
        await Client.DisconnectAsync();
        await Client.ConnectAsync();
        await Client.RecenterAsync();

        var message = await Server.ReceiveAsync();
        Assert.Equal("Recenter", message.GetProperty("command").GetString());
    }

    [Fact]
    public async Task Connecting_to_a_closed_port_throws()
    {
        int port;
        await using (var server = await FakeXSOverlay.StartAsync())
            port = server.Port;

        await using var client = new XSClient(ClientName, port);
        await Assert.ThrowsAsync<WebSocketException>(() => client.ConnectAsync());
        Assert.Equal(WebSocketState.None, client.State);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Client_name_is_required(string name)
    {
        Assert.ThrowsAny<ArgumentException>(() => new XSClient(name));
    }

    [Fact]
    public async Task Malformed_payloads_raise_ReceiveError_and_keep_the_connection()
    {
        Client.ThemeUpdated += _ => { }; // Payloads are only parsed when someone listens.
        var (command, error) = await Raised<(string, Exception)>(
            h => Client.ReceiveError += (c, e) => h((c, e)),
            () => Server.SendAsync("UpdateTheme", "not json"));

        Assert.Equal("UpdateTheme", command);
        Assert.IsAssignableFrom<System.Text.Json.JsonException>(error);
        Assert.True(Client.IsConnected);

        var time = await Raised<XSDateTime>(h => Client.DateTimeUpdated += h, () => Server.SendAsync(
            "UpdateDateTime", """{"Time":"1","Date":"2","CurrentSessionLength":"3"}"""));
        Assert.Equal("1", time.Time);
    }

    [Fact]
    public async Task Payloads_nobody_listens_to_are_not_parsed()
    {
        var errors = 0;
        Client.ReceiveError += (_, _) => errors++;
        await Server.SendAsync("UpdateTheme", "not json");

        await Raised<bool>(h => Client.LayoutModeUpdated += h, () => Server.SendAsync("UpdateLayoutModeState", raw: "True"));
        Assert.Equal(0, errors);
    }

    [Fact]
    public async Task Messages_that_are_not_json_raise_ReceiveError()
    {
        var (command, _) = await Raised<(string, Exception)>(
            h => Client.ReceiveError += (c, e) => h((c, e)),
            () => Server.SendRawAsync("this is not an envelope"));

        Assert.Equal("", command);
        Assert.True(Client.IsConnected);
    }

    [Fact]
    public async Task A_throwing_event_handler_raises_ReceiveError_and_keeps_the_connection()
    {
        Client.LayoutModeUpdated += _ => throw new InvalidOperationException("handler bug");

        var (command, error) = await Raised<(string, Exception)>(
            h => Client.ReceiveError += (c, e) => h((c, e)),
            () => Server.SendAsync("UpdateLayoutModeState", raw: "True"));

        Assert.Equal("UpdateLayoutModeState", command);
        Assert.Equal("handler bug", error.Message);
        Assert.True(Client.IsConnected);
    }

    [Fact]
    public async Task Sends_from_many_threads_arrive_whole()
    {
        await Task.WhenAll(Enumerable.Range(0, 50).Select(i => Task.Run(() => Client.LogAsync($"message {i}"))));

        var received = new HashSet<string>();
        for (var i = 0; i < 50; i++)
            received.Add((await Server.ReceiveAsync()).GetProperty("rawData").GetString()!);
        Assert.Equal(50, received.Count);
    }

    [Fact]
    public async Task Large_messages_are_reassembled()
    {
        var bigMap = string.Join(",", Enumerable.Range(0, 5000).Select(i => $"\"Key{i}\":\"{new string('x', 20)}\""));
        var map = await Raised<IReadOnlyDictionary<string, string>>(h => Client.LanguageMapUpdated += h, () => Server.SendAsync("UpdateLanguageMap", "{" + bigMap + "}"));

        Assert.Equal(5000, map.Count);
    }
}
