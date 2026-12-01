#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

public sealed record XSLayout
{
    [JsonPropertyName("name")] public string Name { get; init; } = "";
    [JsonPropertyName("index")] public int Index { get; init; }
    [JsonPropertyName("version")] public int Version { get; init; }
    [JsonPropertyName("windowCount")] public int WindowCount { get; init; }
}
