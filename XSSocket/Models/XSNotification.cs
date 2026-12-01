#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>
/// A notification shown by XSOverlay. Sent with <see cref="XSClient.SendNotificationAsync"/> and received through
/// <see cref="XSClient.NotificationShown"/>.
/// </summary>
public sealed record XSNotification
{
    /// <summary>Supports Unity rich text.</summary>
    [JsonPropertyName("title")] public string Title { get; init; } = "";

    /// <summary>Supports Unity rich text. Empty shows the small notification.</summary>
    [JsonPropertyName("content")] public string Content { get; init; } = "";

    /// <summary>Seconds on screen.</summary>
    [JsonPropertyName("timeout")] public float Timeout { get; init; } = 0.5f;

    [JsonPropertyName("width")] public float Width { get; init; } = 400f;

    /// <summary>Height when there is content.</summary>
    [JsonPropertyName("height")] public float Height { get; init; } = 175f;

    /// <summary>0 to 1. 0 is treated as 1.</summary>
    [JsonPropertyName("opacity")] public float Opacity { get; init; } = 1f;

    /// <summary>0 to 1.</summary>
    [JsonPropertyName("volume")] public float Volume { get; init; } = 0.7f;

    /// <summary>A full <c>.ogg</c> path, or <c>default</c>, <c>error</c>, <c>warning</c>. Empty is silent.</summary>
    [JsonPropertyName("audioPath")] public string AudioPath { get; init; } = "";

    /// <summary>A full image path, base64 image data, or <c>default</c>, <c>error</c>, <c>warning</c>.</summary>
    [JsonPropertyName("icon")] public string Icon { get; init; } = "default";

    /// <summary>Whether <see cref="Icon"/> holds base64 image data.</summary>
    [JsonPropertyName("useBase64Icon")] public bool UseBase64Icon { get; init; }

    /// <summary>Shown in XSOverlay's logs.</summary>
    [JsonPropertyName("sourceApp")] public string SourceApp { get; init; } = "";

    /// <summary>XSOverlay only shows notifications of type 1.</summary>
    [JsonPropertyName("type")] public int Type { get; init; } = 1;

    [JsonPropertyName("index")] public int Index { get; init; }
}
