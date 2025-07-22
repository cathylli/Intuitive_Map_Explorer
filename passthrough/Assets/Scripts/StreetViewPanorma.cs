using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System;
using System.Collections.Generic;

public class StreetViewPanorama : MonoBehaviour
{
    public double latitude = 48.67581885869637; 
    public double longitude = 7.701192981003878;
    public int radius = 500;

    string apiKey = "REDACTED_GOOGLE_API_KEY________________"; 
    public string panoId; 
    public Material panoramaMaterial;

    int tileSize = 512;
    int zoom = 3;

    Texture2D panoramaTexture;

    void Start()
    {
        // Werte aus dem CoordinateManager lesen (über Tag)
        GameObject cmObj = GameObject.FindWithTag("coordinateManager");
        if (cmObj != null)
        {
            CoordinateManager cm = cmObj.GetComponent<CoordinateManager>();
            if (cm != null)
            {
                latitude = cm.latitude;
                longitude = cm.longitude;
            }
            else
            {
                Debug.LogWarning("CoordinateManager-Komponente nicht gefunden am Objekt mit Tag 'coordinateManager'.");
            }
        }
        else
        {
            Debug.LogWarning("Kein Objekt mit Tag 'coordinateManager' gefunden. Verwende Standardwerte.");
        }
        Debug.Log($"Lade StreetView für Lat: {latitude}, Lng: {longitude}");
        StartCoroutine(GetStreetViewMetadataAndDownloadPanorama());
    }

    IEnumerator GetStreetViewMetadataAndDownloadPanorama()
    {
        string metadataUrl = $"https://maps.googleapis.com/maps/api/streetview/metadata?location={latitude},{longitude}&radius={radius}&key={apiKey}";

        Debug.Log("Abrufen der Pano ID von: " + metadataUrl);
        UnityWebRequest wwwMetadata = UnityWebRequest.Get(metadataUrl);
        
        yield return wwwMetadata.SendWebRequest(); 

        bool shouldStartDownloadPanorama = false; 

        if (wwwMetadata.result == UnityWebRequest.Result.Success)
        {
            string json = wwwMetadata.downloadHandler.text;
            Debug.Log("JSON Response für Metadaten: " + json);

            try
            {
                StreetViewMetadata metadata = JsonUtility.FromJson<StreetViewMetadata>(json);
                if (metadata.status == "OK")
                {
                    this.panoId = metadata.pano_id; 
                    Debug.Log("Erfolgreich Pano ID abgerufen: " + this.panoId);
                    shouldStartDownloadPanorama = true; 
                }
                else
                {
                    Debug.LogError("Fehler beim Abrufen der Pano ID (Status): " + metadata.status);
                    if (!string.IsNullOrEmpty(metadata.error_message)) {
                        Debug.LogError("API Error Message: " + metadata.error_message);
                    }
                    if (!string.IsNullOrEmpty(this.panoId)) { 
                        Debug.LogWarning("Verwende vorhandene Pano ID (Fallback), da Metadaten-Abruf fehlgeschlagen: " + this.panoId);
                        shouldStartDownloadPanorama = true; 
                    } else {
                         Debug.LogError("Keine Pano ID verfügbar. Abbruch des Panorama-Downloads.");
                    }
                }
            }
            catch (ArgumentException e) 
            {
                Debug.LogError("Fehler beim Parsen des Metadaten-JSON: " + e.Message);
                 if (!string.IsNullOrEmpty(this.panoId)) {
                    Debug.LogWarning("Verwende vorhandene Pano ID, da Parsing fehlgeschlagen: " + this.panoId);
                    shouldStartDownloadPanorama = true;
                } else {
                    Debug.LogError("Keine Pano ID verfügbar nach Parsing-Fehler. Abbruch des Panorama-Downloads.");
                }
            }
        }
        else
        {
            Debug.LogError("Fehler beim UnityWebRequest für Metadaten: " + wwwMetadata.error);
             if (!string.IsNullOrEmpty(this.panoId)) {
                Debug.LogWarning("Verwende vorhandene Pano ID, da Download fehlgeschlagen: " + this.panoId);
                shouldStartDownloadPanorama = true;
            } else {
                Debug.LogError("Keine Pano ID verfügbar nach Download-Fehler. Abbruch des Panorama-Downloads.");
            }
        }

        if (shouldStartDownloadPanorama)
        {
            yield return StartCoroutine(DownloadPanorama());
        }
        else
        {
            Debug.Log("DownloadPanorama wurde nicht gestartet, da keine gültige Pano ID gefunden wurde.");
        }
    }

