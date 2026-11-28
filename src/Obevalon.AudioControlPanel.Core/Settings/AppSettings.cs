// SPDX-License-Identifier: GPL-3.0-or-later
using Obevalon.AudioControlPanel.Core.Hotkeys;
using Obevalon.AudioControlPanel.Core.Localization;

namespace Obevalon.AudioControlPanel.Core.Settings;

/// <summary>Color theme of the UI.</summary>
public enum ThemeMode
{
    /// <summary>Follow the Windows app theme.</summary>
    Auto,
    Light,
    Dark,
}

/// <summary>All persisted settings (see SPEC §3.8). Defaults are the values of a fresh installation.</summary>
public sealed class AppSettings
{
    /// <summary>Version of the settings format written by this build.</summary>
    /// <remarks>2: hotkeys have default gestures and separate *Enabled flags.</remarks>
    public const int CurrentSettingsVersion = 2;

    public int SettingsVersion { get; set; } = CurrentSettingsVersion;

    /// <summary>"auto", "cs" or "en".</summary>
    public string Language { get; set; } = LanguageResolver.Auto;

    public ThemeMode Theme { get; set; } = ThemeMode.Auto;

    /// <summary>Closing the window hides it to the tray instead of exiting.</summary>
    public bool CloseToTray { get; set; } = true;

    /// <summary>Switching the output also changes the default communications device (SPEC D7).</summary>
    public bool SwitchCommunicationsDevice { get; set; } = true;

    public bool ShowSwitchOsd { get; set; } = true;

    public bool ShowHiddenDevices { get; set; }

    /// <summary>Write a diagnostic log (logs\ next to the settings file).</summary>
    public bool Logging { get; set; }

    /// <summary>Controlled microphone, or null for the system default one.</summary>
    public string? MicrophoneDeviceId { get; set; }

    public HotkeySettings Hotkeys { get; } = new();

    public double? WindowLeft { get; set; }

    public double? WindowTop { get; set; }

    public UpdateSettings Updates { get; } = new();

    /// <summary>Known audio outputs in the user's order (index 0 = first).</summary>
    public List<OutputDeviceSettings> Outputs { get; } = [];

    public OutputDeviceSettings? FindOutput(string deviceId) =>
        Outputs.Find(o => string.Equals(o.Id, deviceId, StringComparison.OrdinalIgnoreCase));
}

/// <summary>
/// Global hotkeys (SPEC §3.5): every action has a gesture (pre-filled with a default) and an
/// "enabled" flag. All hotkeys are disabled by default.
/// </summary>
public sealed class HotkeySettings
{
    private readonly Dictionary<HotkeyAction, HotkeyBinding> _bindings = [];

    public HotkeySettings() => ResetToDefaults();

    /// <summary>Default gestures, shown pre-filled but disabled.</summary>
    public static IReadOnlyDictionary<HotkeyAction, string> Defaults { get; } = new Dictionary<HotkeyAction, string>
    {
        [HotkeyAction.NextOutput] = "Ctrl+Alt+O",
        [HotkeyAction.ToggleMicMute] = "Ctrl+Alt+M",
        [HotkeyAction.ShowWindow] = "Ctrl+Alt+P",
    };

    public static IReadOnlyList<HotkeyAction> Actions { get; } = Enum.GetValues<HotkeyAction>();

    public HotkeyBinding this[HotkeyAction action] => _bindings[action];

    /// <summary>Restores the default gestures and disables all hotkeys.</summary>
    public void ResetToDefaults()
    {
        foreach (var action in Actions)
        {
            _bindings[action] = new HotkeyBinding { Gesture = Defaults[action], Enabled = false };
        }
    }
}

/// <summary>Gesture text such as "Ctrl+Alt+O" (null = none) and whether the hotkey is active.</summary>
public sealed class HotkeyBinding
{
    public string? Gesture { get; set; }

    public bool Enabled { get; set; }
}

public sealed class UpdateSettings
{
    public bool AutoCheck { get; set; } = true;

    public DateTimeOffset? LastCheckUtc { get; set; }

    /// <summary>Version the user chose to skip.</summary>
    public string? SkippedVersion { get; set; }

    /// <summary>Override of the update manifest URL for testing (not shown in the UI).</summary>
    public string? ManifestUrl { get; set; }
}

/// <summary>User settings of one audio output.</summary>
public sealed class OutputDeviceSettings(string id)
{
    public string Id { get; } = id;

    /// <summary>Last known system name (shown when the device is missing).</summary>
    public string? SystemName { get; set; }

    /// <summary>Custom name shown instead of the system name.</summary>
    public string? Name { get; set; }

    public string? Note { get; set; }

    /// <summary>The device takes part in "next output" cycling.</summary>
    public bool InCycle { get; set; }

    public bool Hidden { get; set; }
}
