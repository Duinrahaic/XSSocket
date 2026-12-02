#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>A UI theme's replacement icon font.</summary>
public sealed record XSThemeIcons
{
    [JsonPropertyName("FontFamily")] public string FontFamily { get; init; } = "";

    /// <summary>A <c>/themes/</c> path to the font file.</summary>
    [JsonPropertyName("FontUrl")] public string? FontUrl { get; init; }

    [JsonPropertyName("FontFormat")] public string? FontFormat { get; init; }
    [JsonPropertyName("FontWeight")] public string? FontWeight { get; init; }
    [JsonPropertyName("FontStyle")] public string? FontStyle { get; init; }
    [JsonPropertyName("FontVariationSettings")] public string? FontVariationSettings { get; init; }
    [JsonPropertyName("Scale")] public double? Scale { get; init; }
    [JsonPropertyName("VerticalAlign")] public string? VerticalAlign { get; init; }

    /// <summary>The glyph remap table.</summary>
    [JsonPropertyName("Map")] public Dictionary<string, string> Map { get; init; } = [];
}
