using System.Text.Json;
using XSSocket.Models;

namespace XSSocket.Tests;

/// <summary>
/// Sends each reply the way XSOverlay 1.0.724 serializes it and checks the matching typed event.
/// </summary>
public sealed class EventTests : XSClientTest
{
    [Fact]
    public async Task DateTime_update()
    {
        var time = await Raised<XSDateTime>(h => Client.DateTimeUpdated += h, () => Server.SendAsync(
            "UpdateDateTime", """{"Time":"06:00 AM","Date":"Tue 01/12/2026","CurrentSessionLength":"04:32:39"}"""));

        Assert.Equal("06:00 AM", time.Time);
        Assert.Equal("Tue 01/12/2026", time.Date);
        Assert.Equal("04:32:39", time.CurrentSessionLength);
    }

    [Fact]
    public async Task Device_information_update()
    {
        const string devices = """
            [{"id":3,"classification":2,"type":2,"lastUpdated":"2026-12-01T12:00:32.1865798Z","lastBatteryUpdate":"2026-12-01T11:59:00Z",
              "connection":1,"charging":true,"battery":61,"label":"L","name":"controller","timeEstimate":"2h","isSupported":true,
              "runningBatterySecondsPerPercent":[252,252,252,252,252],"runningBatteryIndex":2,"fingerprint":"abc",
              "deviceDidPingLowBattery":false,"friendlyName":"Left Controller","waitingForFirstRealBatteryUpdate":false}]
            """;
        var received = await Raised<IReadOnlyList<XSDevice>>(h => Client.DeviceInformationUpdated += h, () => Server.SendAsync("UpdateDeviceInformation", devices));

        var device = Assert.Single(received);
        Assert.Equal(3u, device.Id);
        Assert.Equal(XSDeviceClass.Controller, device.Classification);
        Assert.Equal(XSDeviceType.Vive, device.Type);
        Assert.Equal("Left Controller", device.FriendlyName);
        Assert.Equal(61f, device.Battery);
        Assert.True(device.Charging);
        Assert.Equal(new DateTime(2026, 12, 1, 12, 0, 32, DateTimeKind.Utc).AddTicks(1865798), device.LastUpdated);
        Assert.Equal(5, device.RunningBatterySecondsPerPercent.Length);
    }

    [Fact]
    public async Task Theme_update_keeps_media_theme_extras()
    {
        const string theme = """
            {"ThemeType":2,"UseMediaTheme":true,"Hi":"3F484CFF","Mid":"2F3639FF","Dark":"23292BFF","Contrast":"FFFFFFFF",
             "Accent":"01ADFDFF","Error":"E24C4BFF","Warning":"F5A623FF","Confirm":"4CD964FF","AccentBright":"01A3FFFF","Glow":"FFFFFF80"}
            """;
        var received = await Raised<XSTheme>(h => Client.ThemeUpdated += h, () => Server.SendAsync("UpdateTheme", theme));

        Assert.Equal(XSThemeType.Media, received.ThemeType);
        Assert.True(received.UseMediaTheme);
        Assert.Equal("3F484CFF", received.Hi);
        Assert.Equal("01ADFDFF", received.Accent);
        Assert.Equal("01A3FFFF", received.AccentBright);
        Assert.Equal("FFFFFF80", received.Additional!["Glow"].GetString());
    }

    [Theory]
    [InlineData("True", true)]
    [InlineData("False", false)]
    public async Task Layout_mode_update_reads_raw_data(string raw, bool open)
    {
        var received = await Raised<bool>(h => Client.LayoutModeUpdated += h, () => Server.SendAsync("UpdateLayoutModeState", raw: raw));

        Assert.Equal(open, received);
    }

    [Fact]
    public async Task Media_player_update()
    {
        var received = await Raised<XSMediaPlayer>(h => Client.MediaPlayerUpdated += h, () => Server.SendAsync(
            "UpdateMediaPlayer", """{"title":"Song","artist":"Band","album":"Album","playbackStatus":"Playing"}"""));

        Assert.Equal("Song", received.Title);
        Assert.Equal("Band", received.Artist);
        Assert.Equal("Album", received.Album);
        Assert.Equal("Playing", received.PlaybackStatus);
    }

