using System.IO;

namespace WinTranslate.Services;

/// <summary>
/// Best-effort file logger so hotkey/clipboard/translation issues can be diagnosed after
/// the fact. Never throws - logging must not be able to crash the app.
/// </summary>
public static class AppLog
{
    public static readonly string LogPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "WinTranslate", "wintranslate.log");

    private static readonly object Lock = new();

    public static void Write(string message)
    {
        try
        {
            lock (Lock)
            {
                var dir = Path.GetDirectoryName(LogPath);
                if (dir is not null)
                    Directory.CreateDirectory(dir);
                File.AppendAllText(LogPath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} {message}{Environment.NewLine}");
            }
        }
        catch
        {
        }
    }
}
