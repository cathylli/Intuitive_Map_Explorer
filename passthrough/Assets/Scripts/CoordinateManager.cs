using UnityEngine;

public class CoordinateManager : MonoBehaviour
{
    public static CoordinateManager Instance;

    public float latitude;
    public float longitude;

    void Awake()
    {
        GameObject existing = GameObject.FindWithTag("coordinateManager");
        if (existing != null && existing != this.gameObject)
        {
            // Übernehme die Werte ins existierende Objekt
            CoordinateManager other = existing.GetComponent<CoordinateManager>();
            if (other != null)
            {
                other.SetCoordinates(other.latitude, other.longitude);
            }
            Destroy(gameObject);
            return;
        }
        // Falls kein existierendes Objekt, setze Tag und mache persistent
        gameObject.tag = "coordinateManager";
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetCoordinates(float lat, float lon)
    {
        latitude = lat;
        longitude = lon;
    }

    public (float, float) GetCoordinates()
    {
        return (latitude, longitude);
    }
}

