using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CollisionDetector : MonoBehaviour
{
    public GoogleMapsLoader mapLoader;
    public TextMeshProUGUI text;

    public String SceneName;
    public GameObject effektPrefab;
    public AudioSource audioSource;

    private CoordinateManager coordinateManager;

    void Start()
    {
        text.text = "Version 1";
        if (mapLoader == null)
        {
            mapLoader = FindObjectOfType<GoogleMapsLoader>();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("contactPoint")) return;

        Vector3 hitPoint = other.ClosestPoint(transform.position);

        Vector2 gps = GoogleMapsUtils.GetLatLonFromWorldPosition(
            hitPoint,
            transform,
            mapLoader.latitude,
            mapLoader.longitude,
            mapLoader.zoomLevel,
            mapLoader.mapWidth,
            mapLoader.mapHeight
        );

        if (mapLoader.zoomLevel < 15)
        {
            mapLoader.latitude = gps.y;
            mapLoader.longitude = gps.x;
            mapLoader.zoomLevel = Mathf.Min(mapLoader.zoomLevel + 2, 21);
            StartCoroutine(mapLoader.LoadGoogleMapImage());

            text.text = $"New Center: {gps.y:F6}, {gps.x:F6}\nZoom: {mapLoader.zoomLevel}";
        }
        else
        {
            GameObject obj = GameObject.FindWithTag("coordinateManager");
            if (obj != null)
            {
                coordinateManager = obj.GetComponent<CoordinateManager>();
            }

            coordinateManager.SetCoordinates(gps.y, gps.x);
            text.text = $"GPS: {gps.y:F6}, {gps.x:F6}";

            Instantiate(effektPrefab, hitPoint, Quaternion.identity);
            audioSource.Play();

            StartCoroutine(LoadSceneWithDelay());
        }
    }

    private System.Collections.IEnumerator LoadSceneWithDelay()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(SceneName);
    }
}
