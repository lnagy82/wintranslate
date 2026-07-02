namespace WinTranslate.Localization;

public static class Strings
{
    public static string CurrentLanguage { get; set; } = "hu";

    private static readonly Dictionary<string, (string Hu, string En)> Map = new()
    {
        ["Settings.Title"] = ("WinTranslate - Beallitasok", "WinTranslate - Settings"),
        ["Settings.Backend"] = ("Forditomotor", "Translation backend"),
        ["Settings.DeepLKey"] = ("DeepL API kulcs", "DeepL API key"),
        ["Settings.UiLanguage"] = ("Felulet nyelve", "UI language"),
        ["Settings.PasteOnEnter"] = ("Enter beilleszti a forditast a fokuszalt programba", "Enter pastes the translation into the focused app"),
        ["Settings.Save"] = ("Mentes", "Save"),
        ["Settings.Cancel"] = ("Megse", "Cancel"),
        ["Settings.Hotkey"] = ("Gyorsbillentyu: Ctrl+Shift+T", "Hotkey: Ctrl+Shift+T"),
        ["Settings.Test"] = ("Teszt forditas", "Test translation"),
        ["Settings.TestRunning"] = ("Tesztelas...", "Testing..."),
        ["Settings.TestOk"] = ("Sikeres", "Success"),
        ["Settings.TestFailed"] = ("Sikertelen", "Failed"),
        ["Tray.Settings"] = ("Beallitasok", "Settings"),
        ["Tray.Exit"] = ("Kilepes", "Exit"),
        ["Tray.Tooltip"] = ("WinTranslate – Ctrl+Shift+T a forditashoz", "WinTranslate – Ctrl+Shift+T to translate"),
        ["Popup.Translating"] = ("Forditas...", "Translating..."),
        ["Popup.Error"] = ("Hiba tortent a forditas soran", "Translation failed"),
        ["Popup.NoSelection"] = ("Nincs kijelolt szoveg", "No text selected"),
        ["Popup.Hint"] = ("Esc: bezar   Ctrl+C: masol   Enter: beilleszt", "Esc: close   Ctrl+C: copy   Enter: paste"),
    };

    public static string Get(string key) => Map.TryGetValue(key, out var value)
        ? (CurrentLanguage == "en" ? value.En : value.Hu)
        : key;
}