    [Fact]
    public async Task Empty_media_player_update()
    {
        var received = await Raised<XSMediaPlayer>(h => Client.MediaPlayerUpdated += h, () => Server.SendAsync("UpdateMediaPlayer", "{}"));

        Assert.Null(received.Title);
    }

    [Fact]
    public async Task Language_list_and_map_updates()
    {
        var list = await Raised<IReadOnlyDictionary<string, string>>(h => Client.LanguageListUpdated += h, () => Server.SendAsync(
            "UpdateLanguageList", """{"English":"C:\\Lang\\en-US","日本語":"C:\\Lang\\ja-JP"}"""));
        var map = await Raised<IReadOnlyDictionary<string, string>>(h => Client.LanguageMapUpdated += h, () => Server.SendAsync(
            "UpdateLanguageMap", """{"Settings_Title":"Settings"}"""));

        Assert.Equal(@"C:\Lang\ja-JP", list["日本語"]);
        Assert.Equal("Settings", map["Settings_Title"]);
    }

    [Fact]
    public async Task Window_list_update_is_keyed_by_window_id()
    {
        const string windows = """
            {"131072":{"id":131072,"title":"Steam","icon":"iVBOR","windowPreview":null,"appName":"steam","isDesktop":false,"isPrimaryDesktop":false,"isUWP":false,"isSystem":false},
             "1":{"id":1,"title":"1 - Primary","icon":"iVBOR","windowPreview":null,"appName":null,"isDesktop":true,"isPrimaryDesktop":true,"isUWP":false,"isSystem":false}}
            """;
        var received = await Raised<IReadOnlyDictionary<int, XSWindow>>(h => Client.WindowListUpdated += h, () => Server.SendAsync("UpdateWindowList", windows));

        Assert.Equal("Steam", received[131072].Title);
        Assert.Equal("steam", received[131072].AppName);
        Assert.True(received[1].IsPrimaryDesktop);
        Assert.Null(received[1].AppName);
    }

    [Theory]
    [InlineData("5", "5")]
    [InlineData("-1", "-1")]
    [InlineData("\"remote:frame/3\"", "remote:frame/3")]
    public async Task Active_overlay_window_id_accepts_numbers_and_remote_paths(string windowId, string expected)
    {
        var overlay = $$"""
            {"windowId":{{windowId}},"handle":42239,"key":"xso.overlay.desktop.42239","isWebBrowserOverlay":false,"browserId":-1,
             "displayName":null,"spatializeAudio":true,"trackingSpace":3,"isPinned":true,"isAutoHide":false,"isLocked":false,
             "isInputBlocked":true,"brightness":1,"opacity":0.8,"frameRateLimit":144,"activeFps":60,"inactiveFps":30,"settingsPage":-1}
            """;
        var received = await Raised<XSActiveOverlay>(h => Client.ActiveOverlayUpdated += h, () => Server.SendAsync("UpdateActiveOverlayInformation", overlay));

        Assert.Equal(expected, received.WindowId);
        Assert.Equal(42239, received.Handle);
        Assert.Equal(XSTrackingSpace.LeftController, received.TrackingSpace);
        Assert.True(received.IsPinned);
        Assert.Equal(0.8f, received.Opacity);
        Assert.Equal(-1, received.SettingsPage);
    }

