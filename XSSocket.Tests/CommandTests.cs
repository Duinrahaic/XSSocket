using System.Globalization;
using System.Text.Json;
using XSSocket.Models;

namespace XSSocket.Tests;

/// <summary>
/// Checks the exact JSON each command puts on the wire, as XSOverlay 1.0.724 reads it.
/// </summary>
public sealed class CommandTests : XSClientTest
{
    public static TheoryData<string, string> NoPayloadCommands => new()
    {
        { nameof(XSClient.ToggleLayoutModeAsync), "ToggleLayoutMode" },
        { nameof(XSClient.TogglePerformanceStatsAsync), "TogglePerformanceStats" },
        { nameof(XSClient.CreateOverlayAsync), "Create" },
        { nameof(XSClient.CreateWebBrowserAsync), "CreateWebBrowser" },
        { nameof(XSClient.RecenterAsync), "Recenter" },
        { nameof(XSClient.ToggleKeyboardAsync), "Keyboard" },
        { nameof(XSClient.ToggleSettingsAsync), "Settings" },
        { nameof(XSClient.CloseSettingsAsync), "CloseSettings" },
        { nameof(XSClient.DeleteAllAsync), "DeleteAll" },
        { nameof(XSClient.ToggleWindowSwitcherAsync), "WindowSwitcher" },
        { nameof(XSClient.ToggleWindowSettingsAsync), "WindowSettings" },
        { nameof(XSClient.ToggleWindowSelectAsync), "WindowSelect" },
        { nameof(XSClient.DeleteActiveOverlayAsync), "WindowDelete" },
        { nameof(XSClient.RequestActiveOverlayAsync), "RequestActiveOverlayInformation" },
        { nameof(XSClient.RequestWindowListAsync), "RequestWindowList" },
        { nameof(XSClient.RequestLayoutModeAsync), "RequestLayoutModeState" },
        { nameof(XSClient.RequestLayoutInfoAsync), "RequestLayoutInfo" },
        { nameof(XSClient.RequestSettingsAsync), "RequestGetSettings" },
        { nameof(XSClient.RequestThemeAsync), "RequestThemeUpdate" },
        { nameof(XSClient.RequestThemeListAsync), "RequestThemeList" },
        { nameof(XSClient.RequestLanguageListAsync), "RequestUpdatedLanguageList" },
        { nameof(XSClient.RequestLanguageMapAsync), "RequestUpdatedLanguageMap" },
        { nameof(XSClient.OpenSteamVRBindingsAsync), "OpenSteamVRBindings" },
        { nameof(XSClient.MediaPlayPauseAsync), "MediaPlayPause" },
        { nameof(XSClient.MediaPreviousAsync), "MediaPrevious" },
        { nameof(XSClient.MediaNextAsync), "MediaNext" },
        { nameof(XSClient.RequestMediaPlayerAsync), "RequestMediaPlayerUpdate" },
        { nameof(XSClient.RequestDateTimeAsync), "RequestDateTime" },
        { nameof(XSClient.RequestDeviceInformationAsync), "RequestDeviceInformation" },
        { nameof(XSClient.RequestRuntimePerformanceAsync), "RequestRuntimePerformance" },
        { nameof(XSClient.RequestAchievementsAsync), "RequestAchievementInformation" },
        { nameof(XSClient.RequestPlatformInformationAsync), "RequestPlatformInformation" },
        { nameof(XSClient.RequestOverlayIdsAsync), "RequestOverlayIDs" },
        { nameof(XSClient.RequestSetupStateAsync), "RequestSetupState" },
    };

    [Theory]
    [MemberData(nameof(NoPayloadCommands))]
    public async Task Commands_without_a_payload_send_their_command_name(string method, string command)
    {
        var send = typeof(XSClient).GetMethod(method)!;
        var arguments = send.GetParameters().Select(p => p.ParameterType == typeof(CancellationToken) ? CancellationToken.None : p.DefaultValue).ToArray();
        await (Task)send.Invoke(Client, arguments)!;

        var message = await Server.ReceiveAsync();
        Assert.Equal(command, message.GetProperty("command").GetString());
        Assert.Equal("xsoverlay", message.GetProperty("target").GetString());
        Assert.Equal(ClientName, message.GetProperty("sender").GetString());
        Assert.False(message.TryGetProperty("jsonData", out _));
        Assert.False(message.TryGetProperty("rawData", out _));
    }

