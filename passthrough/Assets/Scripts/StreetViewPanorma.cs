using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System; // Für Exception (falls nicht schon vorhanden)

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
    //private int maxX = 8; 
    //private int maxY = 4; 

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
        // Optional: Einen Radius hinzufügen, um die Chance zu erhöhen, ein Panorama zu finden
        // string metadataUrl = $"https://maps.googleapis.com/maps/api/streetview/metadata?location={latitude},{longitude}&radius=500&key={apiKey}";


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
                // Verwendung der erweiterten StreetViewMetadata Klasse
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

    // 2️⃣ Zoom & Tile-Dimensionen berechnen
    int zoom = this.zoom; // bereits definiert
    int tilesX = 1 << zoom;
    int tilesY = 1 << (zoom - 1); // typischerweise halbe Höhe
    int width = tileSize * tilesX;
    int height = tileSize * tilesY;
    panoramaTexture = new Texture2D(width, height, TextureFormat.RGB24, false);
    panoramaTexture.wrapMode = TextureWrapMode.Clamp;

    // 3️⃣ Jedes Tile herunterladen
    for (int y = 0; y < tilesY; y++)
    {
        for (int x = 0; x < tilesX; x++)
        {
            string url = $"https://tile.googleapis.com/v1/streetview/tiles/{zoom}/{x}/{y}"
                + $"?session={session}&key={apiKey}&panoId={panoId}";

            UnityWebRequest www = UnityWebRequestTexture.GetTexture(url);
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                Texture2D tile = DownloadHandlerTexture.GetContent(www);
                tile = MirrorTextureHorizontal(tile);
                panoramaTexture.SetPixels(
                    (tilesX - 1 - x) * tileSize,
                    (tilesY - 1 - y) * tileSize,
                    tileSize, tileSize,
                    tile.GetPixels()
                );
            }
            else Debug.LogError($"Tile Fehler: {www.error} bei {url}");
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
    Debug.Log("Panorama geladen und an Texture gebunden!");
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