Flaggy Bird Game (kurze Anleitung)

Kurz
- Ein kleines Flappy‑Bird‑Klone (WinForms, .NET Framework 4.8).

Voraussetzungen
- Visual Studio (z. B. Community 2022/2026)
- .NET Framework 4.8

Build & Start
1. Projekt in Visual Studio öffnen (Flaggy_Bird_Game.csproj).
2. Build -> Rebuild Solution.
3. Start (F5) oder exe aus bin\Debug\ starten.

Sounds (flap/point/gameover)
- Lege die WAV‑Dateien mit genau diesen Namen in einen Resources‑Ordner im Ausgabeordner:
  - bin\Debug\Resources\flap.wav
  - bin\Debug\Resources\point.wav
  - bin\Debug\Resources\gameover.wav

- Empfehlung: WAV PCM 16‑bit, 44100 Hz, Mono (am zuverlässigsten für System.Media.SoundPlayer).
- Alternative: Füge die WAVs dem Projekt hinzu und setze für jede Datei Properties -> Copy to Output Directory = "Copy if newer".
- Das HUD (Score‑Label) zeigt beim Start "Sounds:X/3" an (X = geladene Sounds).

Wenn du die Dateien lokal testen willst (PowerShell):
- (New-Object System.Media.SoundPlayer "<Pfad>\flap.wav").PlaySync()

Highscore
- Highscore wird per Properties.Settings (User‑Scope) gespeichert.
- Zum Zurücksetzen: Einstellungen löschen oder im Code Properties.Settings.Default.Highscore = 0; Properties.Settings.Default.Save(); ausführen.

Fehlerbehebung
- HUD zeigt 0/3: WAVs nicht im Ausgabepfad oder falscher Name.
- HUD zeigt 3/3, aber kein Ton: Windows‑Lautstärke oder WAV‑Encoding prüfen.
- Bei ResX‑Fehlern: ResX nicht manuell editieren; Dateien im Projekt/resources verwalten.

Weiteres
- Wenn du willst, kann ich ein kleines Build‑Target hinzufügen, das WAVs automatisch in den Output kopiert, oder die App so ändern, dass sie WAVs direkt aus dem Projektordner lädt.
