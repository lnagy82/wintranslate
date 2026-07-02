# WinTranslate

A Windows tray-icon app that translates whatever text is currently selected in any
application via a global hotkey, showing the translation in a popup near the cursor and
copying it to the clipboard automatically.

## Usage

1. Select text in any application.
2. Press **Ctrl+Shift+T**.
3. The selected text is translated and shown in a small popup near the cursor, and the
   translation is immediately copied to the clipboard.
4. In the popup:
   - **Enter**: pastes the translation into the previously focused window (if the
     "Enter pastes the translation into the focused app" setting is enabled).
   - **Ctrl+C**: copies the translation to the clipboard again.
   - **Esc** or losing focus: closes the popup.

Translation direction is automatic: the app always translates towards English, and if
the detected source language turns out to already be English, it re-translates towards
Hungarian instead.

## Settings

Available from the tray icon's Settings window:

- **Translation backend**: Google (free, unofficial endpoint) or DeepL (requires an API
  key).
- **DeepL API key**.
- **UI language**: Hungarian / English.
- **Enter pastes the translation into the focused app**.
- **Test translation** button: immediately tries the currently configured (unsaved)
  backend/key to confirm it's reachable.

Settings are stored at `%APPDATA%\WinTranslate\settings.json`.

## Logging

For diagnostics, the app logs hotkey presses, clipboard capture attempts, and
translation calls to:

`%LOCALAPPDATA%\WinTranslate\wintranslate.log`

## Build

```
dotnet build src/WinTranslate/WinTranslate.csproj
```

## Release packaging

Produces a self-contained, single-file executable (no .NET installation required on the
target machine):

```
dotnet publish src/WinTranslate/WinTranslate.csproj -c Release
```

Output: `src/WinTranslate/bin/Release/net8.0-windows/win-x64/publish/WinTranslate.exe`

## Requirements

- Windows 10/11 (win-x64)
- .NET 8 SDK to build from source
