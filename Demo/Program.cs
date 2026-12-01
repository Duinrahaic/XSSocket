namespace Demo;

using XSSocket;
using XSSocket.Models;

public static class Program
{
    public static async Task Main()
    {
        await using var xso = new XSClient("Demo");

        xso.StateChanged += state => Console.WriteLine($"State: {state}");
        xso.ReceiveError += (command, error) => Console.WriteLine($"Could not handle {command}: {error.Message}");
        xso.DateTimeUpdated += time => Console.WriteLine($"{time.Date} {time.Time} (session {time.CurrentSessionLength})");
        xso.DeviceInformationUpdated += devices =>
        {
            foreach (var device in devices)
                Console.WriteLine($"{device.FriendlyName ?? device.Name}: {device.Battery:0}%{(device.Charging ? " charging" : "")}");
        };
        xso.ThemeUpdated += theme => Console.WriteLine($"Accent: #{theme.Accent}");
        xso.SettingsUpdated += settings => Console.WriteLine($"Dark theme: {settings.UseDarkTheme}");
        xso.RuntimePerformanceUpdated += perf => Console.WriteLine($"CPU {perf.Cpu.Load:0}% GPU {perf.Gpu.Load:0}% {perf.Framerate:0} fps");
        xso.NotificationShown += notification => Console.WriteLine($"Notification: {notification.Title}");
        xso.SteamAvatarUpdated += png => File.WriteAllBytes("avatar.png", png);

        await xso.ConnectAsync();

        await xso.SendNotificationAsync(new XSNotification
        {
            Title = "Hello from XSSocket",
            Content = "This is a test notification.",
            Timeout = 5,
            AudioPath = "default",
            SourceApp = xso.ClientName,
        });

        await xso.RequestSteamAvatarAsync(XSAvatarSize.Large);
        await xso.SubscribeAsync(
            XSSubscriptionTag.DateAndTime,
            XSSubscriptionTag.DeviceInformation,
            XSSubscriptionTag.Theme,
            XSSubscriptionTag.Settings,
            XSSubscriptionTag.Performance,
            XSSubscriptionTag.Notifications);

        Console.WriteLine("Listening. Press Enter to quit.");
        Console.ReadLine();

        await xso.UnsubscribeAsync();
    }
}
