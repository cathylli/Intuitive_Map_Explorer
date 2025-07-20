using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ImageTargetHandler : MonoBehaviour
{
    [SerializeField]
    ARTrackedImageManager m_ARTrackedImageManager; // Referenz zum AR Tracked Image Manager

    // Dictionary, um die instanziierten GameObjects pro erkanntem Bild zu speichern
    private Dictionary<string, GameObject> spawnedObjects = new Dictionary<string, GameObject>();

    void OnEnable()
    {
        // Abonnieren des Events, das ausgelöst wird, wenn sich der Status der verfolgten Bilder ändert
        m_ARTrackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    void OnDisable()
    {
        // Deabonnieren des Events
        m_ARTrackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        // Neue Bilder, die erkannt wurden
        foreach (var trackedImage in eventArgs.added)
        {
            Debug.Log($"Neues Bild erkannt: {trackedImage.referenceImage.name}");
            // Hier kannst du dein spezifisches GameObject instanziieren oder aktivieren
            // Das Tracked Image Prefab wird bereits instanziiert, wenn du es im Manager zugewiesen hast.
            // Du könntest hier spezifische Logik für jedes Bild implementieren,
            // z.B. unterschiedliche Modelle basierend auf dem Bildnamen.

            // Beispiel: Wenn du ein Prefab im Manager zugewiesen hast, ist es bereits da.
            // Du könntest es hier nur aktivieren oder anpassen.
            // Wenn du NICHT das Prefab im Manager zugewiesen hast, könntest du es hier instanziieren:
            // GameObject newObject = Instantiate(yourSpecificPrefabForThisImage, trackedImage.transform);
            // spawnedObjects[trackedImage.referenceImage.name] = newObject;

            // Da der Manager das Prefab instanziiert, können wir es hier direkt anpassen
            // Das instanziierte Prefab ist das 'trackedImage.gameObject'
            trackedImage.gameObject.SetActive(true); // Sicherstellen, dass es sichtbar ist
            // trackedImage.gameObject.transform.position = trackedImage.transform.position;
            // trackedImage.gameObject.transform.rotation = trackedImage.transform.rotation;
        }

        // Bilder, die aktualisiert wurden (Position, Rotation, Skalierung)
        foreach (var trackedImage in eventArgs.updated)
        {
            // Debug.Log($"Bild aktualisiert: {trackedImage.referenceImage.name} - Tracking State: {trackedImage.trackingState}");
            // Hier kannst du Logik für die Aktualisierung implementieren, z.B. Animationen starten
            if (trackedImage.trackingState == TrackingState.Tracking)
            {
                trackedImage.gameObject.SetActive(true);
            }
            else if (trackedImage.trackingState == TrackingState.Limited)
            {
                // Bild ist teilweise sichtbar oder Tracking ist eingeschränkt
                trackedImage.gameObject.SetActive(true); // Oder eine andere visuelle Rückmeldung
            }
            else
            {
                // Bild wurde verloren oder Tracking ist nicht mehr möglich
                trackedImage.gameObject.SetActive(false);
            }
        }

        // Bilder, die nicht mehr verfolgt werden
        foreach (var trackedImage in eventArgs.removed)
        {
            Debug.Log($"Bild verloren: {trackedImage.referenceImage.name}");
            // Hier kannst du das GameObject deaktivieren oder zerstören
            trackedImage.gameObject.SetActive(false); // Oder Destroy(trackedImage.gameObject);
            // spawnedObjects.Remove(trackedImage.referenceImage.name);
        }
    }
}