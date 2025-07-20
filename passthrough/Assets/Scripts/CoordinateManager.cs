using UnityEngine;

public class CoordinateManager : MonoBehaviour
{
    public static CoordinateManager Instance;

    public float latitude;
    public float longitude;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Macht das Objekt persistent über Szenen hinweg
        }
        else
        {
            Destroy(gameObject);
        }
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

