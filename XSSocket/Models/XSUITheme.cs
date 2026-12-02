#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>
/// The active UI theme plugin. Paths start with <c>/themes/</c> and are served at <c>http://localhost:{port + 1}</c>.
/// </summary>
public sealed record XSUITheme
{
    [JsonPropertyName("Id")] public string Id { get; init; } = "";
    [JsonPropertyName("Name")] public string Name { get; init; } = "";

    /// <summary>Increases every time themes are reloaded. Append it to asset paths to bypass caches.</summary>
    [JsonPropertyName("Revision")] public int Revision { get; init; }

    /// <summary>A stylesheet applied to every UI surface.</summary>
    [JsonPropertyName("SharedCss")] public string? SharedCss { get; init; }

    /// <summary>A stylesheet for each UI surface, keyed by lowercase surface name.</summary>
    [JsonPropertyName("Surfaces")] public Dictionary<string, string> Surfaces { get; init; } = [];

    /// <summary>Null unless <see cref="ScriptsAllowed"/>.</summary>
    [JsonPropertyName("Script")] public string? Script { get; init; }

    [JsonPropertyName("ScriptsAllowed")] public bool ScriptsAllowed { get; init; }
    [JsonPropertyName("Icons")] public XSThemeIcons? Icons { get; init; }
}
