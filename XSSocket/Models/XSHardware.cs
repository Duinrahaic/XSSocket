#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

public sealed record XSHardware
{
    [JsonPropertyName("Type")] public XSHardwareType Type { get; init; }
    [JsonPropertyName("Manufacturer")] public XSHardwareManufacturer Manufacturer { get; init; }
    [JsonPropertyName("Name")] public string? Name { get; init; }
    [JsonPropertyName("Temperature")] public float? Temperature { get; init; }
    [JsonPropertyName("Load")] public float? Load { get; init; }
    [JsonPropertyName("MemLoad")] public float? MemLoad { get; init; }
    [JsonPropertyName("MemSize")] public int? MemSize { get; init; }
    [JsonPropertyName("UsesSharedMemory")] public bool UsesSharedMemory { get; init; }
}
