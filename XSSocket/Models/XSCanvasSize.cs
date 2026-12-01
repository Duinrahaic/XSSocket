using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>An overlay's canvas resolution in pixels. Each side must be between 1 and 8192.</summary>
public readonly record struct XSCanvasSize(
    [property: JsonPropertyName("width")] int Width,
    [property: JsonPropertyName("height")] int Height);
