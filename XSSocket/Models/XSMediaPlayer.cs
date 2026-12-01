#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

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
