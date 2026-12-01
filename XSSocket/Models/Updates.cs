#pragma warning disable CS1591 // Property names mirror XSOverlay's payloads.

using System.Text.Json;
using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>Formatted with the user's clock and date settings.</summary>
public sealed record XSDateTime
{
    [JsonPropertyName("Date")] public string Date { get; init; } = "";
    [JsonPropertyName("Time")] public string Time { get; init; } = "";

    /// <summary>Formatted as <c>HH:mm:ss</c>.</summary>
    [JsonPropertyName("CurrentSessionLength")] public string CurrentSessionLength { get; init; } = "";
}

/// <summary>A tracked SteamVR device.</summary>
public sealed record XSDevice
{
    /// <summary>SteamVR device index.</summary>
    [JsonPropertyName("id")] public uint Id { get; init; }

    [JsonPropertyName("classification")] public XSDeviceClass Classification { get; init; }
    [JsonPropertyName("type")] public XSDeviceType Type { get; init; }
    [JsonPropertyName("name")] public string Name { get; init; } = "";
    [JsonPropertyName("label")] public string? Label { get; init; }
    [JsonPropertyName("friendlyName")] public string? FriendlyName { get; init; }

    /// <summary>0 to 100.</summary>
    [JsonPropertyName("battery")] public float Battery { get; init; }

    [JsonPropertyName("charging")] public bool Charging { get; init; }
    [JsonPropertyName("timeEstimate")] public string TimeEstimate { get; init; } = "";

    /// <summary>SteamVR <c>EDeviceActivityLevel</c>.</summary>
    [JsonPropertyName("connection")] public int Connection { get; init; }

    [JsonPropertyName("isSupported")] public bool IsSupported { get; init; }
    [JsonPropertyName("fingerprint")] public string Fingerprint { get; init; } = "";
    [JsonPropertyName("lastUpdated")] public DateTime LastUpdated { get; init; }
    [JsonPropertyName("lastBatteryUpdate")] public DateTime LastBatteryUpdate { get; init; }
    [JsonPropertyName("runningBatterySecondsPerPercent")] public float[] RunningBatterySecondsPerPercent { get; init; } = [];
    [JsonPropertyName("runningBatteryIndex")] public int RunningBatteryIndex { get; init; }
    [JsonPropertyName("deviceDidPingLowBattery")] public bool DeviceDidPingLowBattery { get; init; }
    [JsonPropertyName("waitingForFirstRealBatteryUpdate")] public bool WaitingForFirstRealBatteryUpdate { get; init; }
}

/// <summary>Theme colors as <c>RRGGBBAA</c> hex strings without <c>#</c>.</summary>
public sealed record XSTheme
{
    [JsonPropertyName("ThemeType")] public XSThemeType ThemeType { get; init; }
    [JsonPropertyName("UseMediaTheme")] public bool UseMediaTheme { get; init; }
    [JsonPropertyName("Hi")] public string Hi { get; init; } = "";
    [JsonPropertyName("Mid")] public string Mid { get; init; } = "";
    [JsonPropertyName("Dark")] public string Dark { get; init; } = "";
    [JsonPropertyName("Contrast")] public string Contrast { get; init; } = "";
    [JsonPropertyName("Accent")] public string Accent { get; init; } = "";
    [JsonPropertyName("AccentBright")] public string AccentBright { get; init; } = "";
    [JsonPropertyName("Error")] public string Error { get; init; } = "";
    [JsonPropertyName("Warning")] public string Warning { get; init; } = "";
    [JsonPropertyName("Confirm")] public string Confirm { get; init; } = "";

    /// <summary>Extra colors supplied by a media theme.</summary>
    [JsonExtensionData] public Dictionary<string, JsonElement>? Additional { get; init; }
}

/// <summary>A window that can be captured.</summary>
public sealed record XSWindow
{
    [JsonPropertyName("id")] public int Id { get; init; }
    [JsonPropertyName("title")] public string Title { get; init; } = "";
    [JsonPropertyName("appName")] public string? AppName { get; init; }

