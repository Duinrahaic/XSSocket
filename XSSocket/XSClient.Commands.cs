using System.Globalization;
using XSSocket.Models;

namespace XSSocket;

public sealed partial class XSClient
{
    private const int LayoutSlots = 8;

    // Overlays

    /// <summary>Opens or closes Layout Mode. Replies with <see cref="LayoutModeUpdated"/> to subscribers.</summary>
    public Task ToggleLayoutModeAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.ToggleLayoutMode, cancellationToken: cancellationToken);

    /// <summary>Shows or hides the performance overlay.</summary>
    public Task TogglePerformanceStatsAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.TogglePerformanceStats, cancellationToken: cancellationToken);

    /// <summary>Creates a desktop capture overlay.</summary>
    public Task CreateOverlayAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.Create, cancellationToken: cancellationToken);

    /// <summary>Creates a web browser overlay.</summary>
    public Task CreateWebBrowserAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.CreateWebBrowser, cancellationToken: cancellationToken);

    /// <summary>Recenters the overlay space.</summary>
    public Task RecenterAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.Recenter, cancellationToken: cancellationToken);

    /// <summary>Opens or closes the keyboard.</summary>
    public Task ToggleKeyboardAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.Keyboard, cancellationToken: cancellationToken);

    /// <summary>Opens or closes the settings panel.</summary>
    public Task ToggleSettingsAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.Settings, cancellationToken: cancellationToken);

    /// <summary>Hides the settings panel.</summary>
    public Task CloseSettingsAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.CloseSettings, cancellationToken: cancellationToken);

    /// <summary>Asks the user to confirm deleting every overlay.</summary>
    public Task DeleteAllAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.DeleteAll, cancellationToken: cancellationToken);

    /// <summary>Opens or closes the window switcher.</summary>
    public Task ToggleWindowSwitcherAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.WindowSwitcher, cancellationToken: cancellationToken);

    /// <summary>Opens or closes the active overlay's settings panel.</summary>
    public Task ToggleWindowSettingsAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.WindowSettings, cancellationToken: cancellationToken);

    /// <summary>Opens or closes the active overlay's window picker.</summary>
    public Task ToggleWindowSelectAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.WindowSelect, cancellationToken: cancellationToken);

    /// <summary>Deletes the active overlay.</summary>
    public Task DeleteActiveOverlayAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.WindowDelete, cancellationToken: cancellationToken);

    /// <summary>Changes a setting on the active overlay.</summary>
    public Task SetActiveOverlaySettingAsync(XSActiveOverlaySetting setting, string value,
        CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.SetActiveOverlaySetting, new SettingPayload(setting.ToString(), value, null),
            cancellationToken: cancellationToken);

    /// <inheritdoc cref="SetActiveOverlaySettingAsync(XSActiveOverlaySetting, string, CancellationToken)"/>
    public Task SetActiveOverlaySettingAsync(XSActiveOverlaySetting setting, bool value,
        CancellationToken cancellationToken = default) =>
        SetActiveOverlaySettingAsync(setting, Format(value), cancellationToken);

    /// <inheritdoc cref="SetActiveOverlaySettingAsync(XSActiveOverlaySetting, string, CancellationToken)"/>
    public Task SetActiveOverlaySettingAsync(XSActiveOverlaySetting setting, float value,
        CancellationToken cancellationToken = default) =>
        SetActiveOverlaySettingAsync(setting, Format(value), cancellationToken);

    /// <inheritdoc cref="SetActiveOverlaySettingAsync(XSActiveOverlaySetting, string, CancellationToken)"/>
    public Task SetActiveOverlaySettingAsync(XSActiveOverlaySetting setting, int value,
        CancellationToken cancellationToken = default) =>
        SetActiveOverlaySettingAsync(setting, Format(value), cancellationToken);

    /// <summary>Moves the active overlay to a tracking space.</summary>
    public Task SetActiveOverlayTrackingSpaceAsync(XSTrackingSpace trackingSpace,
        CancellationToken cancellationToken = default) =>
        SetActiveOverlaySettingAsync(XSActiveOverlaySetting.TrackingSpace, (int)trackingSpace, cancellationToken);

    /// <summary>Replies with <see cref="ActiveOverlayUpdated"/> when an overlay is active.</summary>
    public Task RequestActiveOverlayAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.RequestActiveOverlayInformation, cancellationToken: cancellationToken);

    /// <summary>Replies with <see cref="WindowListUpdated"/>.</summary>
    public Task RequestWindowListAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.RequestWindowList, cancellationToken: cancellationToken);

    /// <summary>Replies with <see cref="LayoutModeUpdated"/>.</summary>
    public Task RequestLayoutModeAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.RequestLayoutModeState, cancellationToken: cancellationToken);

    // Layouts

    /// <summary>Loads a saved layout. Replies with <see cref="LayoutInfoUpdated"/>.</summary>
    /// <param name="slot">0 to 7.</param>
    /// <param name="cancellationToken">Cancels the send.</param>
    public Task LoadLayoutAsync(int slot, CancellationToken cancellationToken = default) =>
        SendLayoutAsync(XSCommands.LoadLayout, slot, cancellationToken);

    /// <summary>Saves the current overlays to a layout slot. Replies with <see cref="LayoutInfoUpdated"/>.</summary>
    /// <param name="slot">0 to 7.</param>
    /// <param name="cancellationToken">Cancels the send.</param>
    public Task SaveLayoutAsync(int slot, CancellationToken cancellationToken = default) =>
        SendLayoutAsync(XSCommands.SaveLayout, slot, cancellationToken);

    /// <summary>Deletes a saved layout. Replies with <see cref="LayoutInfoUpdated"/>.</summary>
    /// <param name="slot">0 to 7.</param>
    /// <param name="cancellationToken">Cancels the send.</param>
    public Task DeleteLayoutAsync(int slot, CancellationToken cancellationToken = default) =>
        SendLayoutAsync(XSCommands.DeleteLayout, slot, cancellationToken);

    /// <summary>Makes a layout load the first time Layout Mode opens. Replies with <see cref="LayoutInfoUpdated"/>.</summary>
    /// <param name="slot">0 to 7.</param>
    /// <param name="cancellationToken">Cancels the send.</param>
    public Task FavoriteLayoutAsync(int slot, CancellationToken cancellationToken = default) =>
        SendLayoutAsync(XSCommands.FavoriteLayout, slot, cancellationToken);

    /// <summary>Replies with <see cref="LayoutInfoUpdated"/>.</summary>
    public Task RequestLayoutInfoAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.RequestLayoutInfo, cancellationToken: cancellationToken);

    private Task SendLayoutAsync(string command, int slot, CancellationToken cancellationToken)
    {
        Guard.InRange(slot, 0, LayoutSlots - 1, nameof(slot));
        return SendAsync(command, raw: Format(slot), cancellationToken: cancellationToken);
    }

    // Notifications

    /// <summary>Shows a notification.</summary>
    public Task SendNotificationAsync(XSNotification notification, CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.SendNotification, notification, cancellationToken: cancellationToken);

    /// <summary>Plays a sound.</summary>
    public Task PlayAudioAsync(XSAudioClip clip, CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.PlayAudio, clip, cancellationToken: cancellationToken);

    /// <summary>Plays haptic feedback on a device.</summary>
    public Task PlayDeviceHapticsAsync(XSHaptics haptics, CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.PlayDeviceHaptics, haptics, cancellationToken: cancellationToken);

    // Settings

    /// <summary>Changes an XSOverlay setting.</summary>
    /// <param name="internalName">A setting key, such as <c>nameof(XSSettings.UseDarkTheme)</c>.</param>
    /// <param name="value">The new value. Dropdowns take the option index.</param>
    /// <param name="fullUpdate">False skips publishing <see cref="SettingsUpdated"/> to subscribers.</param>
    /// <param name="cancellationToken">Cancels the send.</param>
    public Task SetSystemSettingAsync(string internalName, string value, bool? fullUpdate = null,
        CancellationToken cancellationToken = default)
    {
        Guard.NotNullOrWhiteSpace(internalName, nameof(internalName));
        return SendAsync(XSCommands.SetXSOverlaySystemSetting, new SettingPayload(internalName, value, fullUpdate),
            cancellationToken: cancellationToken);
    }

    /// <inheritdoc cref="SetSystemSettingAsync(string, string, bool?, CancellationToken)"/>
    public Task SetSystemSettingAsync(string internalName, bool value, bool? fullUpdate = null,
        CancellationToken cancellationToken = default) =>
        SetSystemSettingAsync(internalName, Format(value), fullUpdate, cancellationToken);

    /// <inheritdoc cref="SetSystemSettingAsync(string, string, bool?, CancellationToken)"/>
    public Task SetSystemSettingAsync(string internalName, float value, bool? fullUpdate = null,
        CancellationToken cancellationToken = default) =>
        SetSystemSettingAsync(internalName, Format(value), fullUpdate, cancellationToken);

    /// <inheritdoc cref="SetSystemSettingAsync(string, string, bool?, CancellationToken)"/>
    public Task SetSystemSettingAsync(string internalName, int value, bool? fullUpdate = null,
        CancellationToken cancellationToken = default) =>
        SetSystemSettingAsync(internalName, Format(value), fullUpdate, cancellationToken);

    /// <summary>Changes the UI language. Replies with <see cref="LanguageMapUpdated"/> and <see cref="SettingsUpdated"/> to subscribers.</summary>
    /// <param name="language">The language's position in <see cref="LanguageListUpdated"/>.</param>
    /// <param name="languagePath">The language's path from <see cref="LanguageListUpdated"/>.</param>
    /// <param name="cancellationToken">Cancels the send.</param>
    public Task SetLanguageAsync(int language, string languagePath, CancellationToken cancellationToken = default)
    {
        Guard.NotNullOrWhiteSpace(languagePath, nameof(languagePath));
        return SendAsync(XSCommands.SetXSOverlaySystemSetting, new SettingPayload(nameof(XSSettings.Language), Format(language), null),
            languagePath, cancellationToken: cancellationToken);
    }

    /// <summary>Rescans the installed UI themes. Replies with <see cref="ThemeListUpdated"/> and <see cref="ThemeUpdated"/> to subscribers.</summary>
    public Task ReloadThemesAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.SetXSOverlaySystemSetting, new SettingPayload("ReloadTheme", "", null),
            cancellationToken: cancellationToken);

    /// <summary>
    /// Resets <see cref="XSSettings.SetupCompleted"/> to false, closes Settings and any active tutorial, exits Layout Mode,
    /// and opens the setup wizard. Replies with <see cref="SettingsUpdated"/> and <see cref="SetupStateUpdated"/> to subscribers.
    /// </summary>
    public Task ResetSetupAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.SetXSOverlaySystemSetting, new SettingPayload("ResetSetup", "", null),
            cancellationToken: cancellationToken);

    /// <summary>Replies with <see cref="SettingsUpdated"/>.</summary>
    public Task RequestSettingsAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.RequestGetSettings, cancellationToken: cancellationToken);

    /// <summary>Replies with <see cref="ThemeUpdated"/>.</summary>
    public Task RequestThemeAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.RequestThemeUpdate, cancellationToken: cancellationToken);

    /// <summary>Replies with <see cref="ThemeListUpdated"/>.</summary>
    public Task RequestThemeListAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.RequestThemeList, cancellationToken: cancellationToken);

    /// <summary>Replies with <see cref="LanguageListUpdated"/>.</summary>
    public Task RequestLanguageListAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.RequestUpdatedLanguageList, cancellationToken: cancellationToken);

    /// <summary>Replies with <see cref="LanguageMapUpdated"/>.</summary>
    public Task RequestLanguageMapAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.RequestUpdatedLanguageMap, cancellationToken: cancellationToken);

    /// <summary>Opens XSOverlay's SteamVR binding page.</summary>
    public Task OpenSteamVRBindingsAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.OpenSteamVRBindings, cancellationToken: cancellationToken);

    // Media

    /// <summary>Plays or pauses media.</summary>
    /// <param name="sourceId">Steam Frame only. An <see cref="XSMediaSource.Id"/>. Defaults to the active source.</param>
    /// <param name="cancellationToken">Cancels the send.</param>
    public Task MediaPlayPauseAsync(string? sourceId = null, CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.MediaPlayPause, raw: sourceId, cancellationToken: cancellationToken);

    /// <summary>Skips to the previous track.</summary>
    /// <inheritdoc cref="MediaPlayPauseAsync" path="/param"/>
    public Task MediaPreviousAsync(string? sourceId = null, CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.MediaPrevious, raw: sourceId, cancellationToken: cancellationToken);

    /// <summary>Skips to the next track.</summary>
    /// <inheritdoc cref="MediaPlayPauseAsync" path="/param"/>
    public Task MediaNextAsync(string? sourceId = null, CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.MediaNext, raw: sourceId, cancellationToken: cancellationToken);

    /// <summary>Sets what the wrist media player shows.</summary>
    public Task UpdateMediaPlayerAsync(XSMediaPlayer media, CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.UpdateMediaPlayerInformation, media, cancellationToken: cancellationToken);

    /// <summary>Replies with <see cref="MediaPlayerUpdated"/>.</summary>
    public Task RequestMediaPlayerAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.RequestMediaPlayerUpdate, cancellationToken: cancellationToken);

    // System

    /// <summary>Replies with <see cref="DateTimeUpdated"/>.</summary>
    public Task RequestDateTimeAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.RequestDateTime, cancellationToken: cancellationToken);

    /// <summary>Replies with <see cref="DeviceInformationUpdated"/>.</summary>
    public Task RequestDeviceInformationAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.RequestDeviceInformation, cancellationToken: cancellationToken);

    /// <summary>Replies with <see cref="RuntimePerformanceUpdated"/> once the next hardware sample is ready.</summary>
    public Task RequestRuntimePerformanceAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.RequestRuntimePerformance, cancellationToken: cancellationToken);

    /// <summary>Replies with <see cref="SteamAvatarUpdated"/>.</summary>
    public Task RequestSteamAvatarAsync(XSAvatarSize size = XSAvatarSize.Medium,
        CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.RequestSteamAvatar, raw: size.ToString().ToLowerInvariant(),
            cancellationToken: cancellationToken);

    /// <summary>Replies with <see cref="AchievementsUpdated"/>.</summary>
    public Task RequestAchievementsAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.RequestAchievementInformation, cancellationToken: cancellationToken);

    /// <summary>Replies with <see cref="PlatformInformationUpdated"/>.</summary>
    public Task RequestPlatformInformationAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.RequestPlatformInformation, cancellationToken: cancellationToken);

    /// <summary>Writes a line to XSOverlay's output log.</summary>
    public Task LogAsync(string message, CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.Log, raw: message, cancellationToken: cancellationToken);

    // Keyboard

    /// <summary>Types text into the focused desktop application. XSOverlay replies with <see cref="XSCommands.KeyboardTextSent"/>.</summary>
    public Task SendKeyboardTextAsync(string text, CancellationToken cancellationToken = default)
    {
        Guard.NotNullOrEmpty(text, nameof(text));
        return SendAsync(XSCommands.SendKeyboardText, raw: text, cancellationToken: cancellationToken);
    }

    // Web app overlays

    /// <summary>Replies with <see cref="OverlayIdsUpdated"/>.</summary>
    public Task RequestOverlayIdsAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.RequestOverlayIDs, cancellationToken: cancellationToken);

    /// <summary>Resizes a web app overlay's canvas.</summary>
    /// <param name="overlayHandle">A handle from <see cref="OverlayIdsUpdated"/>.</param>
    /// <param name="size">The new resolution. Each side must be between 1 and 8192.</param>
    /// <param name="cancellationToken">Cancels the send.</param>
    public Task RequestUpdateOverlayCanvasSizeAsync(ulong overlayHandle, XSCanvasSize size,
        CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.RequestUpdateOverlayCanvasSize, size, Format(overlayHandle),
            cancellationToken: cancellationToken);

    // Setup

    /// <summary>Replies with <see cref="SetupStateUpdated"/>.</summary>
    public Task RequestSetupStateAsync(CancellationToken cancellationToken = default) =>
        SendAsync(XSCommands.RequestSetupState, cancellationToken: cancellationToken);

    /// <summary>Controls the setup wizard or interactive tutorial. Replies with <see cref="SetupStateUpdated"/> to subscribers.</summary>
    public Task SendSetupActionAsync(XSSetupAction action, CancellationToken cancellationToken = default)
    {
        Guard.NotNull(action, nameof(action));
        Guard.NotNullOrWhiteSpace(action.Action, nameof(action));
        return SendAsync(XSCommands.SetupAction, action, cancellationToken: cancellationToken);
    }

    /// <summary>Updates the normalized UV coordinates that anchor the tutorial callout arrow.</summary>
    public Task UpdateTutorialTargetRectAsync(XSTutorialTargetRect target, CancellationToken cancellationToken = default)
    {
        Guard.Defined(target.Surface, nameof(target));
        Guard.InRange(target.Stage, 0, 9, nameof(target));
        Guard.InRange(target.U, 0f, 1f, nameof(target));
        Guard.InRange(target.V, 0f, 1f, nameof(target));
        return SendAsync(XSCommands.UpdateTutorialTargetRect, target, cancellationToken: cancellationToken);
    }

    // Events

    /// <summary>
    /// Subscribes to event groups. XSOverlay sends each group's current state right away, then again on every change.
    /// </summary>
    /// <param name="tags">The groups to subscribe to. Subscribes to every group when empty.</param>
    public Task SubscribeAsync(params XSSubscriptionTag[] tags) =>
        SendAsync(XSCommands.SubscribeToEvents, TagNames(tags));

    /// <summary>Unsubscribes from event groups.</summary>
    /// <param name="tags">The groups to unsubscribe from. Unsubscribes from every group when empty.</param>
    public Task UnsubscribeAsync(params XSSubscriptionTag[] tags) =>
        SendAsync(XSCommands.UnsubscribeToEvents, TagNames(tags));

    private static string[] TagNames(XSSubscriptionTag[] tags) =>
        (tags.Length == 0 ? (XSSubscriptionTag[])Enum.GetValues(typeof(XSSubscriptionTag)) : tags).Select(tag => tag.ToString()).ToArray();

    private static string Format(bool value) => value ? "true" : "false";
    private static string Format(float value) => value.ToString(CultureInfo.InvariantCulture);
    private static string Format(int value) => value.ToString(CultureInfo.InvariantCulture);
    private static string Format(ulong value) => value.ToString(CultureInfo.InvariantCulture);
}
