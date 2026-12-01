#pragma warning disable CS1591 // Property names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>
/// A notification shown by XSOverlay. Sent with <see cref="XSClient.SendNotificationAsync"/> and received through
/// <see cref="XSClient.NotificationShown"/>.
/// </summary>
public sealed record XSNotification
{
    /// <summary>Supports Unity rich text.</summary>
    [JsonPropertyName("title")] public string Title { get; init; } = "";

    /// <summary>Supports Unity rich text. Empty shows the small notification.</summary>
    [JsonPropertyName("content")] public string Content { get; init; } = "";

    /// <summary>Seconds on screen.</summary>
    [JsonPropertyName("timeout")] public float Timeout { get; init; } = 0.5f;

    [JsonPropertyName("width")] public float Width { get; init; } = 400f;

    /// <summary>Height when there is content.</summary>
    [JsonPropertyName("height")] public float Height { get; init; } = 175f;

    /// <summary>0 to 1. 0 is treated as 1.</summary>
    [JsonPropertyName("opacity")] public float Opacity { get; init; } = 1f;

    /// <summary>0 to 1.</summary>
    [JsonPropertyName("volume")] public float Volume { get; init; } = 0.7f;

    /// <summary>A full <c>.ogg</c> path, or <c>default</c>, <c>error</c>, <c>warning</c>. Empty is silent.</summary>
    [JsonPropertyName("audioPath")] public string AudioPath { get; init; } = "";

    /// <summary>A full image path, base64 image data, or <c>default</c>, <c>error</c>, <c>warning</c>.</summary>
    [JsonPropertyName("icon")] public string Icon { get; init; } = "default";

    /// <summary>Whether <see cref="Icon"/> holds base64 image data.</summary>
    [JsonPropertyName("useBase64Icon")] public bool UseBase64Icon { get; init; }

    /// <summary>Shown in XSOverlay's logs.</summary>
    [JsonPropertyName("sourceApp")] public string SourceApp { get; init; } = "";

    /// <summary>XSOverlay only shows notifications of type 1.</summary>
    [JsonPropertyName("type")] public int Type { get; init; } = 1;

    [JsonPropertyName("index")] public int Index { get; init; }
}

/// <summary>A sound played by XSOverlay. Sent with <see cref="XSClient.PlayAudioAsync"/>.</summary>
public sealed record XSAudioClip
{
    /// <summary>A full path to an audio file.</summary>
    [JsonPropertyName("audioPath")] public required string AudioPath { get; init; }

    /// <summary>0 to 1.</summary>
    [JsonPropertyName("volume")] public float Volume { get; init; } = 1f;

    [JsonPropertyName("spatial")] public bool Spatial { get; init; }

    /// <summary>World position as [x, y, z]. Used when <see cref="Spatial"/> is true.</summary>
    [JsonPropertyName("spatialPosition")] public float[]? SpatialPosition { get; init; }

    [JsonPropertyName("minDistance")] public float MinDistance { get; init; } = 1f;

    [JsonPropertyName("maxDistance")] public float MaxDistance { get; init; } = 20f;
}

/// <summary>Haptic feedback played on a device. Sent with <see cref="XSClient.PlayDeviceHapticsAsync"/>.</summary>
public sealed record XSHaptics
{
    /// <summary><c>leftcontroller</c>, <c>rightcontroller</c>, or a SteamVR device index such as <c>3</c>.</summary>
    [JsonPropertyName("deviceId")] public required string DeviceId { get; init; }

    /// <summary>Pulse duration, scaled by the user's haptics strength setting.</summary>
    [JsonPropertyName("duration")] public required float Duration { get; init; }
}

/// <summary>What the wrist media player shows.</summary>
public sealed record XSMediaPlayer
{
    [JsonPropertyName("title")] public string? Title { get; init; }
    [JsonPropertyName("album")] public string? Album { get; init; }
    [JsonPropertyName("artist")] public string? Artist { get; init; }

    /// <summary>Base64 image data.</summary>
    [JsonPropertyName("albumArt")] public string? AlbumArt { get; init; }

    [JsonPropertyName("applicationName")] public string? ApplicationName { get; init; }
    [JsonPropertyName("playbackStatus")] public string? PlaybackStatus { get; init; }
}

/// <summary>An overlay's canvas resolution in pixels. Each side must be between 1 and 8192.</summary>
public readonly record struct XSCanvasSize(
    [property: JsonPropertyName("width")] int Width,
    [property: JsonPropertyName("height")] int Height);

internal sealed record SettingPayload(
    [property: JsonPropertyName("internalName")] string InternalName,
    [property: JsonPropertyName("value")] string Value,
    [property: JsonPropertyName("fullUpdate")] bool? FullUpdate);
