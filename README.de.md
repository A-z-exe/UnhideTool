<p align="center">
  <img src="assets/banner.png" alt="Unhide Tool" width="100%">
</p>

<h3 align="center">Unhide Tool</h3>

<p align="center">
  <b>Versteckte Dateien und Ordner unter Windows sichtbar machen — ohne etwas zu löschen, zu verschieben oder zu überschreiben.</b><br>
  فارسی · English · Deutsch &nbsp;|&nbsp; helles &amp; dunkles Design &nbsp;|&nbsp; eine portable <code>.exe</code>
</p>

<p align="center">
  <a href="README.md">English</a> · <a href="README.fa.md">فارسی</a> · <b>Deutsch</b>
</p>

---

## Wofür ist dieses Tool?

Wird ein USB-Stick an einem infizierten Windows-Rechner benutzt, sind die Dateien danach meist nicht weg — nur die Attribute **Hidden** und **System** wurden gesetzt, und der Explorer zeigt fast nichts mehr an.

Viele „Unhide“-Skripte aus dem Netz löschen `desktop.ini` oder `System Volume Information` oder formatieren das Laufwerk sogar. Dieses Tool macht das Gegenteil: Es **entfernt ausschließlich die Attribute Hidden und System** und schreibt vorher eine Sicherung des alten Zustands.

> Getestet mit einem echten 1,8-TB-exFAT-USB-Laufwerk, bei dem 8 Top-Level-Ordner verschwunden waren. Alle 8 waren wieder sichtbar; nichts wurde gelöscht oder verschoben.

## Screenshots

| Persische Oberfläche — hell | Englische Oberfläche — dunkel |
|:---:|:---:|
| <img src="assets/screenshot-fa-light.png" width="470" alt="Persisch, helles Design"> | <img src="assets/screenshot-en-dark.png" width="470" alt="Englisch, dunkles Design"> |

<details>
<summary>Dialog „Über“ (Persisch/hell und Englisch/dunkel)</summary>
<br>
<p align="center">
  <img src="assets/about-fa-light.png" width="360" alt="Über-Dialog, Persisch">
  &nbsp;&nbsp;
  <img src="assets/about-en-dark.png" width="360" alt="Über-Dialog, Englisch">
</p>
</details>

## Funktionen

