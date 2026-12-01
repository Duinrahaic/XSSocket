using System.Text.Json;

namespace XSSocket;

internal static class XSJson
{
    // Payload property names are pinned with [JsonPropertyName]; XSOverlay matches many of them case-sensitively.
    internal static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.General)
    {
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
    };
}
