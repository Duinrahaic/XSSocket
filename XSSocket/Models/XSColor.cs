#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

public readonly record struct XSColor(
    [property: JsonPropertyName("r")] float R,
    [property: JsonPropertyName("g")] float G,
    [property: JsonPropertyName("b")] float B,
    [property: JsonPropertyName("a")] float A);
