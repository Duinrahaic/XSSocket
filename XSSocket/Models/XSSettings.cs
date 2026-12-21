#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

using System.Text.Json;
using System.Text.Json.Serialization;

namespace XSSocket.Models;

/// <summary>
/// XSOverlay's user settings. Property names are the <c>internalName</c> keys accepted by
/// <see cref="XSClient.SetSystemSettingAsync(string, string, bool?, CancellationToken)"/>, so <c>nameof(XSSettings.UseDarkTheme)</c> works as a key.
/// Dropdowns are option indexes.
/// </summary>
public sealed record XSSettings
{
    public int VersionNumber { get; init; }
    public string KeyboardSoundpackName { get; init; } = "";
    public int KeyboardSoundpackIndex { get; init; }
    public string UISoundpackName { get; init; } = "";
    public bool ForceJISKeyboard { get; init; }

    /// <summary>0 Compact, 1 Minimal, 2 Full.</summary>
    public int KeyboardFormat { get; init; }

    public float KeyboardOpacity { get; init; }
    public string PathToWristBackgroundTheme { get; init; } = "";
    public string FavoriteLayout { get; init; } = "";
    public bool KeyboardTypingSounds { get; init; }
    public float KeyboardVolume { get; init; }
    public bool UISounds { get; init; }
    public float UISoundsVolume { get; init; }
    public int Microphone { get; init; }
    public bool PreloadWhisperModel { get; init; }
    public int WhisperComputeDevice { get; init; }
    public XSVector3 WristOffsets { get; init; }
    public XSVector3 WristRotation { get; init; }
    public float WristScale { get; init; }

    /// <summary>0 Right, 1 Left.</summary>
    public int DominantHand { get; init; }

    /// <summary>Set together with <see cref="LanguageURL"/> by <see cref="XSClient.SetLanguageAsync"/>.</summary>
    public int Language { get; init; }

    public string LanguageURL { get; init; } = "";

    /// <summary>0 Touch Input, 1 Emulate Mouse.</summary>
    public int InputMethod { get; init; }

    public bool AutomaticMouseControl { get; init; }
    public float DoubleClickDelay { get; init; }
    public bool UnifiedControllerGestures { get; init; }
    public bool DiscordRichPresence { get; init; }
    public bool LowBatterySound { get; init; }
    public int LowBatteryWarningPercent { get; init; }
    public float HapticsStrength { get; init; }
    public bool HideTooltips { get; init; }
    public float PointerScale { get; init; }
    public float PointerSmoothing { get; init; }
    public float ScrollSpeed { get; init; }

    /// <summary>0 WGC, 1 BitBlt.</summary>
    public int CaptureMethod { get; init; }

    /// <summary>0 Height, 1 Width, 2 Automatic.</summary>
    public int WindowSwitchSizePreservation { get; init; }

    public bool ShowWindowPreviews { get; init; }
    public bool CurvedOverlays { get; init; }
    public bool AutoRecenter { get; init; }
    public bool InvertScaleGesture { get; init; }

    /// <summary>Whether edge and corner resize handles are enabled for scaling overlays.</summary>
    public bool ResizeHandles { get; init; } = true;

    public float OverlayCurveBias { get; init; }
    public int OverlayClipAngle { get; init; }
    public float OverlayDefaultScale { get; init; }
    public float OverlayDefaultOpacity { get; init; }
    public int OverlayDefaultMinFPS { get; init; }
    public int OverlayDefaultMaxFPS { get; init; }

    /// <summary>0 Mixed, 1 HMD, 2 Controller.</summary>
    public int AimTarget { get; init; }

    public bool AimAtTarget { get; init; }
    public float GrabSensitivity { get; init; }
    public float PushSpeed { get; init; }
    public float ScaleSpeed { get; init; }
    public int PositionDampening { get; init; }
    public int RotationDampening { get; init; }
    public int SmartRollAngle { get; init; }
    public bool AllowWristMovement { get; init; }
    public bool HideWristOverlay { get; init; }
    public float WristOpacity { get; init; }
    public int WristClipAngle { get; init; }
    public bool ContinentalTimeFormat { get; init; }

    /// <summary>0 DD/MM/YY, 1 MM/DD/YY, 2 YY/MM/DD.</summary>
    public int DateFormat { get; init; }

    public bool AutoMediaDetection { get; init; }
    public bool MediaThemeing { get; init; }
    public bool AlwaysShowDetailedInformation { get; init; }
    public bool DefaultShowBatteryPercentage { get; init; }
    public int BatteryFontScale { get; init; }

    /// <summary>Toggled with the key <c>WristToolbarButtons.&lt;Button&gt;</c>.</summary>
    public Dictionary<string, bool> WristToolbarButtons { get; init; } = [];

    public bool UseDarkTheme { get; init; }

    /// <summary>An <see cref="XSThemeInfo.Id"/>. Unknown IDs fall back to <c>Default</c>.</summary>
    public string UITheme { get; init; } = "";

    public bool AllowThemeScripts { get; init; }
    public float AdaptiveColor { get; init; }

    /// <summary>
    /// Set with <c>#RRGGBB</c>, <c>#RGB</c> or <c>r,g,b</c> (0 to 1), or one channel at a time with the keys
    /// <c>AccentColorR</c>, <c>AccentColorG</c> and <c>AccentColorB</c>.
    /// </summary>
    public XSColor AccentColor { get; init; }

    public float NotificationScale { get; init; }

    /// <summary>Set with the keys <c>NotificationPositionX</c>, <c>NotificationPositionY</c> and <c>NotificationPositionZ</c>.</summary>
    public XSVector3 NotificationOffsets { get; init; }

    public bool ForceHigherQualityOverlays { get; init; }
    public bool BlockInputToBackgroundApplication { get; init; }

    /// <summary>0 Hover, 1 Layout Mode.</summary>
    public int InputBlockingBehavior { get; init; }

    public bool NightLight { get; init; }
    public int NightLightStartHour { get; init; }
    public int NightLightEndHour { get; init; }
    public bool NightLightStartAMPM { get; init; }
    public bool NightLightEndAMPM { get; init; }
    public float NightLightIntensity { get; init; }
    public bool NightLightSchedule { get; init; }
    public bool AllowAdminPermissions { get; init; }
    public string UUID { get; init; } = "";
    public bool SendAnalytics { get; init; }

    /// <summary>Whether the startup setup flow has been completed or skipped.</summary>
    public bool SetupCompleted { get; init; }

    /// <summary>Settings this version of XSSocket does not model.</summary>
    [JsonExtensionData] public Dictionary<string, JsonElement>? Additional { get; init; }
}
