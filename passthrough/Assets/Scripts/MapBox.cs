using UnityEngine;
using UnityEngine.Networking;
using System;
using System.Collections;

public class MapBoxTexture : MonoBehaviour
{
    public string AccessToken;
    public float Latitude = -33.88f;
    public float Longitude = 151.2189f;
    public float zoom = 12.0f;
    public int bearing = 0;
    public int pitch = 0;
    public enum style { Light, Dark, Streets, Outdoors, Satellite, SatelliteStreets };
    public style mapStyle = style.Streets;
    private string[] styleStr = new string[] { "light-v10", "dark-v10", "streets-v11", "outdoors-v11", "satellite-v9", "satellite-streets-v11" };

    public int mapWidth = 512;
    public int mapHeight = 512;

    public Material mapMaterial; // Dein Material für das Objekt (z.B. Quad/Plane)

    void Start()
    {
        StartCoroutine(LoadMapTexture());
    }

    IEnumerator LoadMapTexture()
    {
        string url = $"https://api.mapbox.com/styles/v1/mapbox/{styleStr[(int)mapStyle]}/static/{Longitude},{Latitude},{zoom},{bearing},{pitch}/{mapWidth}x{mapHeight}?access_token={AccessToken}";
        Debug.Log("Mapbox URL: " + url);

        UnityWebRequest www = UnityWebRequestTexture.GetTexture(url);
        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("WWW ERROR: " + www.error);
        }
        else
        {
            Texture2D mapTexture = DownloadHandlerTexture.GetContent(www);

            if (mapMaterial != null)
            {
                mapMaterial.mainTexture = mapTexture;
            }
            else
            {
                // Falls kein Material zugewiesen ist: Versuche, das Material dieses Objekts zu verwenden
                Renderer renderer = GetComponent<Renderer>();
                if (renderer != null)
                    renderer.material.mainTexture = mapTexture;
            }
        }
    }
}
