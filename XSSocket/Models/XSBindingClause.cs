#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>One binding clause: an action verb applied to one or more controls, optionally combined with a trigger.</summary>
public sealed record XSBindingClause
{
    [JsonPropertyName("verb")] public string Verb { get; init; } = "";
    [JsonPropertyName("controls")] public XSBindingControlToken[] Controls { get; init; } = [];
    [JsonPropertyName("withTrigger")] public XSBindingControlToken[]? WithTrigger { get; init; }
}
