#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>Human-readable labels and structured visual clauses for the active XR controller bindings.</summary>
public sealed record XSActiveBindings
{
    [JsonPropertyName("hasLiveBindings")] public bool HasLiveBindings { get; init; }
    [JsonPropertyName("leftClick")] public string? LeftClick { get; init; }
    [JsonPropertyName("rightClick")] public string? RightClick { get; init; }
    [JsonPropertyName("middleClick")] public string? MiddleClick { get; init; }
    [JsonPropertyName("scroll")] public string? Scroll { get; init; }
    [JsonPropertyName("pushPull")] public string? PushPull { get; init; }
    [JsonPropertyName("layoutMode")] public string? LayoutMode { get; init; }
    [JsonPropertyName("clauses")] public XSBindingClauses Clauses { get; init; } = new();
}
