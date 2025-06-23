# Meta Quest Hand Tracking Map Control System

## Überblick
Dieses System ermöglicht es, eine Google Maps Karte auf der Meta Quest durch Hand Tracking zu steuern. Ein Cube dient als Interaktions-Interface:
- **Rotation des Cubes** → Dreht die Karte
- **Zusammendrücken/Auseinanderziehen** → Zoomt die Karte

## Setup-Anleitung

### 1. Voraussetzungen
- Unity 2022.3 oder neuer
- Meta XR All-in-One SDK
- Google Maps Static API Key
- Meta Quest Gerät mit Hand Tracking aktiviert

### 2. Projekt-Setup

#### A) OVR Camera Rig hinzufügen
1. `Window` → `Package Manager` → `Meta XR All-in-One SDK` installieren
2. `Assets/Oculus/VR/Prefabs/OVRCameraRig` in die Szene ziehen
3. Main Camera löschen (wird durch OVRCameraRig ersetzt)

#### B) Hand Tracking aktivieren
1. OVRCameraRig auswählen
2. Im OVRManager Component:
   - `Hand Tracking Support` = `Controllers And Hands`
   - `Hand Tracking Frequency` = `HIGH`
3. Unter `OVRCameraRig/TrackingSpace/`:
   - `LeftHandAnchor` und `RightHandAnchor` erweitern
   - Jeweils `OVRHand` Script hinzufügen
   - Hand Type entsprechend setzen (`HandLeft`/`HandRight`)

#### C) Automatisches Setup verwenden
1. Leeres GameObject erstellen und `MapControlSetup` Script hinzufügen
2. Im Inspector auf `Setup Map Control System` klicken
3. Oder `autoSetup = true` setzen und Play drücken

### 3. Manuelle Konfiguration

#### Tags erstellen
- `MapPlane` - für die Karten-Plane
- `InteractionCube` - für den Interaktions-Cube

#### Komponenten zuweisen
1. **MapController**: Steuert die Karten-Transformation
2. **AdvancedCubeController**: Erkennt Hand-Interaktionen mit dem Cube
3. **HandGestureDetector**: Detektiert Pinch-Gesten
4. **GoogleMapsLoader**: Lädt die Karte von Google Maps API

### 4. Google Maps API Setup
1. Google Cloud Console → APIs aktivieren → Maps Static API
2. API Key generieren
3. Im `GoogleMapsLoader` Component den API Key eintragen
4. Koordinaten und Zoom Level anpassen

## Verwendung

### Hand Tracking Gesten
- **Eine Hand + Pinch**: Cube greifen und drehen → Karte rotiert
- **Beide Hände + Pinch**: Cube zusammendrücken/auseinanderziehen → Karte zoomt
- **Hover**: Hand über Cube bewegen ohne Pinch → Visuelles Feedback

### Einstellungen anpassen

#### MapController Settings
- `rotationSpeed`: Geschwindigkeit der Kartenrotation
- `zoomSpeed`: Geschwindigkeit des Zooms
- `minZoomLevel`/`maxZoomLevel`: Zoom-Grenzen

#### AdvancedCubeController Settings
- `interactionDistance`: Abstand für Hand-Erkennung
- `rotationSensitivity`: Empfindlichkeit der Rotation
- `scaleSensitivity`: Empfindlichkeit der Skalierung

#### HandGestureDetector Settings
- `pinchThreshold`: Schwellwert für Pinch-Erkennung
- `gestureHoldTime`: Mindestzeit für Gesten-Erkennung

## Debugging

### Console-Ausgaben
- Alle Scripts geben Debug-Informationen aus
- Hand Tracking Status wird angezeigt
- Interaction States werden geloggt

### Visual Debugging
- Cube ändert Farbe je nach Interaktions-Status:
  - Weiß: Normal
  - Gelb: Hand in der Nähe
  - Grün: Eine Hand interagiert
  - Cyan: Beide Hände interagieren

### Validation
MapControlSetup Script → Right Click → `Validate Setup`

## Troubleshooting

### Hand Tracking funktioniert nicht
1. Meta Quest Developer Mode aktiviert?
2. Hand Tracking in Quest Settings aktiviert?
3. OVRHand Components korrekt konfiguriert?
4. Hände im Sichtfeld der Kameras?

### Karte lädt nicht
1. Google Maps API Key korrekt?
2. Internet-Verbindung verfügbar?
3. API Limits erreicht?
4. Konsole auf Fehler prüfen

### Cube reagiert nicht
1. Hand Tracking validiert?
2. Cube Tags gesetzt?
3. Interaction Distance angepasst?
4. Script-Referenzen korrekt zugewiesen?

## Performance-Optimierung

### Für Meta Quest optimieren
- Build Settings → Android Platform
- XR Settings → Oculus
- Quality Settings auf Mobile optimieren
- Texture Compression aktivieren

### Framerate verbessern
- `smoothRotation`/`smoothScaling` deaktivieren
- Interaction Distance reduzieren
- Google Maps Bildgröße reduzieren

## Erweiterte Features

### Zusätzliche Gesten
Das System kann erweitert werden um:
- Tap-Gesten für Marker
- Swipe-Gesten für Navigation
- Voice Commands

### Mehrere Karten
- Verschiedene Karten-Layer
- Umschaltung zwischen Karten-Modi
- Synchronisation mehrerer Clients

## Script-Übersicht

1. **GoogleMapsLoader.cs**: Original Google Maps Integration
2. **MapController.cs**: Steuert Karten-Transformation basierend auf Cube
3. **AdvancedCubeController.cs**: Hauptlogik für Hand-Interaktionen
4. **HandGestureDetector.cs**: Erkennt spezielle Hand-Gesten
5. **CubeHandTracker.cs**: Alternative einfachere Implementation
6. **MapControlSetup.cs**: Automatisches Setup-System

## Build für Meta Quest

1. Build Settings → Platform → Android
2. Player Settings:
   - Minimum API Level: Android 7.0 (API 24)
   - Target API Level: Automatic (highest installed)
3. XR Plug-in Management → Oculus aktivieren
4. Build and Run → APK auf Quest installieren

Viel Erfolg mit deinem Hand Tracking Map Control System! 🗺️👋
