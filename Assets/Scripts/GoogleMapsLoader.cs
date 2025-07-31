using UnityEngine;
using System.Collections;
using UnityEngine.Networking;

public class GoogleMapsLoader : MonoBehaviour
{
    [SerializeField] private ApiKeyConfig apiKeyConfig;
    public float latitude = 52.5200f;
    public float longitude = 13.4050f;

    [Range(0, 21)]
    public int zoomLevel = 15;
    public int mapWidth = 640;
    public int mapHeight = 640;
    public MeshRenderer targetPlaneRenderer;

    void Start()
    {
        if (apiKeyConfig == null || string.IsNullOrEmpty(apiKeyConfig.GoogleApiKey))
        {
            Debug.LogError("API Key Config nicht zugewiesen oder Google API Key ist leer!");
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

    public IEnumerator LoadGoogleMapImage()
    {
        string url = $"https://maps.googleapis.com/maps/api/staticmap?" +
                     $"center={latitude},{longitude}" +
                     $"&zoom={zoomLevel}" +
                     $"&size={mapWidth}x{mapHeight}" +
                     $"&key={apiKeyConfig.GoogleApiKey}";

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
