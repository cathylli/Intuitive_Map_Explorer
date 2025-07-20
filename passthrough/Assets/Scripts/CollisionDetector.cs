using TMPro;
using UnityEngine;

public class CollisionDetector : MonoBehaviour
{
    public float lat, lon;
    public int zoomLevel = 15;
    public TextMeshProUGUI text;

    public LoadScene loadScene;

    void Start()
    {
        text.text = "Hello World!";
    }

    void OnTriggerEnter(Collider other)
    {
        // Verwende die Weltposition des kollidierten Objekts
        Vector3 worldHitPoint = other.transform.position;

        // WICHTIG: Jetzt verwenden wir direkt die Weltposition
        Vector2 gps = GoogleMapsUtils.GetLatLonFromWorldPosition(
            worldHitPoint,
            transform, // Das Transform der Plane
            lat,
            lon,
            zoomLevel,
            640, // textureWidth aus GoogleMapsLoader
            640  // textureHeight aus GoogleMapsLoader
        );

        // gps.x = longitude, gps.y = latitude
        text.text = $"GPS: {gps.y:F6}, {gps.x:F6}"; // lat, lon Reihenfolge
        loadScene.Load(gps.y, gps.x); // Call load method with new coordinates
    
    }
}