#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>The overlay whose toolbar was opened most recently.</summary>
public sealed record XSActiveOverlay
{
    /// <summary>The captured window ID, <c>-1</c> for web browser overlays, or a <c>remote:</c> device path.</summary>
    [JsonPropertyName("windowId"), JsonConverter(typeof(ScalarStringConverter))]
    public string WindowId { get; init; } = "";

    [JsonPropertyName("handle")] public long Handle { get; init; }
    [JsonPropertyName("key")] public string Key { get; init; } = "";
    [JsonPropertyName("isWebBrowserOverlay")] public bool IsWebBrowserOverlay { get; init; }
    [JsonPropertyName("browserId")] public int BrowserId { get; init; }
    [JsonPropertyName("displayName")] public string? DisplayName { get; init; }
    [JsonPropertyName("spatializeAudio")] public bool SpatializeAudio { get; init; }
    [JsonPropertyName("trackingSpace")] public XSTrackingSpace TrackingSpace { get; init; }
    [JsonPropertyName("isPinned")] public bool IsPinned { get; init; }
    [JsonPropertyName("isAutoHide")] public bool IsAutoHide { get; init; }
    [JsonPropertyName("isLocked")] public bool IsLocked { get; init; }
    [JsonPropertyName("isInputBlocked")] public bool IsInputBlocked { get; init; }
    [JsonPropertyName("brightness")] public float Brightness { get; init; }
    [JsonPropertyName("opacity")] public float Opacity { get; init; }
    [JsonPropertyName("frameRateLimit")] public int FrameRateLimit { get; init; }
    [JsonPropertyName("activeFps")] public int ActiveFps { get; init; }
    [JsonPropertyName("inactiveFps")] public int InactiveFps { get; init; }

    /// <summary><c>-1</c> when the window settings panel is closed.</summary>
    [JsonPropertyName("settingsPage")] public int SettingsPage { get; init; }
}
