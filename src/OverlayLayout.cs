using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Security;
using Microsoft.Win32;

internal sealed class OverlayLayout
{
    public const int MinScale = 60;
    public const int MaxScale = 160;
    private const string SettingsKey = @"HKEY_CURRENT_USER\Software\Dota2Utils";
    private int scale = 100;

    public int Scale
    {
        get { return scale; }
        set { scale = Math.Max(MinScale, Math.Min(MaxScale, value)); }
    }

    public Point Offset { get; set; }

    public Size PanelSize { get { return new Size(Pixels(350), Pixels(177)); } }

    public int Pixels(int value)
    {
        return (int)Math.Round(value * Scale / 100.0);
    }

    public static Point GetAnchor(Rectangle game, Size panel)
    {
        // The scoreboard and clock take up roughly the first 4% of the game height.
        return new Point(game.Left + (game.Width - panel.Width) / 2,
            game.Top + (int)Math.Round(game.Height * 0.045, MidpointRounding.AwayFromZero));
    }

    public Point GetLocation(Rectangle game, Size panel)
    {
        Point anchor = GetAnchor(game, panel);
        return new Point(
            Clamp((long)anchor.X + Offset.X, game.Left, game.Right - panel.Width),
            Clamp((long)anchor.Y + Offset.Y, game.Top, game.Bottom - panel.Height));
    }

    private static int Clamp(long position, int min, int max)
    {
        return (int)Math.Max(min, Math.Min(max, position));
    }

    public void Load()
    {
        try
        {
            var values = Registry.GetValue(SettingsKey, "OverlayLayout", null) as string[];
            int x, y, percent;
            if (values != null && values.Length == 3 && Parse(values[0], out x)
                && Parse(values[1], out y) && Parse(values[2], out percent))
            {
                Offset = new Point(x, y);
                Scale = percent;
            }
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        catch (SecurityException) { }
    }

    public void Save()
    {
        try
        {
            Registry.SetValue(SettingsKey, "OverlayLayout", new[]
            {
                Offset.X.ToString(CultureInfo.InvariantCulture),
                Offset.Y.ToString(CultureInfo.InvariantCulture),
                Scale.ToString(CultureInfo.InvariantCulture)
            }, RegistryValueKind.MultiString);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        catch (SecurityException) { }
    }

    private static bool Parse(string value, out int number)
    {
        return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out number);
    }
}
