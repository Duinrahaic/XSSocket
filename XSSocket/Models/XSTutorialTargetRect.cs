using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>Normalized UV target coordinates (0 to 1) for the interactive tutorial callout arrow.</summary>
public readonly record struct XSTutorialTargetRect(
    [property: JsonPropertyName("surface"), JsonConverter(typeof(JsonStringEnumConverter))] XSTutorialSurface Surface,
    [property: JsonPropertyName("stage")] int Stage,
    [property: JsonPropertyName("u")] float U,
    [property: JsonPropertyName("v")] float V);