    [Fact]
    public async Task Notification_is_sent_as_a_json_string_with_XSOverlay_field_names()
    {
        await Client.SendNotificationAsync(new XSNotification { Title = "Hello", Content = "World", Timeout = 5 });

        var message = await Server.ReceiveAsync();
        Assert.Equal("SendNotification", message.GetProperty("command").GetString());
        Assert.Equal(JsonValueKind.String, message.GetProperty("jsonData").ValueKind);

        var data = FakeXSOverlay.JsonData(message);
        Assert.Equal("Hello", data.GetProperty("title").GetString());
        Assert.Equal("World", data.GetProperty("content").GetString());
        Assert.Equal(5f, data.GetProperty("timeout").GetSingle());
        Assert.Equal(1, data.GetProperty("type").GetInt32()); // XSOverlay drops any other type.
        Assert.Equal(400f, data.GetProperty("width").GetSingle());
        Assert.Equal("default", data.GetProperty("icon").GetString());
    }

    [Fact]
    public async Task Audio_clip_sends_position_as_an_array()
    {
        await Client.PlayAudioAsync(new XSAudioClip { AudioPath = @"C:\a.ogg", Volume = 0.5f, Spatial = true, SpatialPosition = [1, 2, 3] });

        var data = FakeXSOverlay.JsonData(await Server.ReceiveAsync());
        Assert.Equal(@"C:\a.ogg", data.GetProperty("audioPath").GetString());
        Assert.Equal(0.5f, data.GetProperty("volume").GetSingle());
        Assert.True(data.GetProperty("spatial").GetBoolean());
        Assert.Equal([1f, 2f, 3f], data.GetProperty("spatialPosition").EnumerateArray().Select(v => v.GetSingle()));
    }

    [Fact]
    public async Task Haptics_send_device_and_duration()
    {
        await Client.PlayDeviceHapticsAsync(new XSHaptics { DeviceId = "leftcontroller", Duration = 2000 });

        var message = await Server.ReceiveAsync();
        Assert.Equal("PlayDeviceHaptics", message.GetProperty("command").GetString());
        var data = FakeXSOverlay.JsonData(message);
        Assert.Equal("leftcontroller", data.GetProperty("deviceId").GetString());
        Assert.Equal(2000f, data.GetProperty("duration").GetSingle());
    }

    [Fact]
    public async Task Media_player_update_sends_the_media_fields()
    {
        await Client.UpdateMediaPlayerAsync(new XSMediaPlayer { Title = "Song", Artist = "Band" });

        var message = await Server.ReceiveAsync();
        Assert.Equal("UpdateMediaPlayerInformation", message.GetProperty("command").GetString());
        var data = FakeXSOverlay.JsonData(message);
        Assert.Equal("Song", data.GetProperty("title").GetString());
        Assert.Equal("Band", data.GetProperty("artist").GetString());
        Assert.False(data.TryGetProperty("album", out _)); // Unset fields are left out.
    }

    [Fact]
    public async Task System_setting_values_are_strings_and_fullUpdate_is_omitted_by_default()
    {
        await Client.SetSystemSettingAsync(nameof(XSSettings.UseDarkTheme), false);

        var data = FakeXSOverlay.JsonData(await Server.ReceiveAsync());
        Assert.Equal("UseDarkTheme", data.GetProperty("internalName").GetString());
        Assert.Equal("false", data.GetProperty("value").GetString());
        Assert.False(data.TryGetProperty("fullUpdate", out _));
    }

    [Fact]
    public async Task System_setting_sends_fullUpdate_when_given()
    {
        await Client.SetSystemSettingAsync(nameof(XSSettings.DateFormat), 2, fullUpdate: false);

        var message = await Server.ReceiveAsync();
        Assert.Equal("SetXSOverlaySystemSetting", message.GetProperty("command").GetString());
        var data = FakeXSOverlay.JsonData(message);
        Assert.Equal("2", data.GetProperty("value").GetString());
        Assert.False(data.GetProperty("fullUpdate").GetBoolean());
    }

    [Fact]
    public async Task Numbers_are_formatted_the_same_in_every_culture()
    {
        var culture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("de-DE"); // Uses a comma as the decimal separator.
        try
        {
            await Client.SetActiveOverlaySettingAsync(XSActiveOverlaySetting.Opacity, 0.5f);
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }

        var message = await Server.ReceiveAsync();
        Assert.Equal("SetActiveOverlaySetting", message.GetProperty("command").GetString());
        var data = FakeXSOverlay.JsonData(message);
        Assert.Equal("Opacity", data.GetProperty("internalName").GetString());
        Assert.Equal("0.5", data.GetProperty("value").GetString());
    }

    [Fact]
    public async Task Tracking_space_is_sent_as_its_index()
    {
        await Client.SetActiveOverlayTrackingSpaceAsync(XSTrackingSpace.LeftController);

        var data = FakeXSOverlay.JsonData(await Server.ReceiveAsync());
        Assert.Equal("TrackingSpace", data.GetProperty("internalName").GetString());
        Assert.Equal("3", data.GetProperty("value").GetString());
    }

