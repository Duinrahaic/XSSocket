#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>One visual controller input token (button, trigger, bumper, grip, trackpad zone, d-pad, or thumbstick).</summary>
public sealed record XSBindingControlToken
{
    [JsonPropertyName("kind")] public string Kind { get; init; } = "";
    [JsonPropertyName("label")] public string Label { get; init; } = "";
    [JsonPropertyName("hand")] public string? Hand { get; init; }
    [JsonPropertyName("direction")] public string? Direction { get; init; }
    [JsonPropertyName("dpadArms")] public string[]? DpadArms { get; init; }
    [JsonPropertyName("padShape")] public string? PadShape { get; init; }
}
