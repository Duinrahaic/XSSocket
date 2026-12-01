#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>Saved layout slots.</summary>
public sealed record XSLayoutInfo
{
    /// <summary>Index of the loaded layout.</summary>
    [JsonPropertyName("current")] public string Current { get; init; } = "";

    /// <summary>Index of the favorite layout, or empty.</summary>
    [JsonPropertyName("favorite")] public string Favorite { get; init; } = "";

    [JsonPropertyName("layouts")] public XSLayout[] Layouts { get; init; } = [];
}
