#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>An installed UI theme plugin.</summary>
public sealed record XSThemeInfo
{
    /// <summary>The value to set as <see cref="XSSettings.UITheme"/>.</summary>
    [JsonPropertyName("Id")] public string Id { get; init; } = "";

    [JsonPropertyName("Name")] public string Name { get; init; } = "";
    [JsonPropertyName("Author")] public string Author { get; init; } = "";
    [JsonPropertyName("Version")] public string Version { get; init; } = "";
    [JsonPropertyName("Description")] public string Description { get; init; } = "";
    [JsonPropertyName("HasScript")] public bool HasScript { get; init; }
}
