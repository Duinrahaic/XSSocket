#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>System resource usage and compositor timing.</summary>
public sealed record XSRuntimePerformance
{
    [JsonPropertyName("GPU")] public XSHardware Gpu { get; init; } = new();
    [JsonPropertyName("CPU")] public XSHardware Cpu { get; init; } = new();
    [JsonPropertyName("Memory")] public XSHardware Memory { get; init; } = new();

    /// <summary>Milliseconds.</summary>
    [JsonPropertyName("GpuFrametime")] public float GpuFrametime { get; init; }

    /// <summary>Milliseconds.</summary>
    [JsonPropertyName("CpuFrametime")] public float CpuFrametime { get; init; }

    /// <summary>Milliseconds.</summary>
    [JsonPropertyName("TotalFrametime")] public float TotalFrametime { get; init; }

    [JsonPropertyName("Framerate")] public float Framerate { get; init; }

    /// <summary>Frame budget in milliseconds at the headset's refresh rate.</summary>
    [JsonPropertyName("MaxFrametime")] public float MaxFrametime { get; init; }

    /// <summary>The headset's refresh rate.</summary>
    [JsonPropertyName("MaxFramerate")] public float MaxFramerate { get; init; }
}
