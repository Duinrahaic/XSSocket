#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>A media player on a Steam Frame or on a PC paired with it.</summary>
public sealed record XSMediaSource
{
    /// <summary><c>local:&lt;bus name&gt;</c> for a player on the Frame, <c>remote:&lt;peer id&gt;</c> for a paired PC.</summary>
    [JsonPropertyName("id")] public string Id { get; init; } = "";

    /// <summary><c>Steam Frame</c>, or the paired PC's name.</summary>
    [JsonPropertyName("host")] public string Host { get; init; } = "";

    [JsonPropertyName("isRemote")] public bool IsRemote { get; init; }

    /// <summary>The paired PC's connection quality. Null for players on the Frame.</summary>
    [JsonPropertyName("quality")] public string? Quality { get; init; }

    [JsonPropertyName("title")] public string? Title { get; init; }
    [JsonPropertyName("artist")] public string? Artist { get; init; }
    [JsonPropertyName("album")] public string? Album { get; init; }
    [JsonPropertyName("albumTitle")] public string? AlbumTitle { get; init; }

    /// <summary>Base64 image data.</summary>
    [JsonPropertyName("albumArt")] public string? AlbumArt { get; init; }

    [JsonPropertyName("applicationName")] public string? ApplicationName { get; init; }
    [JsonPropertyName("playbackStatus")] public string? PlaybackStatus { get; init; }
}
