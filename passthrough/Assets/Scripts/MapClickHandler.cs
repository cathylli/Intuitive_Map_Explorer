using UnityEngine;
using UnityEngine.SceneManagement;

public class MapClickHandler : MonoBehaviour
{
    public string targetSceneName = "StreetViewScene"; // Zielszene

    // Diese Methode wird von deinem Map-System oder Input-System aufgerufen
    public void OnMapClicked(double lat, double lng)
    {
        // Singleton-Objekt erstellen, falls nicht vorhanden
        if (StreetViewLocationManager.Instance == null)
        {
            new GameObject("StreetViewLocationManager").AddComponent<StreetViewLocationManager>();
        }

        StreetViewLocationManager.Instance.latitude = lat;
        StreetViewLocationManager.Instance.longitude = lng;

        // Szenenwechsel
        SceneManager.LoadScene(targetSceneName);
    }
}

