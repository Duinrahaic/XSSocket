#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>A command payload for <see cref="XSClient.SendSetupActionAsync"/>.</summary>
public sealed record XSSetupAction
{
    /// <summary>
    /// The action name: <c>setStep</c>, <c>setSetupMusic</c>, <c>skip</c>, <c>dismiss</c>, <c>finishTutorial</c>,
    /// <c>completeSetup</c>, <c>startTutorial</c> or <c>advanceTutorial</c>.
    /// </summary>
    [JsonPropertyName("action")] public string Action { get; init; } = "";

    /// <summary>Target setup step (1 to 6) for <c>setStep</c>.</summary>
    [JsonPropertyName("step")] public int? Step { get; init; }

    /// <summary>Whether setup music should play for <c>setSetupMusic</c>.</summary>
    [JsonPropertyName("enabled")] public bool? Enabled { get; init; }

    /// <summary>Jumps to a setup step (1 to 6).</summary>
    public static XSSetupAction SetStep(int step)
    {
        Guard.InRange(step, 1, 6, nameof(step));
        return new() { Action = "setStep", Step = step };
    }

    /// <summary>Enables or disables the setup music and advances to step 3.</summary>
    public static XSSetupAction SetSetupMusic(bool enabled) =>
        new() { Action = "setSetupMusic", Enabled = enabled };

    /// <summary>Skips the setup wizard and marks setup completed.</summary>
    public static XSSetupAction Skip() => new() { Action = "skip" };

    /// <summary>Dismisses the setup wizard and marks setup completed.</summary>
    public static XSSetupAction Dismiss() => new() { Action = "dismiss" };

    /// <summary>Closes the interactive tutorial and marks setup completed.</summary>
    public static XSSetupAction FinishTutorial() => new() { Action = "finishTutorial" };

    /// <summary>Marks setup completed and advances to the final setup step.</summary>
    public static XSSetupAction CompleteSetup() => new() { Action = "completeSetup" };

    /// <summary>Closes setup and starts the interactive tutorial at stage 0.</summary>
    public static XSSetupAction StartTutorial() => new() { Action = "startTutorial" };

    /// <summary>Advances the interactive tutorial from stage 6 to stage 7.</summary>
    public static XSSetupAction AdvanceTutorial() => new() { Action = "advanceTutorial" };
}