    /// <summary>Base64 PNG.</summary>
    [JsonPropertyName("icon")] public string? Icon { get; init; }

    /// <summary>Base64 PNG of the current capture, when the window is open as an overlay.</summary>
    [JsonPropertyName("windowPreview")] public string? WindowPreview { get; init; }

    [JsonPropertyName("isDesktop")] public bool IsDesktop { get; init; }
    [JsonPropertyName("isPrimaryDesktop")] public bool IsPrimaryDesktop { get; init; }
    [JsonPropertyName("isUWP")] public bool IsUwp { get; init; }
    [JsonPropertyName("isSystem")] public bool IsSystem { get; init; }
}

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

/// <summary>System resource usage and compositor timing.</summary>
public sealed record XSRuntimePerformance
{
    [JsonPropertyName("GPU")] public XSHardware Gpu { get; init; } = new();
    [JsonPropertyName("CPU")] public XSHardware Cpu { get; init; } = new();
    [JsonPropertyName("Memory")] public XSHardware Memory { get; init; } = new();

    /// <summary>Milliseconds.</summary>
    [JsonPropertyName("GpuFrametime")] public float GpuFrametime { get; init; }

    /// <summary>Milliseconds.</summary>
    [JsonPropertyName("CpuFrametime")] public float CpuFrametime { get; init; }

    /// <summary>Milliseconds.</summary>
    [JsonPropertyName("TotalFrametime")] public float TotalFrametime { get; init; }

    [JsonPropertyName("Framerate")] public float Framerate { get; init; }

    /// <summary>Frame budget in milliseconds at the headset's refresh rate.</summary>
    [JsonPropertyName("MaxFrametime")] public float MaxFrametime { get; init; }

    /// <summary>The headset's refresh rate.</summary>
    [JsonPropertyName("MaxFramerate")] public float MaxFramerate { get; init; }
}

public sealed record XSHardware
{
    [JsonPropertyName("Type")] public XSHardwareType Type { get; init; }
    [JsonPropertyName("Manufacturer")] public XSHardwareManufacturer Manufacturer { get; init; }
    [JsonPropertyName("Name")] public string? Name { get; init; }
    [JsonPropertyName("Temperature")] public float? Temperature { get; init; }
    [JsonPropertyName("Load")] public float? Load { get; init; }
    [JsonPropertyName("MemLoad")] public float? MemLoad { get; init; }
    [JsonPropertyName("MemSize")] public int? MemSize { get; init; }
    [JsonPropertyName("UsesSharedMemory")] public bool UsesSharedMemory { get; init; }
}

/// <summary>Saved layout slots.</summary>
public sealed record XSLayoutInfo
{
    /// <summary>Index of the loaded layout.</summary>
    [JsonPropertyName("current")] public string Current { get; init; } = "";

    /// <summary>Index of the favorite layout, or empty.</summary>
    [JsonPropertyName("favorite")] public string Favorite { get; init; } = "";

    [JsonPropertyName("layouts")] public XSLayout[] Layouts { get; init; } = [];
}

public sealed record XSLayout
{
    [JsonPropertyName("name")] public string Name { get; init; } = "";
    [JsonPropertyName("index")] public int Index { get; init; }
    [JsonPropertyName("version")] public int Version { get; init; }
    [JsonPropertyName("windowCount")] public int WindowCount { get; init; }
}

public sealed record XSPlatformInformation
{
    [JsonPropertyName("os")] public string Os { get; init; } = "";
    [JsonPropertyName("isSteamFrame")] public bool IsSteamFrame { get; init; }
}

internal sealed class ScalarStringConverter : JsonConverter<string>
{
    public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType switch
        {
            JsonTokenType.String => reader.GetString()!,
            JsonTokenType.Number => reader.GetInt64().ToString(System.Globalization.CultureInfo.InvariantCulture),
            _ => throw new JsonException($"Expected a string or number, got {reader.TokenType}."),
        };

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value);
}
