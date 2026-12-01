#pragma warning disable CS1591 // Member names mirror XSOverlay's own enums.

namespace XSSocket.Models;

/// <summary>Event groups that can be subscribed to with <see cref="XSClient.SubscribeAsync"/>.</summary>
public enum XSSubscriptionTag
{
    DateAndTime,
    DeviceInformation,
    Theme,
    LayoutMode,
    MediaPlayer,
    KeyboardLayout,
    KeyboardState,
    Languages,
    LanguageMap,
    WindowList,
    ActiveOverlay,
    Settings,
    Performance,
    Notifications,
}

/// <summary>Settings that can be changed on the active overlay.</summary>
public enum XSActiveOverlaySetting
{
    Pin,
    AutoHide,
    Lock,
    BlockInput,
    /// <summary>0 to 1.</summary>
    Opacity,
    /// <summary>0 to 1.</summary>
    Brightness,
    MaxFPS,
    MinFPS,
    /// <summary>See <see cref="XSTrackingSpace"/>.</summary>
    TrackingSpace,
    /// <summary>A window ID from <see cref="XSClient.RequestWindowListAsync"/>.</summary>
    CaptureSelect,
    /// <summary>Web browser overlays only.</summary>
    SpatializeAudio,
}

public enum XSTrackingSpace
{
    World = 0,
    Hmd = 1,
    RightController = 2,
    LeftController = 3,
}

public enum XSAvatarSize
{
    Small,
    Medium,
    Large,
}

public enum XSDeviceClass
{
    Unknown = 0,
    Hmd = 1,
    Controller = 2,
    Tracker = 3,
    BaseStation = 4,
}

public enum XSDeviceType
{
    Unknown = 0,
    Index = 1,
    Vive = 2,
    Oculus = 3,
    OculusRiftCV1 = 4,
    OculusRiftS = 5,
    WindowsMixedReality = 6,
    Pimax = 7,
    Tundra = 8,
}

public enum XSHardwareType
{
    Generic = 0,
    Gpu = 1,
    Cpu = 2,
    Memory = 3,
}

public enum XSHardwareManufacturer
{
    Nvidia = 0,
    Amd = 1,
    Intel = 2,
    Generic = 3,
}

public enum XSThemeType
{
    None = 0,
    Standard = 1,
    Media = 2,
}
