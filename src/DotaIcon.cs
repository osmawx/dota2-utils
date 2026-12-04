using System;
using System.Drawing;
using System.IO;
using System.Security;
using Microsoft.Win32;

internal static class DotaIcon
{
    private const string UninstallKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\Steam App 570";
    private const string ExecutablePath = @"game\bin\win64\dota2.exe";

    public static Icon Load()
    {
        return LoadFrom(RegistryView.Registry32, UninstallKey, "InstallLocation", ExecutablePath)
            ?? LoadFrom(RegistryView.Registry64, UninstallKey, "InstallLocation", ExecutablePath)
            ?? LoadFrom(RegistryView.Registry32, @"SOFTWARE\Valve\Steam", "InstallPath",
                   @"steamapps\common\dota 2 beta\" + ExecutablePath);
    }

    private static Icon LoadFrom(RegistryView view, string keyPath, string valueName, string relativePath)
    {
        try
        {
            using (var machine = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view))
            using (var key = machine.OpenSubKey(keyPath))
            {
                var directory = key == null ? null : key.GetValue(valueName) as string;
                if (string.IsNullOrWhiteSpace(directory))
                {
                    return null;
                }

                var executable = Path.Combine(directory, relativePath);
                return File.Exists(executable) ? Icon.ExtractAssociatedIcon(executable) : null;
            }
        }
        catch (SecurityException)
        {
            return null;
        }
        catch (UnauthorizedAccessException)
        {
            return null;
        }
        catch (IOException)
        {
            return null;
        }
        catch (ArgumentException)
        {
            return null;
        }
    }
}
