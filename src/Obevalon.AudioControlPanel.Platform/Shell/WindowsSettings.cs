// SPDX-License-Identifier: GPL-3.0-or-later
using System.ComponentModel;
using System.Diagnostics;

namespace Obevalon.AudioControlPanel.Platform.Shell;

/// <summary>Opens pages of the Windows Settings app.</summary>
public static class WindowsSettings
{
    /// <summary>Settings → System → Sound.</summary>
    public static bool OpenSoundSettings() => Open("ms-settings:sound");

    /// <summary>Settings → System → Sound → Volume mixer (Windows 10: App volume and device preferences).</summary>
    public static bool OpenVolumeMixer() => Open("ms-settings:apps-volume");

    private static bool Open(string uri)
    {
        try
        {
            using var process = Process.Start(new ProcessStartInfo(uri) { UseShellExecute = true });
            return true;
        }
        catch (Win32Exception)
        {
            return false;
        }
    }
}
