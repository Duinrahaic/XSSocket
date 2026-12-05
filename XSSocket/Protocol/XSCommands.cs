#pragma warning disable CS1591 // The constant names are the documentation.

namespace XSSocket;

/// <summary>
/// Command names understood by XSOverlay, and the reply commands it sends back.
/// </summary>
public static class XSCommands
{
    // Overlays
    public const string ToggleLayoutMode = "ToggleLayoutMode";
    public const string TogglePerformanceStats = "TogglePerformanceStats";
    public const string Create = "Create";
    public const string CreateWebBrowser = "CreateWebBrowser";
    public const string Recenter = "Recenter";
    public const string Keyboard = "Keyboard";
    public const string Settings = "Settings";
    public const string CloseSettings = "CloseSettings";
    public const string DeleteAll = "DeleteAll";
    public const string WindowSwitcher = "WindowSwitcher";
    public const string WindowSettings = "WindowSettings";
    public const string WindowSelect = "WindowSelect";
    public const string WindowDelete = "WindowDelete";
    public const string SetActiveOverlaySetting = "SetActiveOverlaySetting";
    public const string RequestActiveOverlayInformation = "RequestActiveOverlayInformation";
    public const string RequestWindowList = "RequestWindowList";
    public const string RequestLayoutModeState = "RequestLayoutModeState";

    // Layouts
    public const string LoadLayout = "LoadLayout";
    public const string SaveLayout = "SaveLayout";
    public const string DeleteLayout = "DeleteLayout";
    public const string FavoriteLayout = "FavoriteLayout";
    public const string RequestLayoutInfo = "RequestLayoutInfo";

    // Notifications
    public const string SendNotification = "SendNotification";
    public const string PlayAudio = "PlayAudio";
    public const string PlayDeviceHaptics = "PlayDeviceHaptics";

    // Settings
    public const string SetXSOverlaySystemSetting = "SetXSOverlaySystemSetting";
    public const string RequestGetSettings = "RequestGetSettings";
    public const string RequestThemeUpdate = "RequestThemeUpdate";
    public const string RequestThemeList = "RequestThemeList";
    public const string RequestUpdatedLanguageList = "RequestUpdatedLanguageList";
    public const string RequestUpdatedLanguageMap = "RequestUpdatedLanguageMap";
    public const string OpenSteamVRBindings = "OpenSteamVRBindings";

    // Media
    public const string MediaPlayPause = "MediaPlayPause";
    public const string MediaPrevious = "MediaPrevious";
    public const string MediaNext = "MediaNext";
    public const string UpdateMediaPlayerInformation = "UpdateMediaPlayerInformation";
    public const string RequestMediaPlayerUpdate = "RequestMediaPlayerUpdate";

    // System
    public const string RequestDateTime = "RequestDateTime";
    public const string RequestDeviceInformation = "RequestDeviceInformation";
    public const string RequestRuntimePerformance = "RequestRuntimePerformance";
    public const string RequestSteamAvatar = "RequestSteamAvatar";
    public const string RequestAchievementInformation = "RequestAchievementInformation";
    public const string RequestPlatformInformation = "RequestPlatformInformation";
    public const string Log = "Log";

    // Keyboard
    public const string SendKeyboardText = "SendKeyboardText";

    // Web app overlays
    public const string RequestOverlayIDs = "RequestOverlayIDs";
    public const string RequestUpdateOverlayCanvasSize = "RequestUpdateOverlayCanvasSize";

    // Setup
    public const string RequestSetupState = "RequestSetupState";
    public const string SetupAction = "SetupAction";
    public const string UpdateTutorialTargetRect = "UpdateTutorialTargetRect";

    // Events
    public const string SubscribeToEvents = "SubscribeToEvents";
    public const string UnsubscribeToEvents = "UnsubscribeToEvents";

    // Replies and events sent by XSOverlay
    public const string UpdateDateTime = "UpdateDateTime";
    public const string UpdateDeviceInformation = "UpdateDeviceInformation";
    public const string UpdateTheme = "UpdateTheme";
    public const string UpdateThemeList = "UpdateThemeList";
    public const string UpdateLayoutModeState = "UpdateLayoutModeState";
    public const string UpdateMediaPlayer = "UpdateMediaPlayer";
    public const string UpdateKeyboardLayout = "UpdateKeyboardLayout";
    public const string UpdateKeyboardState = "UpdateKeyboardState";
    public const string UpdateLanguageList = "UpdateLanguageList";
    public const string UpdateLanguageMap = "UpdateLanguageMap";
    public const string UpdateWindowList = "UpdateWindowList";
    public const string UpdateActiveOverlayInformation = "UpdateActiveOverlayInformation";
    public const string UpdateSettings = "UpdateSettings";
    public const string UpdateRuntimePerformance = "UpdateRuntimePerformance";
    public const string UpdateSteamAvatar = "UpdateSteamAvatar";
    public const string UpdateAchievementStatus = "UpdateAchievementStatus";
    public const string UpdateOverlayIDs = "UpdateOverlayIDs";
    public const string UpdateLayoutInfo = "UpdateLayoutInfo";
    public const string UpdatePlatformInformation = "UpdatePlatformInformation";
    public const string KeyboardTextSent = "KeyboardTextSent";
    public const string Notification = "Notification";
    public const string UpdateDashboardState = "UpdateDashboardState";
    public const string UpdateSetupState = "UpdateSetupState";
}
