#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

public sealed record XSPlatformInformation
{
    [JsonPropertyName("os")] public string Os { get; init; } = "";
    [JsonPropertyName("isSteamFrame")] public bool IsSteamFrame { get; init; }
}
