using UnityEngine;
using System.Collections;
using UnityEngine.Networking;

public class GoogleMapsLoader : MonoBehaviour
{
    public string apiKey = "REDACTED_GOOGLE_API_KEY________________";
    public float latitude = 52.5200f;
    public float longitude = 13.4050f;

    [Range(0, 21)]
    public int zoomLevel = 15;
    public int mapWidth = 640;
    public int mapHeight = 640;
    public MeshRenderer targetPlaneRenderer;
    public CollisionDetector collisionDetector;

    void Start()
    {
        if (string.IsNullOrEmpty(apiKey))
        {
            return;
        }

        if (targetPlaneRenderer == null)
        {
            targetPlaneRenderer = GetComponent<MeshRenderer>();
            if (targetPlaneRenderer == null)
            {
                return;
            }
        }
        StartCoroutine(LoadGoogleMapImage());
    }

    private void UpdatecollisionDetectorPosition()
    {
        collisionDetector.lat = latitude;
        collisionDetector.lon = longitude;
        collisionDetector.zoomLevel = zoomLevel;
        
    }
    public IEnumerator LoadGoogleMapImage()
    {
        UpdatecollisionDetectorPosition();
        string url = $"https://maps.googleapis.com/maps/api/staticmap?" +
                     $"center={latitude},{longitude}" +
                     $"&zoom={zoomLevel}" +
                     $"&size={mapWidth}x{mapHeight}" +
                     $"&key={apiKey}";

        using (UnityWebRequest webRequest = UnityWebRequestTexture.GetTexture(url))
        {
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                Texture2D texture = DownloadHandlerTexture.GetContent(webRequest);
                if (targetPlaneRenderer != null && targetPlaneRenderer.material != null)
                {
                    targetPlaneRenderer.material.mainTexture = texture;
                }
            }
        }
    }
}