- **Sicher by Design** — nur `Hidden` und `System` werden entfernt. Kein Löschen, Verschieben, Überschreiben oder Formatieren.
- **Attribut-Sicherung** — vor jeder Änderung werden die alten Attribute in `%TEMP%\UnhideTool\backup-YYYYMMDD-HHMMSS.txt` gespeichert.
- **Fester Drei-Schritte-Ablauf** — *Laufwerk wählen → Suchen → Einblenden*. Die nächste Schaltfläche bleibt gesperrt, bis der vorherige Schritt abgeschlossen ist.
- **Vorschaumodus** — alles scannen und prüfen, ohne ein einziges Attribut zu ändern.
- **Drei Sprachen** — فارسی (vollständiges RTL-Layout), English und Deutsch, jederzeit umschaltbar.
- **Helles & dunkles Design** — folgt beim ersten Start dem Windows-Design, jederzeit umschaltbar.
- **Laufwerksweiter Scan mit Abbruch** — rekursiv, schnell, abbrechbar; Junctions und Symlinks werden nicht verfolgt.
- **Sinnvolle Skip-Liste** — `System Volume Information`, `$RECYCLE.BIN`, `.Trashes`, `desktop.ini` und `.temp-*` bleiben standardmäßig unberührt.
- **Long-Path-Unterstützung** — Pfade über 240 Zeichen werden über das `\\?\`-Präfix angesprochen.
- **Lesbare Ergebnisse** — jeder Treffer mit Attributkürzel (`H`, `S`, `D`, `A`); das Protokoll nennt den Sicherungspfad und Fehler pro Element.
- **Keine Abhängigkeiten** — eine einzelne WinForms-EXE, kein Installer, keine Admin-Rechte, keine Netzwerkverbindung.

## Download

Die neueste `UnhideTool.exe` gibt es auf der [**Releases**](https://github.com/A-z-exe/UnhideTool/releases/latest)-Seite — eine einzelne portable Datei.

Projektseite: [**a-z-exe.github.io/UnhideTool**](https://a-z-exe.github.io/UnhideTool/) — Screenshots, Sicherheitshinweise und Downloads im Browser.

> **SmartScreen:** Die EXE ist nicht signiert, daher kann Windows *„Windows hat den Start dieser App verhindert“* anzeigen. Auf **Weitere Informationen → Trotzdem ausführen** klicken. Das Programm baut keine Netzwerkverbindungen auf.

## Verwendung

1. **Laufwerk wählen** — Programm starten und das Laufwerk aus der Liste wählen (USB, externe und interne Laufwerke mit Label, Dateisystem und Größe).
2. **Suchen** — auf **Suchen** drücken. Versteckte und System-Einträge werden gezählt und aufgelistet. **Abbrechen** stoppt einen langen Scan; **Nur Vorschau** garantiert, dass nichts geändert wird.
3. **Einblenden** — auf **Einblenden** drücken und bestätigen. Die Statusleiste meldet `erfolgreich / fehlgeschlagen`, der Sicherungspfad steht im Protokoll.

Werden die Ordner in einem bereits geöffneten Explorer-Fenster nicht sichtbar, **F5** drücken (oder *Ansicht → Anzeigen → Ausgeblendete Elemente* prüfen — die Explorer-Einstellung gilt weiterhin).

### Optionen

| Option | Standard | Bedeutung |
|---|:---:|---|
| Systemordner einbeziehen | aus | Auch `System Volume Information`, `$RECYCLE.BIN` und `.Trashes` scannen (nicht empfohlen). |
| Nur Vorschau (keine Änderungen) | aus | Nur scannen und anzeigen, keine Attribute schreiben. |
| Abbrechen | — | Bricht einen laufenden Scan sofort ab. |

### Tastenkürzel

| Tasten | Aktion |
|---|---|
| `Ctrl+1` / `Ctrl+2` / `Ctrl+3` | فارسی / English / Deutsch |
| `Ctrl+L` / `Ctrl+D` | helles / dunkles Design |
| `Ctrl+R` | Bereich Wiederherstellung öffnen |
| `F5` | Laufwerksliste aktualisieren |
| `F1` | Über-Dialog |
| `Ctrl+Q` | Beenden |

### Kommandozeile (optional)

```text
UnhideTool.exe [drive] [--lang=fa|en|de] [--theme=light|dark] [--about]
```

```bat
UnhideTool.exe J: --lang=de --theme=dark
```

## Wiederherstellung

Der Bereich **Wiederherstellung** (Menü **Wiederherstellung**, Schaltfläche in der Aktionsleiste oder `Ctrl+R`) rettet gelöschte oder verlorene Fotos und Videos von einer Speicherkarte oder aus einer Image-Datei — **schreibgeschützt**: Auf die Quelle wird nie geschrieben.

- **Zwei Quellen** — ein Laufwerk direkt lesen (`\\.\X:`, erfordert *Als Administrator ausführen*) oder eine Image-Datei wie `card.img` (ohne Adminrechte).
- **Kein Dateisystem nötig** — die Rohbytes werden nach Dateisignaturen durchsucht; funktioniert auch bei formatierten, beschädigten oder RAW-Karten.
- **Fotos** — JPEG, PNG, GIF, BMP, WebP, HEIC. Jedes Bild wird vor dem Speichern dekodiert und geprüft; verschachtelte EXIF-Vorschaubilder in größeren Dateien werden nicht als eigene Dateien extrahiert.
- **Videos** — MP4, MOV, 3GP, AVI (container-basiert, daher wird das echte Dateiende gefunden).
- **Paralleler Scan** — die Quelle wird in Blöcke geteilt, die mehrere Threads schreibgeschützt scannen; jederzeit abbrechbar.
- **Duplikate & Datum** — identische Dateien werden per SHA-256 erkannt und übersprungen; EXIF- bzw. MP4-Daten werden gelesen und die Dateien in `YYYY-MM-DD`-Ordner sortiert (`_no_date`, wenn kein Datum vorhanden ist).
- **Bericht** — `recovery-report.txt` (Zusammenfassung) und `recovery-files.csv` (Offset, Größe, Datum, SHA-256, Status jedes Kandidaten) werden neben die wiederhergestellten Dateien geschrieben.
- **Sichere Ausgabe** — der Ausgabeordner darf nicht auf demselben Laufwerk liegen wie eine roh gelesene Quelle.

> Das rohe Lesen eines Laufwerks erfordert Administratorrechte. Bei verweigertem Zugriff die App als Administrator starten oder eine Image-Datei verwenden.

## Was geändert wird — und was nicht

**Geändert werden:** ausschließlich die Bits `Hidden` und `System` der bestätigten Einträge, über `File.SetAttributes`.

**Nie:**

- Dateien oder Ordner löschen, verschieben oder umbenennen;
- Dateiinhalte öffnen, überschreiben oder kürzen;
- `desktop.ini`, `.temp-*`, `System Volume Information`, `$RECYCLE.BIN` oder `.Trashes` anfassen (außer mit *Systemordner einbeziehen*);
- Junctions, symbolische Links oder andere Reparse-Points verfolgen;
- Daten irgendwohin senden.

**Format der Sicherung** (`Attribute<TAB>Pfad`):

```text
# Unhide Tool backup
# drive: J:\
# date : 2026-12-07 10:02:51
# format: attributes<TAB>path
Hidden, System, Directory	J:\Kanevade
Hidden, System, Directory	J:\1404.1403
```

## Voraussetzungen

- Windows 7 / 8 / 8.1 / 10 / 11 (x86 oder x64). Getestet auf Windows 10 22H2 x64 sowie exFAT/NTFS.
- .NET Framework 4.0 oder neuer — unter Windows 10 und 11 bereits vorhanden.
- Keine Administratorrechte für Dateien nötig, die du normal lesen kannst. Bei fremden Besitzverhältnissen: als Administrator ausführen.

## Selbst bauen

Kein SDK, kein NuGet, kein Internet: Es genügt der C#-Compiler, der mit dem .NET Framework ausgeliefert wird.

```powershell
git clone https://github.com/A-z-exe/UnhideTool.git
cd UnhideTool
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

