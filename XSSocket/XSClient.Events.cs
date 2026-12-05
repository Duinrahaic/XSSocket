using System.Text.Json;
using XSSocket.Models;

namespace XSSocket;

public sealed partial class XSClient
{
    /// <summary><c>UpdateDateTime</c>. Sent every second to <see cref="XSSubscriptionTag.DateAndTime"/> subscribers.</summary>
    public event Action<XSDateTime>? DateTimeUpdated;

    /// <summary><c>UpdateDeviceInformation</c>. Sent every 5 seconds to <see cref="XSSubscriptionTag.DeviceInformation"/> subscribers.</summary>
    public event Action<IReadOnlyList<XSDevice>>? DeviceInformationUpdated;

    /// <summary><c>UpdateTheme</c>.</summary>
    public event Action<XSTheme>? ThemeUpdated;

    /// <summary><c>UpdateThemeList</c>. Installed UI themes, <c>Default</c> first.</summary>
    public event Action<IReadOnlyList<XSThemeInfo>>? ThemeListUpdated;

    /// <summary><c>UpdateLayoutModeState</c>. True while Layout Mode is open.</summary>
    public event Action<bool>? LayoutModeUpdated;

    /// <summary><c>UpdateMediaPlayer</c>.</summary>
    public event Action<XSMediaPlayer>? MediaPlayerUpdated;

    /// <summary><c>UpdateLanguageList</c>. Maps each language's display name to its folder.</summary>
    public event Action<IReadOnlyDictionary<string, string>>? LanguageListUpdated;

    /// <summary><c>UpdateLanguageMap</c>. Every UI string, keyed by translation key.</summary>
    public event Action<IReadOnlyDictionary<string, string>>? LanguageMapUpdated;

    /// <summary><c>UpdateWindowList</c>. Capturable windows keyed by window ID.</summary>
    public event Action<IReadOnlyDictionary<int, XSWindow>>? WindowListUpdated;

    /// <summary><c>UpdateActiveOverlayInformation</c>.</summary>
    public event Action<XSActiveOverlay>? ActiveOverlayUpdated;

    /// <summary><c>UpdateSettings</c>.</summary>
    public event Action<XSSettings>? SettingsUpdated;

    /// <summary><c>UpdateRuntimePerformance</c>.</summary>
    public event Action<XSRuntimePerformance>? RuntimePerformanceUpdated;

    /// <summary><c>UpdateSteamAvatar</c>. PNG image bytes.</summary>
    public event Action<byte[]>? SteamAvatarUpdated;

    /// <summary><c>UpdateAchievementStatus</c>. Whether each achievement ID is unlocked.</summary>
    public event Action<IReadOnlyDictionary<string, bool>>? AchievementsUpdated;

    /// <summary><c>UpdateOverlayIDs</c>. Maps each web app overlay's page URL to its overlay handle.</summary>
    public event Action<IReadOnlyDictionary<string, ulong>>? OverlayIdsUpdated;

    /// <summary><c>UpdateLayoutInfo</c>.</summary>
    public event Action<XSLayoutInfo>? LayoutInfoUpdated;

    /// <summary><c>UpdatePlatformInformation</c>.</summary>
    public event Action<XSPlatformInformation>? PlatformInformationUpdated;

    /// <summary><c>Notification</c>. Sent to <see cref="XSSubscriptionTag.Notifications"/> subscribers for every notification shown.</summary>
    public event Action<XSNotification>? NotificationShown;

    /// <summary><c>UpdateKeyboardLayout</c>. The payload is passed through unparsed.</summary>
    public event Action<JsonElement>? KeyboardLayoutUpdated;

    /// <summary><c>UpdateKeyboardState</c>. The payload is passed through unparsed.</summary>
    public event Action<JsonElement>? KeyboardStateUpdated;

    /// <summary><c>UpdateDashboardState</c>. Sent to <see cref="XSSubscriptionTag.DashboardState"/> subscribers when the SteamVR Dashboard opens or closes.</summary>
    public event Action<XSDashboardState>? DashboardStateUpdated;

    /// <summary><c>UpdateSetupState</c>. Sent to <see cref="XSSubscriptionTag.SetupState"/> subscribers and in reply to <see cref="RequestSetupStateAsync"/>.</summary>
    public event Action<XSSetupState>? SetupStateUpdated;

    private Dictionary<string, Action<XSMessage>> CreateHandlers() => new()
    {
        [XSCommands.UpdateDateTime] = m => DateTimeUpdated?.Invoke(Data<XSDateTime>(m)),
        [XSCommands.UpdateDeviceInformation] = m => DeviceInformationUpdated?.Invoke(Data<XSDevice[]>(m)),
        [XSCommands.UpdateTheme] = m => ThemeUpdated?.Invoke(Data<XSTheme>(m)),
        [XSCommands.UpdateThemeList] = m => ThemeListUpdated?.Invoke(Data<XSThemeInfo[]>(m)),
        [XSCommands.UpdateLayoutModeState] = m => LayoutModeUpdated?.Invoke(bool.Parse(m.RawData ?? "")),
        [XSCommands.UpdateMediaPlayer] = m => MediaPlayerUpdated?.Invoke(Data<XSMediaPlayer>(m)),
        [XSCommands.UpdateLanguageList] = m => LanguageListUpdated?.Invoke(Data<Dictionary<string, string>>(m)),
        [XSCommands.UpdateLanguageMap] = m => LanguageMapUpdated?.Invoke(Data<Dictionary<string, string>>(m)),
        [XSCommands.UpdateWindowList] = m => WindowListUpdated?.Invoke(Data<Dictionary<int, XSWindow>>(m)),
        [XSCommands.UpdateActiveOverlayInformation] = m => ActiveOverlayUpdated?.Invoke(Data<XSActiveOverlay>(m)),
        [XSCommands.UpdateSettings] = m => SettingsUpdated?.Invoke(Data<XSSettings>(m)),
        [XSCommands.UpdateRuntimePerformance] = m => RuntimePerformanceUpdated?.Invoke(Data<XSRuntimePerformance>(m)),
        [XSCommands.UpdateSteamAvatar] = m => SteamAvatarUpdated?.Invoke(Convert.FromBase64String(m.RawData ?? "")),
        [XSCommands.UpdateAchievementStatus] = m => AchievementsUpdated?.Invoke(Data<Dictionary<string, bool>>(m)),
        [XSCommands.UpdateOverlayIDs] = m => OverlayIdsUpdated?.Invoke(Data<Dictionary<string, ulong>>(m)),
        [XSCommands.UpdateLayoutInfo] = m => LayoutInfoUpdated?.Invoke(Data<XSLayoutInfo>(m)),
        [XSCommands.UpdatePlatformInformation] = m => PlatformInformationUpdated?.Invoke(Data<XSPlatformInformation>(m)),
        [XSCommands.Notification] = m => NotificationShown?.Invoke(Data<XSNotification>(m)),
        [XSCommands.UpdateKeyboardLayout] = m => KeyboardLayoutUpdated?.Invoke(Data<JsonElement>(m)),
        [XSCommands.UpdateKeyboardState] = m => KeyboardStateUpdated?.Invoke(Data<JsonElement>(m)),
        [XSCommands.UpdateDashboardState] = m => DashboardStateUpdated?.Invoke(Data<XSDashboardState>(m)),
        [XSCommands.UpdateSetupState] = m => SetupStateUpdated?.Invoke(Data<XSSetupState>(m)),
    };

    private static T Data<T>(XSMessage message) =>
        message.Data<T>() ?? throw new JsonException($"{message.Command} arrived without data.");
}
