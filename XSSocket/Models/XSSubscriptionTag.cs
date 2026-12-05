#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

namespace XSSocket.Models;

/// <summary>Event groups that can be subscribed to with <see cref="XSClient.SubscribeAsync"/>.</summary>
public enum XSSubscriptionTag
{
    DateAndTime,
    DeviceInformation,
    Theme,
    Themes,
    LayoutMode,
    MediaPlayer,
    KeyboardLayout,
    KeyboardState,
    Languages,
    LanguageMap,
    WindowList,
    ActiveOverlay,
    Settings,
    Performance,
    Notifications,
    DashboardState,
    SetupState,
}
