#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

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

    /// <summary>False for devices that report no battery, such as a wired headset.</summary>
    [JsonPropertyName("hasBattery")] public bool HasBattery { get; init; }

    /// <summary>The SteamVR device icon as a PNG path, such as <c>/device-icons/0123456789abcdef.png</c>, served at <c>http://localhost:{port + 1}</c>.</summary>
    [JsonPropertyName("iconUrl")] public string? IconUrl { get; init; }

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
