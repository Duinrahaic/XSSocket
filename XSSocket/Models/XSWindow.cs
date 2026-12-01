#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>A window that can be captured.</summary>
public sealed record XSWindow
{
    [JsonPropertyName("id")] public int Id { get; init; }
    [JsonPropertyName("title")] public string Title { get; init; } = "";
    [JsonPropertyName("appName")] public string? AppName { get; init; }

    /// <summary>Base64 PNG.</summary>
    [JsonPropertyName("icon")] public string? Icon { get; init; }

    /// <summary>Base64 PNG of the current capture, when the window is open as an overlay.</summary>
    [JsonPropertyName("windowPreview")] public string? WindowPreview { get; init; }

    [JsonPropertyName("isDesktop")] public bool IsDesktop { get; init; }
    [JsonPropertyName("isPrimaryDesktop")] public bool IsPrimaryDesktop { get; init; }
    [JsonPropertyName("isUWP")] public bool IsUwp { get; init; }
    [JsonPropertyName("isSystem")] public bool IsSystem { get; init; }
}
