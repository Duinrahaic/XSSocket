<div align="center">

   ![Logo](https://raw.githubusercontent.com/Duinrahaic/XSSocket/master/XSSocket/XSSocket.png)

</div>


<div align="center">

[Key Features](#key-features) •
[Pre-Requisites](#pre-requisites) •
[Installation](#installation) •
[Usage](#usage) •
[Contact & Support](#contact--support) •
[Other Projects](#other-projects) •
[License](#license)

</div>

<br>
<br>

## Key Features

<ul style="font-size: 16px;">
  <li>🔌 <strong>Full API Coverage</strong> - A method for every command XSOverlay accepts, from notifications to layouts, settings and media.</li>
  <li>📡 <strong>Typed Events</strong> - Every reply and subscription arrives as a strongly typed event, such as <code>DeviceInformationUpdated</code> or <code>SettingsUpdated</code>.</li>
  <li>🏷️ <strong>Build-Matched Versions</strong> - Versions match XSOverlay's own, <code>1.0.BuildNumber.UpdateNumber</code>. XSSocket <code>1.0.724.0</code> targets XSOverlay <code>1.0.724</code>, and <code>1.0.724.1</code> would be the next XSSocket update for that build.</li>
  <li>📦 <strong>No Dependencies</strong> - On .NET 10 and later it uses only .NET's own <code>System.Net.WebSockets</code> and <code>System.Text.Json</code>.</li>
  <li>🎮 <strong>Unity Support</strong> - Works in Unity 2021.2 and later through a .NET Standard 2.1 build.</li>
</ul>

## Pre-Requisites

- [XSOverlay](https://store.steampowered.com/app/1173510/XSOverlay/) running on the same machine.
- .NET 10 or .NET 11, or Unity 2021.2 or later.

## Installation

Available on [NuGet](https://www.nuget.org/packages/XSSocket).

```
dotnet add package XSSocket
```

In Unity, install `XSSocket` with [NuGetForUnity](https://github.com/GlitchEnzo/NuGetForUnity), which also brings in `System.Text.Json`. Events are raised on a background thread, so hand anything that touches Unity objects back to the main thread.

## Usage

```csharp
using XSSocket;
using XSSocket.Models;

await using var xso = new XSClient("MyApp");

xso.DateTimeUpdated += time => Console.WriteLine($"{time.Date} {time.Time}");
xso.DeviceInformationUpdated += devices =>
{
    foreach (var device in devices)
        Console.WriteLine($"{device.FriendlyName}: {device.Battery}%");
};

await xso.ConnectAsync();

await xso.SendNotificationAsync(new XSNotification
{
    Title = "Hello",
    Content = "From MyApp",
    Timeout = 5,
    AudioPath = "default",
});

await xso.SubscribeAsync(XSSubscriptionTag.DateAndTime, XSSubscriptionTag.DeviceInformation);
```

`Request…Async` methods reply through the matching `…Updated` event. `SubscribeAsync` sends each group's current state right away, then again on every change. `SendAsync(command, data, raw, target)` sends any command directly, and `MessageReceived` reports every message XSOverlay sends.

The `Demo` project connects, sends a notification and prints live events.

For questions about XSOverlay itself, see the [XSOverlay API documentation](https://xsoverlay.vercel.app/Developer/websocket-api/overview) or the [XSOverlay Discord](https://discord.gg/WZm9H2BJU6).

## Contact & Support

For additional support, please consider joining my Discord server [here](https://discord.gg/aZQfy6H9fA).

[![Website](https://img.shields.io/badge/Website-5A67D8?style=flat-square&logo=googlechrome&logoColor=white)](https://me.duinrahaic.app)
[![Ko-fi](https://img.shields.io/badge/Ko--fi-F16061?style=flat-square&logo=ko-fi&logoColor=white)](https://ko-fi.com/Duinrahaic)
[![X](https://img.shields.io/badge/X-000000?style=flat-square&logo=x&logoColor=white)](https://x.com/Duinrahaic)
[![Bluesky](https://img.shields.io/badge/Bluesky-00A0DC?style=flat-square&logo=bluesky&logoColor=white)](https://bsky.app/profile/duinrahaic.app)
[![GitHub](https://img.shields.io/badge/GitHub-181717?style=flat-square&logo=github&logoColor=white)](https://github.com/Duinrahaic)

## Other Projects

- [FitOSC](https://github.com/Duinrahaic/FitOSC) - An Avatar Treadmill Controller for VRChat.
- [VRCDollyManager](https://github.com/Duinrahaic/VRCDollyManager) - A Dolly Manager for VRChat.
- [VRCPictureToClipboard](https://github.com/Duinrahaic/VRCPictureToClipboard) - A tool to copy the latest picture from VRChat to your clipboard.

## License

XSSocket is licensed under the MIT License. Modify and distribute as needed.