    [Theory]
    [InlineData("LoadLayout")]
    [InlineData("SaveLayout")]
    [InlineData("DeleteLayout")]
    [InlineData("FavoriteLayout")]
    public async Task Layout_commands_send_the_slot_as_raw_data(string command)
    {
        var send = typeof(XSClient).GetMethod(command + "Async")!;
        await (Task)send.Invoke(Client, [7, CancellationToken.None])!;

        var message = await Server.ReceiveAsync();
        Assert.Equal(command, message.GetProperty("command").GetString());
        Assert.Equal("7", message.GetProperty("rawData").GetString());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(8)]
    public async Task Layout_slots_outside_0_to_7_are_rejected(int slot)
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => Client.LoadLayoutAsync(slot));
    }

    [Fact]
    public async Task Steam_avatar_size_is_sent_lowercase()
    {
        await Client.RequestSteamAvatarAsync(XSAvatarSize.Large);

        var message = await Server.ReceiveAsync();
        Assert.Equal("RequestSteamAvatar", message.GetProperty("command").GetString());
        Assert.Equal("large", message.GetProperty("rawData").GetString());
    }

    [Fact]
    public async Task Log_and_keyboard_text_use_raw_data()
    {
        await Client.LogAsync("hello log");
        await Client.SendKeyboardTextAsync("typed");

        var log = await Server.ReceiveAsync();
        Assert.Equal("Log", log.GetProperty("command").GetString());
        Assert.Equal("hello log", log.GetProperty("rawData").GetString());

        var keyboard = await Server.ReceiveAsync();
        Assert.Equal("SendKeyboardText", keyboard.GetProperty("command").GetString());
        Assert.Equal("typed", keyboard.GetProperty("rawData").GetString());
    }

    [Fact]
    public async Task Canvas_resize_sends_the_handle_as_raw_data_and_the_size_as_json()
    {
        await Client.RequestUpdateOverlayCanvasSizeAsync(12345678901234567890UL, new XSCanvasSize(1024, 768));

        var message = await Server.ReceiveAsync();
        Assert.Equal("RequestUpdateOverlayCanvasSize", message.GetProperty("command").GetString());
        Assert.Equal("12345678901234567890", message.GetProperty("rawData").GetString());
        var data = FakeXSOverlay.JsonData(message);
        Assert.Equal(1024, data.GetProperty("width").GetInt32());
        Assert.Equal(768, data.GetProperty("height").GetInt32());
    }

    [Fact]
    public async Task Subscribing_with_no_tags_subscribes_to_every_group()
    {
        await Client.SubscribeAsync();

        var message = await Server.ReceiveAsync();
        Assert.Equal("SubscribeToEvents", message.GetProperty("command").GetString());
        var tags = FakeXSOverlay.JsonData(message).EnumerateArray().Select(t => t.GetString()).ToArray();
        Assert.Equal(Enum.GetNames<XSSubscriptionTag>(), tags);
        Assert.Contains("Notifications", tags);
        Assert.Contains("DashboardState", tags);
        Assert.Contains("SetupState", tags);
    }

    [Fact]
    public async Task Reset_setup_sends_the_ResetSetup_system_setting()
    {
        await Client.ResetSetupAsync();

        var message = await Server.ReceiveAsync();
        Assert.Equal("SetXSOverlaySystemSetting", message.GetProperty("command").GetString());
        var data = FakeXSOverlay.JsonData(message);
        Assert.Equal("ResetSetup", data.GetProperty("internalName").GetString());
        Assert.Equal("", data.GetProperty("value").GetString());
        Assert.False(data.TryGetProperty("fullUpdate", out _));
    }

    [Fact]
    public async Task Setup_action_setStep_sends_action_and_step()
    {
        await Client.SendSetupActionAsync(XSSetupAction.SetStep(4));

        var message = await Server.ReceiveAsync();
        Assert.Equal("SetupAction", message.GetProperty("command").GetString());
        var data = FakeXSOverlay.JsonData(message);
        Assert.Equal("setStep", data.GetProperty("action").GetString());
        Assert.Equal(4, data.GetProperty("step").GetInt32());
        Assert.False(data.TryGetProperty("enabled", out _));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    public void Setup_step_outside_1_to_6_is_rejected(int step)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => XSSetupAction.SetStep(step));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Setup_action_setSetupMusic_sends_action_and_enabled(bool enabled)
    {
        await Client.SendSetupActionAsync(XSSetupAction.SetSetupMusic(enabled));

        var message = await Server.ReceiveAsync();
        Assert.Equal("SetupAction", message.GetProperty("command").GetString());
        var data = FakeXSOverlay.JsonData(message);
        Assert.Equal("setSetupMusic", data.GetProperty("action").GetString());
        Assert.Equal(enabled, data.GetProperty("enabled").GetBoolean());
        Assert.False(data.TryGetProperty("step", out _));
    }

    public static TheoryData<XSSetupAction, string> SimpleSetupActions => new()
    {
        { XSSetupAction.Skip(), "skip" },
        { XSSetupAction.Dismiss(), "dismiss" },
        { XSSetupAction.FinishTutorial(), "finishTutorial" },
        { XSSetupAction.CompleteSetup(), "completeSetup" },
        { XSSetupAction.StartTutorial(), "startTutorial" },
        { XSSetupAction.AdvanceTutorial(), "advanceTutorial" },
    };

    [Theory]
    [MemberData(nameof(SimpleSetupActions))]
    public async Task Simple_setup_actions_send_only_action(XSSetupAction action, string expectedAction)
    {
        await Client.SendSetupActionAsync(action);

        var message = await Server.ReceiveAsync();
        Assert.Equal("SetupAction", message.GetProperty("command").GetString());
        var data = FakeXSOverlay.JsonData(message);
        Assert.Equal(expectedAction, data.GetProperty("action").GetString());
        Assert.False(data.TryGetProperty("step", out _));
        Assert.False(data.TryGetProperty("enabled", out _));
    }

    [Fact]
    public async Task Setup_action_rejects_null_or_blank_action()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Client.SendSetupActionAsync(null!));
        await Assert.ThrowsAsync<ArgumentException>(() => Client.SendSetupActionAsync(new XSSetupAction { Action = "  " }));
    }

    [Theory]
    [InlineData(XSTutorialSurface.Wrist, "Wrist", 0, 0f, 1f)]
    [InlineData(XSTutorialSurface.WindowToolbar, "WindowToolbar", 9, 0.25f, 0.75f)]
    public async Task Tutorial_target_rect_sends_surface_name_stage_and_uv(
        XSTutorialSurface surface, string expectedSurface, int stage, float u, float v)
    {
        await Client.UpdateTutorialTargetRectAsync(new XSTutorialTargetRect(surface, stage, u, v));

        var message = await Server.ReceiveAsync();
        Assert.Equal("UpdateTutorialTargetRect", message.GetProperty("command").GetString());
        var data = FakeXSOverlay.JsonData(message);
        Assert.Equal(expectedSurface, data.GetProperty("surface").GetString());
        Assert.Equal(stage, data.GetProperty("stage").GetInt32());
        Assert.Equal(u, data.GetProperty("u").GetSingle());
        Assert.Equal(v, data.GetProperty("v").GetSingle());
    }

    [Theory]
    [InlineData((XSTutorialSurface)99, 0, 0.5f, 0.5f)]
    [InlineData(XSTutorialSurface.Wrist, -1, 0.5f, 0.5f)]
    [InlineData(XSTutorialSurface.Wrist, 10, 0.5f, 0.5f)]
    [InlineData(XSTutorialSurface.Wrist, 0, -0.01f, 0.5f)]
    [InlineData(XSTutorialSurface.Wrist, 0, 1.01f, 0.5f)]
    [InlineData(XSTutorialSurface.Wrist, 0, float.NaN, 0.5f)]
    [InlineData(XSTutorialSurface.Wrist, 0, 0.5f, float.PositiveInfinity)]
    public async Task Tutorial_target_rect_rejects_invalid_values(XSTutorialSurface surface, int stage, float u, float v)
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => Client.UpdateTutorialTargetRectAsync(new XSTutorialTargetRect(surface, stage, u, v)));
    }

    [Fact]
    public async Task Unsubscribing_sends_only_the_given_tags()
    {
        await Client.UnsubscribeAsync(XSSubscriptionTag.DateAndTime, XSSubscriptionTag.Performance);

        var message = await Server.ReceiveAsync();
        Assert.Equal("UnsubscribeToEvents", message.GetProperty("command").GetString());
        Assert.Equal(["DateAndTime", "Performance"], FakeXSOverlay.JsonData(message).EnumerateArray().Select(t => t.GetString()));
    }

    [Fact]
    public async Task SendAsync_can_target_another_client()
    {
        await Client.SendAsync("CustomCommand", new { hello = "world" }, "raw", target: "OtherApp");

        var message = await Server.ReceiveAsync();
        Assert.Equal("OtherApp", message.GetProperty("target").GetString());
        Assert.Equal("CustomCommand", message.GetProperty("command").GetString());
        Assert.Equal("raw", message.GetProperty("rawData").GetString());
        Assert.Equal("world", FakeXSOverlay.JsonData(message).GetProperty("hello").GetString());
    }
}