Ergebnis: `dist\UnhideTool.exe` (das Skript gibt zusätzlich Größe und SHA-256 aus).

<details>
<summary><b>Repository-Struktur</b></summary>

```text
UnhideTool/
├─ src/
│  ├─ Engine.cs        Scan, Attribut-Anwendung, Sicherung
│  ├─ L10n.cs          Persisch / Englisch / Deutsch
│  ├─ Theme.cs         helle & dunkle Paletten + Control-Styling
│  ├─ MainForm.cs      Hauptfenster und Drei-Schritte-Ablauf
│  ├─ AboutForm.cs     Über-Dialog
│  ├─ Settings.cs      Sprache/Design in %APPDATA%
│  ├─ AppIcon.cs       eingebettetes Icon
│  ├─ Program.cs       Einstiegspunkt + CLI-Schalter
│  ├─ AssemblyInfo.cs  Versionsmetadaten
│  └─ app.manifest     DPI + unterstützte Windows-Versionen
├─ assets/             Icon, Banner, Screenshots
├─ docs/               Projektseite (GitHub Pages, EN/FA/DE)
├─ build.ps1           Build mit einem Befehl
├─ .github/workflows/build.yml
└─ LICENSE
```
</details>

## FAQ

**Funktioniert es mit exFAT / FAT32 / NTFS?**
Ja. Alle unterstützen die Attribute Hidden und System. Die erste Version entstand für ein 1,8-TB-exFAT-Laufwerk.

**Kann es Dateien beschädigen?**
Es wird nur `File.SetAttributes` aufgerufen. Auf Dateiinhalte wird nie geschrieben, und vorher wird eine Sicherung der Attribute angelegt.

**Warum sind manche Einträge danach noch versteckt?**
Der Explorer hat seine eigene Einstellung *„Ausgeblendete Dateien nicht anzeigen“*. F5 drücken und ggf. *Ansicht → Anzeigen → Ausgeblendete Elemente* aktivieren.

**Warum zuerst das Laufwerk wählen?**
Absicht: „Suchen“ ist gesperrt, bis ein Laufwerk gewählt ist, und „Einblenden“ erst nach einem Scan mit Ergebnissen. So kann die Operation nicht versehentlich auf dem falschen Laufwerk laufen.

**Brauche ich Admin-Rechte?**
Normalerweise nicht. Meldet der Scan bei einem Ordner Zugriffsfehler, das Programm als Administrator starten.

**Wo liegt die Sicherung?**
`%TEMP%\UnhideTool\backup-YYYYMMDD-HHMMSS.txt` — bei Bedarf an einen sicheren Ort kopieren.

## Entwickler

**AmirHossein Zarei** (A-z-exe) — Security-Enthusiast, Bug-Bounty-Hunter und Android-Entwickler.

| | |
|---|---|
| Version | 2.0.0 (2026-12-07) |
| Sprache | C# 5.0 |
| Framework | .NET Framework 4.x — WinForms |
| UI-Sprachen | فارسی · English · Deutsch |
| Plattform | Windows 7–11, x86/x64 |
| Lizenz | MIT |

- GitHub: [@A-z-exe](https://github.com/A-z-exe)
- Website: [a-z-exe.github.io](https://a-z-exe.github.io/)
- Telegram: [@A_z_exe](https://t.me/A_z_exe)
- LinkedIn: [AmirHossein Zarei](https://www.linkedin.com/in/amirhossein-zarei-7a401385)

Dieselben Informationen stehen in der App unter **F1** (Über).

## Lizenz

[MIT](LICENSE) © 2026 AmirHossein Zarei (A-z-exe)
