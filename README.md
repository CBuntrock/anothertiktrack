# TikTok Live Comments Exporter

Eine C# Konsolenanwendung zum Exportieren von Kommentaren aus TikTok Live-Streams in JSON oder CSV Format.

Basiert auf [TikTokLiveSharp](https://github.com/frankvHoof93/TikTokLiveSharp).

## Voraussetzungen

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) oder höher

## Installation

```bash
git clone https://github.com/CBuntrock/anothertiktrack.git
cd anothertiktrack
dotnet restore
dotnet build
```

## Verwendung

### Interaktiver Modus

```bash
dotnet run
```

Die Anwendung fragt nach dem TikTok-Benutzernamen oder der Room-ID und dem gewünschten Export-Format.

### Kommandozeilen-Argumente

```bash
# Mit Benutzername
dotnet run -- --host <username>

# Mit Room-ID
dotnet run -- --roomid <id>

# Mit spezifischem Format
dotnet run -- --host <username> --format csv

# Mit benutzerdefiniertem Ausgabepfad
dotnet run -- --host <username> --format json --output meine_kommentare.json
```

### Optionen

| Option | Kurz | Beschreibung |
|--------|------|--------------|
| `--host` | `-h` | TikTok-Benutzername des Hosts |
| `--roomid` | `-r` | Room-ID des Live-Streams |
| `--format` | `-f` | Export-Format: `json` oder `csv` (Standard: json) |
| `--output` | `-o` | Ausgabedatei-Pfad (wird automatisch generiert wenn nicht angegeben) |
| `--help` | | Hilfe anzeigen |

### Beispiele

```bash
# Verbinde mit Benutzername, exportiere als JSON
dotnet run -- --host coolstreamer

# Verbinde mit Room-ID, exportiere als CSV
dotnet run -- --roomid 7123456789 --format csv

# Vollständige Angabe
dotnet run -- -h coolstreamer -f json -o stream_comments.json
```

## Ausgabe

### JSON Format

```json
[
  {
    "Timestamp": "2024-01-15T20:30:45",
    "UserId": "user123",
    "Username": "user123",
    "Nickname": "Cool User",
    "Message": "Hello stream!",
    "IsSubscriber": true,
    "IsModerator": false
  }
]
```

### CSV Format

```csv
Timestamp,UserId,Username,Nickname,Message,IsSubscriber,IsModerator
2024-01-15 20:30:45,user123,user123,Cool User,Hello stream!,True,False
```

## Beenden

Drücke `Ctrl+C` um die Aufzeichnung zu beenden. Die Kommentare werden automatisch in der angegebenen Datei gespeichert.

## Projektstruktur

```
├── Program.cs                     # Hauptanwendung
├── Models/
│   └── Comment.cs                 # Kommentar-Datenmodell
├── Services/
│   └── CommentExporter.cs         # Export-Logik für JSON/CSV
└── TikTokCommentsExporter.csproj  # Projektdatei
```

## Lizenz

MIT
