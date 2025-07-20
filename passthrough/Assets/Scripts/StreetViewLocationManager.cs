using UnityEngine;

public class StreetViewLocationManager : MonoBehaviour
{
    public static StreetViewLocationManager Instance;

    public double latitude;
    public double longitude;

    void Awake()
    {
        // Singleton-Pattern, damit Instanz beim Szenenwechsel nicht verloren geht
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
