#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>Structured binding clauses grouped by XSOverlay action.</summary>
public sealed record XSBindingClauses
{
    [JsonPropertyName("leftClick")] public XSBindingClause[]? LeftClick { get; init; }
    [JsonPropertyName("rightClick")] public XSBindingClause[]? RightClick { get; init; }
    [JsonPropertyName("middleClick")] public XSBindingClause[]? MiddleClick { get; init; }
    [JsonPropertyName("scroll")] public XSBindingClause[]? Scroll { get; init; }
    [JsonPropertyName("pushPull")] public XSBindingClause[]? PushPull { get; init; }
    [JsonPropertyName("layoutMode")] public XSBindingClause[]? LayoutMode { get; init; }
}
