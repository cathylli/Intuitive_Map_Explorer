using UnityEngine;

public class StreetViewLocationManager : MonoBehaviour
{
    public static StreetViewLocationManager Instance;

    public double latitude;
    public double longitude;

    void Awake()
    {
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
