# WinTranslate

Windows-os tálcaikon-alkalmazás, ami egy globális gyorsbillentyűvel lefordítja a bármelyik
programban éppen kijelölt szöveget, és a fordítást a kurzor mellett megjeleníti, illetve
automatikusan a vágólapra teszi.

## Használat

1. Jelölj ki szöveget bármelyik alkalmazásban.
2. Nyomd meg a **Ctrl+Shift+T** gyorsbillentyűt.
3. A kijelölt szöveg automatikusan lefordítva megjelenik egy kis felugró ablakban a kurzor
   mellett, és a fordítás egyből a vágólapra kerül.
4. A felugró ablakban:
   - **Enter**: beilleszti a fordítást a korábban fókuszban lévő ablakba (ha a "Enter
     beilleszti a fordítást" beállítás be van kapcsolva).
   - **Ctrl+C**: újra a vágólapra másolja a fordítást.
   - **Esc** vagy fókuszvesztés: bezárja az ablakot.

A fordítás iránya automatikus: az alkalmazás mindig angolra fordít, és ha a felismert
forrásnyelv már angol volt, akkor újrafordítja magyarra.

## Beállítások

A tálcaikonra kattintva elérhető Beállítások ablakban állítható:

- **Fordítómotor**: Google (ingyenes, nem hivatalos végpont) vagy DeepL (API kulcs
  szükséges hozzá).
- **DeepL API kulcs**.
- **Felület nyelve**: magyar / angol.
- **Enter beilleszti a fordítást a fókuszált programba**.
- **Teszt fordítás** gomb: a mentés nélkül, az aktuális beállításokkal azonnal
  kipróbálja, hogy a fordító backend elérhető-e.

A beállítások itt tárolódnak: `%APPDATA%\WinTranslate\settings.json`.

## Naplózás

Diagnosztikai célból az alkalmazás fájlba naplózza a gyorsbillentyű-lenyomásokat, a
vágólap-elkapási kísérleteket és a fordítási hívásokat:

`%LOCALAPPDATA%\WinTranslate\wintranslate.log`

## Build

```
dotnet build src/WinTranslate/WinTranslate.csproj
```

## Release csomagolás

Self-contained, egyfájlos, futtatható .exe előállítása (nem igényel telepített .NET-et):

```
dotnet publish src/WinTranslate/WinTranslate.csproj -c Release
```

Az eredmény: `src/WinTranslate/bin/Release/net8.0-windows/win-x64/publish/WinTranslate.exe`

## Követelmények

- Windows 10/11 (win-x64)
- .NET 8 SDK a forrásból történő buildeléshez
