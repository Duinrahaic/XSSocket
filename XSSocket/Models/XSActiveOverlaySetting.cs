#pragma warning disable CS1591 // Member names mirror XSOverlay's payloads.

namespace XSSocket.Models;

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
