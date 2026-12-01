using System.Text.Json;
using System.Text.Json.Serialization;

namespace XSSocket;

/// <summary>
/// The envelope every XSOverlay API message uses, in both directions.
/// </summary>
public sealed record XSMessage
{
    /// <summary>The client that sent the message. XSOverlay overwrites this with the sending client's name.</summary>
    [JsonPropertyName("sender")]
    public string Sender { get; init; } = "";

    /// <summary><c>xsoverlay</c>, <c>all</c>, or another client's name.</summary>
    [JsonPropertyName("target")]
    public string Target { get; init; } = XSTargets.XSOverlay;

    /// <summary>The command name. See <see cref="XSCommands"/>.</summary>
    [JsonPropertyName("command")]
    public string Command { get; init; } = "";

    /// <summary>The payload, serialized as a JSON string.</summary>
    [JsonPropertyName("jsonData")]
    public string? JsonData { get; init; }

    /// <summary>A single-value payload.</summary>
    [JsonPropertyName("rawData")]
    public string? RawData { get; init; }

    /// <summary>Deserializes <see cref="JsonData"/>.</summary>
    public T? Data<T>() => JsonData is null ? default : JsonSerializer.Deserialize<T>(JsonData, XSJson.Options);
}

/// <summary>
/// Well-known message targets.
/// </summary>
public static class XSTargets
{
    /// <summary>XSOverlay itself. Every command goes here.</summary>
    public const string XSOverlay = "xsoverlay";

    /// <summary>Every connected application.</summary>
    public const string All = "all";
}