    [Fact]
    public async Task Settings_update_reads_every_default_setting()
    {
        var received = await Raised<XSSettings>(h => Client.SettingsUpdated += h, () => Server.SendAsync("UpdateSettings", Fixtures.DefaultSettings));

        Assert.Equal(724, received.VersionNumber);
        Assert.True(received.UseDarkTheme);
        Assert.Equal(2, received.WindowSwitchSizePreservation);
        Assert.Equal(new XSColor(0f, 0.85f, 0.65f, 1f), received.AccentColor);
        Assert.Equal(new XSVector3(0f, -0.125f, 0.55f), received.NotificationOffsets);
        Assert.False(received.WristToolbarButtons["WindowSwitcher"]);
        Assert.True(received.ResizeHandles);
        Assert.False(received.SetupCompleted);
        Assert.Null(received.Additional); // Every key XSOverlay 1.0.724 sends is modeled.
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Settings_update_reads_resize_handles(bool resizeHandles)
    {
        var payload = Fixtures.DefaultSettings.Replace(
            """    "InvertScaleGesture": false,""",
            $$"""    "InvertScaleGesture": false,{{Environment.NewLine}}    "ResizeHandles": {{(resizeHandles ? "true" : "false")}},""");
        var received = await Raised<XSSettings>(h => Client.SettingsUpdated += h, () => Server.SendAsync("UpdateSettings", payload));

        Assert.Equal(resizeHandles, received.ResizeHandles);
        Assert.Null(received.Additional);
    }

    [Fact]
    public async Task Settings_update_keeps_unknown_settings()
    {
        var received = await Raised<XSSettings>(h => Client.SettingsUpdated += h, () => Server.SendAsync(
            "UpdateSettings", """{"VersionNumber":725,"BrandNewSetting":true}"""));

        Assert.Equal(725, received.VersionNumber);
        Assert.True(received.Additional!["BrandNewSetting"].GetBoolean());
    }

    [Fact]
    public async Task Runtime_performance_update()
    {
        const string performance = """
            {"GPU":{"Type":1,"Manufacturer":0,"Name":"NVIDIA GeForce RTX 3080 Ti","Temperature":61,"Load":42.5,"MemLoad":30,"MemSize":12288},
             "CPU":{"Type":2,"Manufacturer":1,"Name":"AMD Ryzen 9","Temperature":null,"Load":8.01,"MemLoad":null,"MemSize":null},
             "Memory":{"Type":3,"Manufacturer":3,"Name":"Memory","Temperature":null,"Load":55,"MemLoad":null,"MemSize":65536,"UsesSharedMemory":true},
             "GpuFrametime":6.1,"CpuFrametime":3.2,"TotalFrametime":9.3,"Framerate":72,"MaxFrametime":13.9,"MaxFramerate":72}
            """;
        var received = await Raised<XSRuntimePerformance>(h => Client.RuntimePerformanceUpdated += h, () => Server.SendAsync("UpdateRuntimePerformance", performance));

        Assert.Equal(XSHardwareType.Gpu, received.Gpu.Type);
        Assert.Equal(XSHardwareManufacturer.Nvidia, received.Gpu.Manufacturer);
        Assert.Equal(42.5f, received.Gpu.Load);
        Assert.Equal(XSHardwareManufacturer.Amd, received.Cpu.Manufacturer);
        Assert.Null(received.Cpu.Temperature);
        Assert.True(received.Memory.UsesSharedMemory);
        Assert.Equal(72f, received.MaxFramerate);
    }

    [Fact]
    public async Task Steam_avatar_update_decodes_the_png()
    {
        byte[] png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        var received = await Raised<byte[]>(h => Client.SteamAvatarUpdated += h, () => Server.SendAsync("UpdateSteamAvatar", raw: Convert.ToBase64String(png)));

        Assert.Equal(png, received);
    }

    [Fact]
    public async Task Achievement_overlay_id_and_platform_updates()
    {
        var achievements = await Raised<IReadOnlyDictionary<string, bool>>(h => Client.AchievementsUpdated += h, () => Server.SendAsync(
            "UpdateAchievementStatus", """{"FIRST_START":true,"NOVR":false}"""));
        var overlays = await Raised<IReadOnlyDictionary<string, ulong>>(h => Client.OverlayIdsUpdated += h, () => Server.SendAsync(
            "UpdateOverlayIDs", """{"http://localhost:42071/apps/Example/index.html":18446744073709551615}"""));
        var platform = await Raised<XSPlatformInformation>(h => Client.PlatformInformationUpdated += h, () => Server.SendAsync(
            "UpdatePlatformInformation", """{"os":"windows","isSteamFrame":false}"""));

        Assert.True(achievements["FIRST_START"]);
        Assert.False(achievements["NOVR"]);
        Assert.Equal(ulong.MaxValue, overlays["http://localhost:42071/apps/Example/index.html"]);
        Assert.Equal("windows", platform.Os);
    }

    [Fact]
    public async Task Layout_info_update()
    {
        const string info = """
            {"current":"0","favorite":"2","layouts":[{"name":"Layout 1","version":3,"index":0,"windowCount":4},{"name":"Layout 2","version":0,"index":1,"windowCount":0}]}
            """;
        var received = await Raised<XSLayoutInfo>(h => Client.LayoutInfoUpdated += h, () => Server.SendAsync("UpdateLayoutInfo", info));

        Assert.Equal("0", received.Current);
        Assert.Equal("2", received.Favorite);
        Assert.Equal(2, received.Layouts.Length);
        Assert.Equal(4, received.Layouts[0].WindowCount);
    }

    [Fact]
    public async Task Notification_event_reads_XSOverlay_web_casing()
    {
        const string notification = """
            {"type":1,"messageType":0,"index":0,"volume":0.5,"audioPath":"default","timeout":5,"opacity":1,"width":400,"height":175,
             "title":"Battery low","content":"","icon":"iVBOR","useBase64Icon":false,"sourceApp":"XSO Battery Warning"}
            """;
        var received = await Raised<XSNotification>(h => Client.NotificationShown += h, () => Server.SendAsync("Notification", notification));

        Assert.Equal("Battery low", received.Title);
        Assert.Equal("XSO Battery Warning", received.SourceApp);
        Assert.Equal(5f, received.Timeout);
    }

    [Fact]
    public async Task Keyboard_updates_pass_through_unparsed()
    {
        var received = await Raised<JsonElement>(h => Client.KeyboardStateUpdated += h, () => Server.SendAsync(
            "UpdateKeyboardState", """{"shift":true}"""));

        Assert.True(received.GetProperty("shift").GetBoolean());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Dashboard_state_update(bool visible)
    {
        var payload = $$"""{"visible":{{(visible ? "true" : "false")}}}""";
        var received = await Raised<XSDashboardState>(h => Client.DashboardStateUpdated += h, () => Server.SendAsync(
            "UpdateDashboardState", payload));

        Assert.Equal(visible, received.Visible);
    }

    [Fact]
    public async Task Setup_state_update_reads_active_bindings_and_clauses()
    {
        const string setupState = """
            {
              "active": true,
              "blockingWrist": true,
              "returningUser": false,
              "setupCompleted": false,
              "step": 4,
              "watchLooked": true,
              "windowGrabbed": true,
              "windowMoved": false,
              "tutorialActive": true,
              "tutorialStage": 6,
              "settingOverrides": {
                "HideWristOverlay": false,
                "ResizeHandles": true
              },
              "windowToolbarVisible": true,
              "tutorialInputsDone": ["leftClick", "rightClick"],
              "inputMethod": 0,
              "automaticMouseControl": true,
              "controllerProfile": "index",
              "activeBindings": {
                "hasLiveBindings": true,
                "leftClick": "Trigger",
                "rightClick": "B Button",
                "middleClick": null,
                "scroll": "Thumbstick",
                "pushPull": "Thumbstick",
                "layoutMode": "A Button + Trigger",
                "clauses": {
                  "leftClick": [
                    {
                      "verb": "press",
                      "controls": [
                        {
                          "kind": "trigger",
                          "label": "Trigger",
                          "hand": "right",
                          "direction": null,
                          "dpadArms": null,
                          "padShape": null
                        }
                      ],
                      "withTrigger": null
                    }
                  ],
                  "rightClick": null,
                  "middleClick": null,
                  "scroll": [
                    {
                      "verb": "move",
                      "controls": [
                        {
                          "kind": "dpad",
                          "label": "D-Pad",
                          "hand": "both",
                          "direction": "vertical",
                          "dpadArms": ["up", "down"],
                          "padShape": "pill"
                        }
                      ],
                      "withTrigger": [
                        {
                          "kind": "trigger",
                          "label": "Trigger",
                          "hand": null,
                          "direction": null,
                          "dpadArms": null,
                          "padShape": null
                        }
                      ]
                    }
                  ],
                  "pushPull": null,
                  "layoutMode": null
                }
              }
            }
            """;

        var received = await Raised<XSSetupState>(h => Client.SetupStateUpdated += h, () => Server.SendAsync(
            "UpdateSetupState", setupState));

        Assert.True(received.Active);
        Assert.True(received.BlockingWrist);
        Assert.False(received.ReturningUser);
        Assert.False(received.SetupCompleted);
        Assert.Equal(4, received.Step);
        Assert.True(received.WatchLooked);
        Assert.True(received.WindowGrabbed);
        Assert.False(received.WindowMoved);
        Assert.True(received.TutorialActive);
        Assert.Equal(6, received.TutorialStage);
        Assert.Equal(2, received.SettingOverrides.Count);
        Assert.False(received.SettingOverrides[nameof(XSSettings.HideWristOverlay)].GetBoolean());
        Assert.True(received.SettingOverrides[nameof(XSSettings.ResizeHandles)].GetBoolean());
        Assert.True(received.WindowToolbarVisible);
        Assert.Equal(["leftClick", "rightClick"], received.TutorialInputsDone);
        Assert.Equal(0, received.InputMethod);
        Assert.True(received.AutomaticMouseControl);
        Assert.Equal("index", received.ControllerProfile);

        Assert.True(received.ActiveBindings.HasLiveBindings);
        Assert.Equal("Trigger", received.ActiveBindings.LeftClick);
        Assert.Equal("B Button", received.ActiveBindings.RightClick);
        Assert.Null(received.ActiveBindings.MiddleClick);
        Assert.Equal("Thumbstick", received.ActiveBindings.Scroll);
        Assert.Equal("Thumbstick", received.ActiveBindings.PushPull);
        Assert.Equal("A Button + Trigger", received.ActiveBindings.LayoutMode);

        var leftClickClause = Assert.Single(received.ActiveBindings.Clauses.LeftClick!);
        Assert.Equal("press", leftClickClause.Verb);
        Assert.Null(leftClickClause.WithTrigger);
        var triggerToken = Assert.Single(leftClickClause.Controls);
        Assert.Equal("trigger", triggerToken.Kind);
        Assert.Equal("Trigger", triggerToken.Label);
        Assert.Equal("right", triggerToken.Hand);
        Assert.Null(triggerToken.Direction);
        Assert.Null(triggerToken.DpadArms);
        Assert.Null(triggerToken.PadShape);

        Assert.Null(received.ActiveBindings.Clauses.RightClick);
        Assert.Null(received.ActiveBindings.Clauses.MiddleClick);
        Assert.Null(received.ActiveBindings.Clauses.PushPull);
        Assert.Null(received.ActiveBindings.Clauses.LayoutMode);

        var scrollClause = Assert.Single(received.ActiveBindings.Clauses.Scroll!);
        Assert.Equal("move", scrollClause.Verb);
        var dpadToken = Assert.Single(scrollClause.Controls);
        Assert.Equal("dpad", dpadToken.Kind);
        Assert.Equal("both", dpadToken.Hand);
        Assert.Equal("vertical", dpadToken.Direction);
        Assert.NotNull(dpadToken.DpadArms);
        Assert.Equal(["up", "down"], dpadToken.DpadArms);
        Assert.Equal("pill", dpadToken.PadShape);
        var withTriggerToken = Assert.Single(scrollClause.WithTrigger!);
        Assert.Equal("trigger", withTriggerToken.Kind);
        Assert.Null(withTriggerToken.Hand);
    }

    [Theory]
    [InlineData("""{"active":false,"settingOverrides":{}}""")]
    [InlineData("""{"active":false}""")]
    public async Task Setup_state_update_handles_empty_or_missing_setting_overrides(string payload)
    {
        var received = await Raised<XSSetupState>(h => Client.SetupStateUpdated += h, () => Server.SendAsync(
            "UpdateSetupState", payload));

        Assert.False(received.Active);
        Assert.NotNull(received.SettingOverrides);
        Assert.Empty(received.SettingOverrides);
    }

    [Fact]
    public async Task Every_message_reaches_MessageReceived_before_its_typed_event()
    {
        var order = new List<string>();
        Client.MessageReceived += m => order.Add("raw:" + m.Command);
        await Raised<bool>(h => Client.LayoutModeUpdated += v => { order.Add("typed"); h(v); }, () => Server.SendAsync("UpdateLayoutModeState", raw: "True"));

        Assert.Equal(["raw:UpdateLayoutModeState", "typed"], order);
    }

    [Fact]
    public async Task Unknown_commands_still_reach_MessageReceived()
    {
        var received = await Raised<XSMessage>(h => Client.MessageReceived += h, () => Server.SendAsync("SomethingNew", """{"a":1}""", "raw"));

        Assert.Equal("SomethingNew", received.Command);
        Assert.Equal("raw", received.RawData);
        Assert.Equal(1, received.Data<JsonElement>().GetProperty("a").GetInt32());
    }
}
