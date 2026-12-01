namespace XSSocket.Tests;

/// <summary>
/// Starts a fake XSOverlay and connects an <see cref="XSClient"/> to it for each test.
/// </summary>
public abstract class XSClientTest : IAsyncLifetime
{
    protected const string ClientName = "XSSocketTests";

    protected FakeXSOverlay Server { get; private set; } = null!;
    protected XSClient Client { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        Server = await FakeXSOverlay.StartAsync();
        Client = new XSClient(ClientName, Server.Port);
        await Client.ConnectAsync();
    }

    public async Task DisposeAsync()
    {
        await Client.DisposeAsync();
        await Server.DisposeAsync();
    }

    /// <summary>Waits for an event to be raised once and returns its argument.</summary>
    protected static async Task<T> Raised<T>(Action<Action<T>> subscribe, Func<Task> trigger)
    {
        var raised = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        subscribe(value => raised.TrySetResult(value));
        await trigger();
        return await raised.Task.WaitAsync(TimeSpan.FromSeconds(5));
    }
}
