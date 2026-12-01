using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>Haptic feedback played on a device. Sent with <see cref="XSClient.PlayDeviceHapticsAsync"/>.</summary>
public sealed record XSHaptics
{
    /// <summary><c>leftcontroller</c>, <c>rightcontroller</c>, or a SteamVR device index such as <c>3</c>.</summary>
    [JsonPropertyName("deviceId")] public required string DeviceId { get; init; }

    /// <summary>Pulse duration, scaled by the user's haptics strength setting.</summary>
    [JsonPropertyName("duration")] public required float Duration { get; init; }
}
