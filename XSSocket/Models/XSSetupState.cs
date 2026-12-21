#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json;
using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>The state of the startup setup wizard and interactive tutorial.</summary>
public sealed record XSSetupState
{
    [JsonPropertyName("active")] public bool Active { get; init; }
    [JsonPropertyName("blockingWrist")] public bool BlockingWrist { get; init; }
    [JsonPropertyName("returningUser")] public bool ReturningUser { get; init; }
    [JsonPropertyName("setupCompleted")] public bool SetupCompleted { get; init; }

    /// <summary>Current setup step (1 to 6).</summary>
    [JsonPropertyName("step")] public int Step { get; init; }

    [JsonPropertyName("watchLooked")] public bool WatchLooked { get; init; }
    [JsonPropertyName("windowGrabbed")] public bool WindowGrabbed { get; init; }
    [JsonPropertyName("windowMoved")] public bool WindowMoved { get; init; }
    [JsonPropertyName("tutorialActive")] public bool TutorialActive { get; init; }
    [JsonPropertyName("tutorialStage")] public int TutorialStage { get; init; }

    /// <summary>
    /// Temporary runtime setting overrides applied while setup or the interactive tutorial is active
    /// (for example <c>HideWristOverlay</c> and <c>ResizeHandles</c>), keyed by <see cref="XSSettings"/> property name.
    /// </summary>
    [JsonPropertyName("settingOverrides")] public Dictionary<string, JsonElement> SettingOverrides { get; init; } = [];

    [JsonPropertyName("windowToolbarVisible")] public bool WindowToolbarVisible { get; init; }
    [JsonPropertyName("tutorialInputsDone")] public string[] TutorialInputsDone { get; init; } = [];

    /// <summary>0 Touch Input, 1 Emulate Mouse.</summary>
    [JsonPropertyName("inputMethod")] public int InputMethod { get; init; }

    [JsonPropertyName("automaticMouseControl")] public bool AutomaticMouseControl { get; init; }

    /// <summary>Detected controller profile, such as <c>index</c>, <c>quest</c>, <c>vive</c> or <c>frame</c>.</summary>
    [JsonPropertyName("controllerProfile")] public string ControllerProfile { get; init; } = "";

    [JsonPropertyName("activeBindings")] public XSActiveBindings ActiveBindings { get; init; } = new();
}