    IEnumerator DownloadPanorama()
    {
        if (string.IsNullOrEmpty(panoId))
        {
            Debug.LogError("Keine panoId vorhanden.");
            yield break;
        }

        // 1️⃣ Session Token erstellen
        string sessUrl = $"https://tile.googleapis.com/v1/createSession?key={apiKey}";
        string sessBody = "{\"mapType\":\"streetview\",\"language\":\"de-DE\",\"region\":\"DE\"}";
        UnityWebRequest sessReq = new UnityWebRequest(sessUrl, "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(sessBody);
        sessReq.uploadHandler = new UploadHandlerRaw(bodyRaw);
        sessReq.downloadHandler = new DownloadHandlerBuffer();
        sessReq.SetRequestHeader("Content-Type", "application/json");
        yield return sessReq.SendWebRequest();

        if (sessReq.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("SessionToken-Fehler: " + sessReq.error);
            yield break;
        }
        var sessJson = JsonUtility.FromJson<SessionResponse>(sessReq.downloadHandler.text);
        string session = sessJson.session;

        // Setze tileSize dynamisch aus der SessionResponse
        tileSize = sessJson.tileWidth;
        Debug.Log($"tileSize dynamisch gesetzt auf: {tileSize}");

        // 2️⃣ Zoom & Tile-Dimensionen berechnen
        int zoom = this.zoom;
        int maxTilesX = 1 << zoom; // 8 bei zoom 3
        int tilesY = 1 << (zoom - 1); // 4 bei zoom 3

        // 3️⃣ Alle verfügbaren Tiles sammeln
        Dictionary<string, Texture2D> tileCache = new Dictionary<string, Texture2D>();
        
        // Die Google Street View API liefert eine feste Anzahl von X-Tiles für einen bestimmten Zoom-Level,
        // und diese müssen nicht unbedingt bei 0 anfangen oder lückenlos sein.
        // Wir müssen alle potenziellen X-Koordinaten durchgehen und dann den tatsächlichen Bereich bestimmen.
        List<int> foundXCoords = new List<int>();

        for (int y = 0; y < tilesY; y++)
        {
            for (int x = 0; x < maxTilesX; x++) // Gehe alle möglichen X-Koordinaten durch
            {
                string url = $"https://tile.googleapis.com/v1/streetview/tiles/{zoom}/{x}/{y}"
                    + $"?session={session}&key={apiKey}&panoId={panoId}";

                UnityWebRequest www = UnityWebRequestTexture.GetTexture(url);
                yield return www.SendWebRequest();

                if (www.result == UnityWebRequest.Result.Success)
                {
                    Texture2D tile = DownloadHandlerTexture.GetContent(www);
                    // Die Textur wird gespiegelt, um die korrekte Ausrichtung in Unity zu erhalten.
                    // Bei Google Street View Tiles sind die x-Koordinaten oft umgekehrt.
                    tile = MirrorTextureHorizontal(tile); 
                    tileCache[$"{x},{y}"] = tile;
                    if (!foundXCoords.Contains(x))
                    {
                        foundXCoords.Add(x);
                    }
                }
            }
        }

        foundXCoords.Sort(); // Sortiere die gefundenen X-Koordinaten

        // Berechne die tatsächliche Anzahl der Tiles basierend auf den gefundenen X-Koordinaten
        int actualTilesX = foundXCoords.Count;
        Debug.Log($"Gefundene Tiles in X-Richtung: {actualTilesX}");

        if (actualTilesX == 0)
        {
            Debug.LogError("Keine Tiles gefunden. Panorama kann nicht erstellt werden.");
            yield break;
        }

        // 4️⃣ Erstelle Textur mit korrekter Größe
        int width = tileSize * actualTilesX;
        int height = tileSize * tilesY;
        panoramaTexture = new Texture2D(width, height, TextureFormat.RGB24, false);
        panoramaTexture.wrapMode = TextureWrapMode.Clamp;

        // 5️⃣ Platziere die Tiles in der richtigen Reihenfolge
        for (int y = 0; y < tilesY; y++)
        {
            for (int i = 0; i < actualTilesX; i++)
            {
                int x = foundXCoords[i]; // Nutze die sortierten, gefundenen X-Koordinaten
                string key = $"{x},{y}";
                if (tileCache.ContainsKey(key))
                {
                    // Die x-Position für SetPixels muss die inverse der Schleifenvariable 'i' sein,
                    // da die Texturen von links nach rechts aufgebaut werden, aber die Street View Tiles
                    // in der API oft umgekehrt sind oder eine spezielle Anordnung erfordern.
                    // Die y-Position muss ebenfalls umgedreht werden, da Unity (0,0) unten links ist,
                    // während die Street View Tiles (0,0) oft oben links sind.
                    panoramaTexture.SetPixels(
                        (actualTilesX - 1 - i) * tileSize, // Invertiere die X-Reihenfolge
                        (tilesY - 1 - y) * tileSize,       // Invertiere die Y-Reihenfolge
                        tileSize, 
                        tileSize,
                        tileCache[key].GetPixels()
                    );
                }
                else
                {
                    Debug.LogWarning($"Tile {x},{y} nicht gefunden, leeres Feld wird verwendet.");
                }
            }
        }

        panoramaTexture.Apply();

        // 🎥 Renderer & Material setzen
        var renderer = GetComponent<Renderer>();
        if (!renderer)
        {
            Debug.LogError("Renderer fehlt.");
            yield break;
        }
        if (!panoramaMaterial)
        {
            Debug.LogError("Material fehlt.");
            yield break;
        }

        renderer.material = panoramaMaterial;
        panoramaMaterial.mainTexture = panoramaTexture;
        Debug.Log($"Panorama geladen! Texture: {width}x{height}");
    }

    Texture2D MirrorTextureHorizontal(Texture2D original)
    {
        int width = original.width;
        int height = original.height;
        Texture2D mirrored = new Texture2D(width, height, original.format, false);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                mirrored.SetPixel(width - 1 - x, y, original.GetPixel(x, y));
            }
        }
        mirrored.Apply();
        return mirrored;
    }

    // Hilfsklasse zum Deserialisieren des Session-Requests
    [Serializable]
    private class SessionResponse
    {
        public string session;
        public string expiry;
        public int tileWidth;
        public int tileHeight;
        public string imageFormat;
    }

    [System.Serializable]
    public class StreetViewMetadata
    {
        public string status;
        public string pano_id;
        public string copyright; 
        public string date; 
        public Location location;
        public string error_message;
    }

    [System.Serializable]
    public class Location
    {
        public double lat;
        public double lng;
    }
}