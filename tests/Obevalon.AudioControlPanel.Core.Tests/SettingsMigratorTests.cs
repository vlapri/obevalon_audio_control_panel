// SPDX-License-Identifier: GPL-3.0-or-later
using Obevalon.AudioControlPanel.Core.Hotkeys;
using Obevalon.AudioControlPanel.Core.Settings;

namespace Obevalon.AudioControlPanel.Core.Tests;

public class SettingsMigratorTests
{
    [Fact]
    public void FileWithoutVersion_IsVersion1()
    {
        Assert.Equal(1, SettingsMigrator.GetVersion(IniDocument.Parse("[General]\nLanguage=cs")));
    }

    [Fact]
    public void Migrate_SetsCurrentVersion()
    {
        var document = IniDocument.Parse("[General]\nLanguage=cs");

        SettingsMigrator.Migrate(document);

        Assert.Equal(AppSettings.CurrentSettingsVersion, SettingsMigrator.GetVersion(document));
        Assert.Equal("cs", document.GetValue("General", "Language"));
    }

    [Fact]
    public void Version1Hotkeys_AssignedStayActive_UnassignedGetDisabledDefaults()
    {
        var settings = SettingsSerializer.Read(IniDocument.Parse("[General]\nSettingsVersion=1\n[Hotkeys]\nNextOutput=Ctrl+Alt+A\nToggleMicMute=\n"));

        Assert.Equal("Ctrl+Alt+A", settings.Hotkeys[HotkeyAction.NextOutput].Gesture);
        Assert.True(settings.Hotkeys[HotkeyAction.NextOutput].Enabled);
        Assert.Equal("Ctrl+Alt+M", settings.Hotkeys[HotkeyAction.ToggleMicMute].Gesture);
        Assert.False(settings.Hotkeys[HotkeyAction.ToggleMicMute].Enabled);
        Assert.Equal("Ctrl+Alt+P", settings.Hotkeys[HotkeyAction.ShowWindow].Gesture);
        Assert.False(settings.Hotkeys[HotkeyAction.ShowWindow].Enabled);
    }

    [Fact]
    public void Version2EmptyGesture_StaysEmpty()
    {
        var settings = SettingsSerializer.Read(IniDocument.Parse("[General]\nSettingsVersion=2\n[Hotkeys]\nNextOutput=\nNextOutputEnabled=true\n"));

        Assert.Null(settings.Hotkeys[HotkeyAction.NextOutput].Gesture);
        Assert.True(settings.Hotkeys[HotkeyAction.NextOutput].Enabled);
    }

    [Fact]
    public void ResetToDefaults_RestoresGesturesAndDisables()
    {
        var hotkeys = new HotkeySettings();
        hotkeys[HotkeyAction.NextOutput].Gesture = "Win+F1";
        hotkeys[HotkeyAction.NextOutput].Enabled = true;

        hotkeys.ResetToDefaults();

        Assert.Equal("Ctrl+Alt+O", hotkeys[HotkeyAction.NextOutput].Gesture);
        Assert.False(hotkeys[HotkeyAction.NextOutput].Enabled);
        Assert.All(HotkeySettings.Defaults.Values, d => Assert.NotNull(HotkeyGesture.Parse(d)));
    }

    [Fact]
    public void NewerFile_IsReadAsWellAsPossible()
    {
        var settings = SettingsSerializer.Read(IniDocument.Parse("[General]\nSettingsVersion=99\nLanguage=en\nFutureKey=1"));

        Assert.Equal("en", settings.Language);
    }
}
