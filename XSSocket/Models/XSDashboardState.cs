#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>SteamVR Dashboard visibility state.</summary>
public sealed record XSDashboardState
{
    /// <summary>Whether the SteamVR Dashboard is currently open.</summary>
    [JsonPropertyName("visible")] public bool Visible { get; init; }
}
