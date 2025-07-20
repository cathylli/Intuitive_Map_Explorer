using UnityEngine;

public static class GoogleMapsUtils
{
    public static Vector2 PixelToLatLon(float pixelX, float pixelY, int zoom)
    {
        float mapSize = 256 * Mathf.Pow(2, zoom);

        float lon = (pixelX / mapSize - 0.5f) * 360f;
        float latRad = Mathf.Atan((float)System.Math.Sinh(Mathf.PI * (1 - 2 * pixelY / mapSize)));
        float lat = latRad * Mathf.Rad2Deg;

        // Rückgabe: x = lon, y = lat für Konsistenz
        return new Vector2(lon, lat);
    }

    public static Vector2 GetLatLonFromWorldPosition(
        Vector3 worldPos,
        Transform planeTransform,
        float centerLat,
        float centerLon,
        int zoomLevel,
        int textureWidth = 640,
        int textureHeight = 640)
    {
        float mapSize = 256 * Mathf.Pow(2, zoomLevel);

        // Konvertiere Weltposition zu lokaler Plane-Position
        Vector3 localPos = planeTransform.InverseTransformPoint(worldPos);
        
        // Hole die ursprüngliche Mesh-Größe (Unity Plane ist standardmäßig 10x10)
        Bounds meshBounds = planeTransform.GetComponent<MeshFilter>().sharedMesh.bounds;
        
        // Die lokale Position ist bereits relativ zur Plane-Mitte
        // meshBounds.size ist die ursprüngliche Mesh-Größe (z.B. 10x10 für Unity Plane)
        float normX = (localPos.x / meshBounds.size.x) + 0.5f;
        float normZ = (localPos.z / meshBounds.size.z) + 0.5f;

        // Debugging
        Debug.Log($"World Pos: {worldPos}, Local Pos: {localPos}");
        Debug.Log($"Mesh Bounds Size: {meshBounds.size}, Scale: {planeTransform.localScale}");
        Debug.Log($"Normalized: X={normX:F3}, Z={normZ:F3}");

        // Sicherstellen, dass die Werte im gültigen Bereich sind
        normX = Mathf.Clamp01(normX);
        normZ = Mathf.Clamp01(normZ);

        // Center-Pixel berechnen (Mercator-Projektion)
        float centerPixelX = (centerLon + 180.0f) / 360.0f * mapSize;
        float sinLat = Mathf.Sin(centerLat * Mathf.Deg2Rad);
        float centerPixelY = (0.5f - Mathf.Log((1 + sinLat) / (1 - sinLat)) / (4 * Mathf.PI)) * mapSize;

        // Pixel-Position berechnen
        float hitPixelX = centerPixelX - (textureWidth / 2f) + normX * textureWidth;
        float hitPixelY = centerPixelY - (textureHeight / 2f) + (1 - normZ) * textureHeight;

        Debug.Log($"Center Pixels: X={centerPixelX:F1}, Y={centerPixelY:F1}");
        Debug.Log($"Hit Pixels: X={hitPixelX:F1}, Y={hitPixelY:F1}");

        return PixelToLatLon(hitPixelX, hitPixelY, zoomLevel);
    }
}