#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json;
using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>The active theme. Colors are <c>RRGGBBAA</c> hex strings without <c>#</c>.</summary>
public sealed record XSTheme
{
    [JsonPropertyName("ThemeType")] public XSThemeType ThemeType { get; init; }
    [JsonPropertyName("UseMediaTheme")] public bool UseMediaTheme { get; init; }
    [JsonPropertyName("IsDark")] public bool IsDark { get; init; }

    /// <summary>0 to 1.</summary>
    [JsonPropertyName("AdaptiveColor")] public float AdaptiveColor { get; init; }

    [JsonPropertyName("Hi")] public string Hi { get; init; } = "";
    [JsonPropertyName("Mid")] public string Mid { get; init; } = "";
    [JsonPropertyName("Dark")] public string Dark { get; init; } = "";
    [JsonPropertyName("Contrast")] public string Contrast { get; init; } = "";
    [JsonPropertyName("Accent")] public string Accent { get; init; } = "";
    [JsonPropertyName("AccentBright")] public string AccentBright { get; init; } = "";
    [JsonPropertyName("Error")] public string Error { get; init; } = "";
    [JsonPropertyName("Warning")] public string Warning { get; init; } = "";
    [JsonPropertyName("Confirm")] public string Confirm { get; init; } = "";

    /// <summary>The selected UI theme plugin.</summary>
    [JsonPropertyName("UITheme")] public XSUITheme? UITheme { get; init; }

    /// <summary>Extra colors supplied by a media theme.</summary>
    [JsonExtensionData] public Dictionary<string, JsonElement>? Additional { get; init; }
}
