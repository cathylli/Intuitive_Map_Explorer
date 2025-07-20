using UnityEngine;

public class LoadScene : MonoBehaviour
{

    public float latitude;
    public float longitude;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Load(float lat, float lon)
    {
        latitude = lat;
        longitude = lon;
    }
}
