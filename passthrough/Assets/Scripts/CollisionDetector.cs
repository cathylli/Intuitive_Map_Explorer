using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CollisionDetector : MonoBehaviour
{
    public float lat, lon;
    public int zoomLevel = 15;
    public TextMeshProUGUI text;

    public String SceneName;
    public GameObject effektPrefab;
    public AudioSource audioSource;
    
    private CoordinateManager coordinateManager;
    

    void Start()
    {
        text.text = "Version 1";
      


    }

    void OnTriggerEnter(Collider other)
    {
        // Nur auslösen, wenn das Objekt den Tag "contactPoint" hat
        if (!other.CompareTag("contactPoint")) return;

        // Verwende die tatsächliche Kollisionsspitze
        Vector3 hitPoint = other.ClosestPoint(transform.position);

        // WICHTIG: Jetzt verwenden wir direkt die Weltposition
        Vector2 gps = GoogleMapsUtils.GetLatLonFromWorldPosition(
            hitPoint,
            transform, // Das Transform der Plane
            lat,
            lon,
            zoomLevel,
            640, // textureWidth aus GoogleMapsLoader
            640  // textureHeight aus GoogleMapsLoader
        );

        GameObject obj = GameObject.FindWithTag("coordinateManager");
        if (obj != null)
        {
            coordinateManager = obj.GetComponent<CoordinateManager>();
        }

        // gps.x = longitude, gps.y = latitude
        coordinateManager.SetCoordinates(gps.y, gps.x);
        text.text = $"GPS: {gps.y:F6}, {gps.x:F6}";

        Instantiate(effektPrefab, hitPoint, Quaternion.identity);
        audioSource.Play();

        StartCoroutine(LoadSceneWithDelay());
    }

    private System.Collections.IEnumerator LoadSceneWithDelay()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(SceneName);
    }
}