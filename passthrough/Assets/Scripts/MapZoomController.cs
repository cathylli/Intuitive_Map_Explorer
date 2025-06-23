using UnityEngine;

public class MapZoomController : MonoBehaviour
{
    [Tooltip("Das Objekt, das skaliert wird (z. B. der Cube)")]
    public Transform cubeTransform;

    [Tooltip("Google Maps Loader Script, das die Karte lädt")]
    public GoogleMapsLoader mapLoader;

    [Tooltip("Minimale und maximale Größe des Cubes")]
    public float minScale = 0.05f;
    public float maxScale = 0.3f;

    [Tooltip("Zoom-Level Bereich")]
    public int minZoomLevel = 10;
    public int maxZoomLevel = 20;

    private int lastZoomLevel = -1;

    void Update()
    {
        if (cubeTransform == null || mapLoader == null)
            return;

        // Aktuelle Skalierung auslesen (z. B. X-Skala)
        float currentScale = cubeTransform.localScale.x;

        // Clampen
        currentScale = Mathf.Clamp(currentScale, minScale, maxScale);

        // Linearer Zoom-Level aus Skalierung
        float t = Mathf.InverseLerp(minScale, maxScale, currentScale);
        int zoom = Mathf.RoundToInt(Mathf.Lerp(minZoomLevel, maxZoomLevel, t));

        // Nur wenn sich Zoom-Level geändert hat
        if (zoom != lastZoomLevel)
        {
            lastZoomLevel = zoom;
            mapLoader.zoomLevel = zoom;
            mapLoader.StartCoroutine(mapLoader.LoadGoogleMapImage());
        }
    }
}
