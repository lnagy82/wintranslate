# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

WinTranslate is a Windows tray-icon WPF app (.NET 8, `net8.0-windows`, win-x64 only). A
global hotkey (Ctrl+Shift+T) grabs the currently selected text in *any* foreground
application, translates it, shows the result in a popup near the cursor, and copies the
translation to the clipboard automatically. See `README.md` for user-facing behavior and
settings.

## Commands

Build:
```
dotnet build src/WinTranslate/WinTranslate.csproj
```

Release publish (self-contained, single-file `.exe`, no .NET runtime required on target
machine):
```
dotnet publish src/WinTranslate/WinTranslate.csproj -c Release
```
Output: `src/WinTranslate/bin/Release/net8.0-windows/win-x64/publish/WinTranslate.exe`

There are no automated tests in this repo.

**Before rebuilding**, the app must not be running — `dotnet build`/`publish` fails with a
file-lock error (`WinTranslate.exe` in use) if a previous instance is still open. Exit it
from the tray icon first.

## Architecture

Entry point is `App.xaml.cs` (`OnStartup`/`OnHotkeyPressed`), which wires together the
independent services in `Services/`:

- **`HotkeyManager`** — registers Ctrl+Shift+T via `RegisterHotKey` on a hidden
  `HwndSource`, raises `HotkeyPressed`.
- **`ClipboardCapture.CaptureSelectionAsync`** — the core selection-grab mechanism.
  Backs up the current clipboard, sends a synthetic Ctrl+C via `NativeMethods.SendCtrlC`,
  polls the clipboard sequence number (`GetClipboardSequenceNumber`) for up to ~750ms to
  detect a genuine change (not just `ContainsText()`, to avoid picking up stale/leftover
  clipboard content), then restores the original clipboard contents. Returns `null` if
  nothing changed (real "no selection", or the target app didn't receive the keystroke).
- **`NativeMethods`** — all P/Invoke. `SendInput`'s native `INPUT` struct has a
  union (`InputUnion`) that **must be explicitly sized to 32 bytes** on x64
  (`[StructLayout(LayoutKind.Explicit, Size = 32)]`) even though only the keyboard variant
  is used in code — otherwise `Marshal.SizeOf<Input>()` undercounts, `SendInput` rejects
  the call outright with `ERROR_INVALID_PARAMETER`, and no keystroke is ever delivered.
  `SendCtrlKey` also force-releases Shift/Alt before sending Ctrl+C/V, since the hotkey
  itself is Ctrl+**Shift**+T and physical Shift is often still held when the synthetic
  input fires (would otherwise land as Ctrl+Shift+C, which most apps ignore).
- **`TranslatorFactory.Create(AppSettings)`** — picks `GoogleTranslateClient` (free,
  unofficial `translate.googleapis.com` endpoint, no key) or `DeepLTranslateClient`
  (official API, needs a key; free-tier keys end in `:fx` and use a different base URL)
  based on `AppSettings.Backend`.
- **`TranslationService.TranslateAsync`** — the hu↔en auto-toggle: always translates
  toward English first; if the detected source language was already English, re-translates
  toward Hungarian instead. This is hardcoded, not user-configurable.
- **`AppLog.Write`** — best-effort file logger (`%LOCALAPPDATA%\WinTranslate\wintranslate.log`),
  never throws. Used throughout the hotkey/capture/translate/SendInput path for field
  diagnostics — check this log first when debugging "nothing happens" reports.
- **`SettingsStore`** — JSON persistence at `%APPDATA%\WinTranslate\settings.json`.
- **`TrayIconManager`** — WinForms `NotifyIcon` (the project references both WPF and
  WinForms: `UseWPF` + `UseWindowsForms` in the csproj).

`Views/PopupWindow` positions itself near the OS cursor using
`NativeMethods.GetDpiScaleForPoint` to convert physical-pixel cursor/monitor coordinates
(from `GetCursorPos`/`Screen.WorkingArea`) into WPF's device-independent units before
setting `Left`/`Top` — without this conversion the popup drifts off-screen on any
display scaled above 100%. `Views/SettingsWindow` has a "test translation" button that
runs `TranslatorFactory`/`TranslationService` directly against the in-progress (unsaved)
settings, bypassing clipboard capture entirely — useful for isolating "is the API
reachable" from "is selection capture working".

`Localization/Strings.cs` is a hand-rolled hu/en string table (no `.resx`), keyed by
`"Area.Key"` strings, switched by `Strings.CurrentLanguage`. Deliberately ASCII-only
(no accented characters) in the Hungarian strings — follow that convention when adding
new entries.

### Known constraints

- `InvariantGlobalization` must **not** be enabled in the csproj — WPF binding/validation
  internals (e.g. toggling a `CheckBox`) throw
  `System.InvalidOperationException: Cannot find non-neutral culture related to '...'`
  under invariant globalization mode. This was removed once already; don't re-add it even
  if copying settings from another self-contained/single-file publish template.
- The project targets `win-x64` only (`RuntimeIdentifier` is fixed in the csproj), which
  is why `NativeMethods` hardcodes x64 struct sizes/alignment instead of handling both
  architectures.
