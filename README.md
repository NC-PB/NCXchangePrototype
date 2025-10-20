# NC-Code Converter & Analyzer

Ein Windows Forms-Tool zum Konvertieren und Analysieren von NC-Code (CNC-Maschinensteuerung) für **Fanuc** und **Heidenhain** Steuerungen. Das Projekt wandelt NC-Programme in eine intermediate DSL (Domain-Specific Language) um und bietet Analysefunktionen für Werkzeugwege.

## 🎯 Features

### NC-Code Parser
- **Fanuc Parser**: Unterstützt Standard-Fanuc G-Code Format
- **Heidenhain Parser**: Unterstützt Heidenhain Klartext Format
- Automatische Erkennung des Steuerungstyps beim Öffnen von Dateien

### Unterstützte NC-Befehle
- **Linearinterpolation**: G0 (Eilgang), G1 (Linearinterpolation)
- **Kreisinterpolation**: G2/G3 (mit Radius oder Mittelpunkt)
- **Bearbeitungszyklen**: 
  - Bohren (G81/CYCL DEF 200)
  - Bohren mit Verweilzeit (G82)
  - Tiefbohren (G83/CYCL DEF 203)
  - Gewindebohren (G84/CYCL DEF 207)
  - Reiben (G85/CYCL DEF 201)
- **Werkzeugverwaltung**: Werkzeugaufruf, Spindeldrehzahl, Vorschub
- **Koordinatensysteme**: Nullpunktverschiebung, Ursprünge (G54-G59)
- **Radiuskorrektur**: G40/G41/G42 (links/rechts/aus)
- **Arbeitsebenen**: G17/G18/G19 (XY/XZ/YZ)

### Analytics-Module
- **Point-to-Point Distance**: Berechnet Euklidische Abstände zwischen aufeinanderfolgenden Punkten im Werkzeugweg
- **Angular Variation**: Analysiert Winkeländerungen entlang des Werkzeugwegs (A/B/C-Achsen)

## 🛠️ Technische Details

### Architektur



### Technologie-Stack
- **.NET Framework 4.8**
- **Windows Forms** für die GUI
- **Regex** für Parsing und Tokenisierung
- **System.Numerics** für Vektorberechnungen

## 📋 Voraussetzungen

- Windows OS
- .NET Framework 4.8 oder höher
- Visual Studio 2019/2022 (für Entwicklung)

## 🚀 Installation & Verwendung

### Kompilieren
1. Repository klonen oder herunterladen
2. Lösung in Visual Studio öffnen
3. Projekt kompilieren (F6)
4. Ausführbare Datei starten

### Nutzung
1. **Datei öffnen**: Klicken Sie auf "Öffnen" und wählen Sie eine NC-Datei (.nc, .txt)
2. **Automatische Konvertierung**: Die Software erkennt automatisch den Steuerungstyp
3. **Intermediate Code**: Der konvertierte DSL-Code wird im rechten Textfeld angezeigt
4. **Analytics**:
   - NC-Code in das Analytics-Feld eingeben
   - Steuerungstyp auswählen (Fanuc/Heidenhain)
   - Analyse-Funktion wählen (Point-to-Point/Angular Variation)

## 📝 DSL-Format

Die Intermediate Code Representation verwendet folgendes Format:
[FUNCTION:ADDRESS=VALUE]


Beispiele:
[GOTO:X=100.5] [GOTO:Y=200.3] [GOTO:Z=-50.0] [FEEDRATE=350] [INTERPOLATION:RAPID=FALSE] [ARC:TYPE=CW] [ARC:ENDPOINT_X=150] [ARC:RADIUS=50]


## 🧪 Tests

Das Projekt enthält Unit-Tests für beide Parser:
- `ParserFanucTests.cs`
- `ParserHeidenhainTests.cs`

## 🔧 Erweiterbarkeit

Um einen neuen Steuerungstyp hinzuzufügen:
1. Implementieren Sie das `IParser`-Interface
2. Erstellen Sie entsprechende Parsing-Logik
3. Fügen Sie die Erkennung in `Form1.cs` hinzu

## 📄 Lizenz

Copyright © 2023 by cnc-master.xyz

## 👤 Autor

cnc-master.xyz

## 🤝 Contributing

Contributions, Issues und Feature-Requests sind willkommen!

## ⚠️ Haftungsausschluss

Diese Software ist ein Prototyp zu Demonstrationszwecken. Verwenden Sie den generierten Code nicht ohne vorherige Überprüfung in Produktionsumgebungen. Der Autor übernimmt keine Haftung für Schäden durch die Verwendung dieser Software.

## 📚 Weitere Informationen

- [Fanuc G-Code Reference](https://www.fanuc.eu)
- [Heidenhain TNC Programming](https://www.heidenhain.com)
- [Euklidische Distanz](https://en.wikipedia.org/wiki/Euclidean_distance)