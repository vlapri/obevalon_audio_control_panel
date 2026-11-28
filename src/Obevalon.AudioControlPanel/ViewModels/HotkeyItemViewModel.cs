// SPDX-License-Identifier: GPL-3.0-or-later
using CommunityToolkit.Mvvm.ComponentModel;
using Obevalon.AudioControlPanel.Core.Hotkeys;

namespace Obevalon.AudioControlPanel.ViewModels;

/// <summary>One configurable hotkey in the settings window: enabled flag and gesture.</summary>
public sealed partial class HotkeyItemViewModel : ObservableObject
{
    private readonly Func<HotkeyItemViewModel, string?> _apply;
    private string _gesture = string.Empty;
    private bool _isEnabled;

    /// <param name="apply">Validates and stores the item; returns an error message or null.</param>
    internal HotkeyItemViewModel(HotkeyAction action, string labelKey, Func<HotkeyItemViewModel, string?> apply)
    {
        Action = action;
        Label = LocalizedOption<HotkeyAction>.Localized(action, labelKey);
        _apply = apply;
    }

    public HotkeyAction Action { get; }

    /// <summary>Localized label (follows language changes).</summary>
    public LocalizedOption<HotkeyAction> Label { get; }

    /// <summary>The hotkey is active.</summary>
    public bool IsEnabled
    {
        get => _isEnabled;
        set
        {
            if (value == _isEnabled)
            {
                return;
            }

            _isEnabled = value;
            OnPropertyChanged();
            Error = _apply(this);
        }
    }

    /// <summary>Text form of the hotkey, e.g. "Ctrl+Alt+O"; empty = none.</summary>
    public string Gesture
    {
        get => _gesture;
        set
        {
            value ??= string.Empty;
            if (value == _gesture)
            {
                return;
            }

            _gesture = value;
            OnPropertyChanged();
            Error = _apply(this);
        }
    }

    [ObservableProperty]
    private string? _error;

    /// <summary>Shows stored values without saving them again.</summary>
    internal void Load(string gesture, bool enabled, string? error)
    {
        _gesture = gesture;
        _isEnabled = enabled;
        OnPropertyChanged(nameof(Gesture));
        OnPropertyChanged(nameof(IsEnabled));
        Error = error;
    }
}
