#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>Formatted with the user's clock and date settings.</summary>
public sealed record XSDateTime
{
    [JsonPropertyName("Date")] public string Date { get; init; } = "";
    [JsonPropertyName("Time")] public string Time { get; init; } = "";

    /// <summary>Formatted as <c>HH:mm:ss</c>.</summary>
    [JsonPropertyName("CurrentSessionLength")] public string CurrentSessionLength { get; init; } = "";
}
