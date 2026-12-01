using System.Text.Json.Serialization;

namespace XSSocket.Models;

internal sealed record SettingPayload(
    [property: JsonPropertyName("internalName")] string InternalName,
    [property: JsonPropertyName("value")] string Value,
    [property: JsonPropertyName("fullUpdate")] bool? FullUpdate);
