#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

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
