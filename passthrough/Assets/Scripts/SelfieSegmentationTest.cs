using UnityEngine;
using UnityEngine.Networking; // Wichtig für UnityWebRequest
using System.Collections; // Wichtig für Coroutinen
using Mediapipe.SelfieSegmentation;

public class SelfieSegmentationTest : MonoBehaviour
{
    public Material maskedMaterial; // Material mit MaskedShader
    public SelfieSegmentationResource resource;
    public Texture2D defaultImage; // Hier kannst du dein Fallback-Bild aus den Assets zuweisen

    private SelfieSegmentation segmentation;

    private const string imageUrl = "unity.r0.fyi/download.php?apikey=a7130097-298e-4b16-87fd-57954ec5718e";

    void Start()
    {
        segmentation = new SelfieSegmentation(resource);
        StartCoroutine(DownloadImageAndProcess());
    }

    private IEnumerator DownloadImageAndProcess()
    {
        Texture2D imageToUse = null; // Variable für die Textur, die verwendet wird

        // Nur versuchen herunterzuladen, wenn die URL gültig ist und wir sie verwenden wollen
        if (!string.IsNullOrEmpty(imageUrl))
        {
            UnityWebRequest request = UnityWebRequestTexture.GetTexture(imageUrl);
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"Fehler beim Herunterladen des Bildes: {request.error}. Verwende das Standardbild.");
                imageToUse = defaultImage; // Setze das Standardbild bei Fehler
            }
            else
            {
                Texture2D downloadedTexture = DownloadHandlerTexture.GetContent(request);
                if (downloadedTexture != null)
                {
                    imageToUse = downloadedTexture; // Verwende das heruntergeladene Bild
                }
                else
                {
                    Debug.LogError("Heruntergeladene Textur ist null. Verwende das Standardbild.");
                    imageToUse = defaultImage; // Auch hier das Standardbild, falls der Inhalt null ist
                }
            }
        }
        else
        {
            Debug.LogWarning("Keine Bild-URL angegeben. Verwende das Standardbild.");
            imageToUse = defaultImage; // Setze das Standardbild, wenn keine URL da ist
        }

        // Stelle sicher, dass wir immer eine Textur haben, selbst wenn defaultImage nicht zugewiesen wurde
        if (imageToUse == null)
        {
            Debug.LogError("Weder ein Bild konnte heruntergeladen werden noch wurde ein Standardbild zugewiesen!");
            // Optional: Erstelle eine leere Textur oder tue etwas anderes hier, um Fehler zu vermeiden
            // imageToUse = Texture2D.blackTexture; // Zum Beispiel eine schwarze Textur
            yield break; // <-- GEÄNDERT: Beende die Coroutine hier korrekt
        }

        // Verarbeite die endgültig ausgewählte Textur
        ProcessSelectedImage(imageToUse);
    }

    private void ProcessSelectedImage(Texture2D imageToProcess)
    {
        // Sicherstellen, dass die Segmentierung initialisiert ist
        if (segmentation == null)
        {
            segmentation = new SelfieSegmentation(resource);
        }

        segmentation.ProcessImage(imageToProcess);

        // Maske setzen
        Texture mask = segmentation.texture;

        // Im Material die Texturen zuweisen
        maskedMaterial.SetTexture("_MainTex", imageToProcess);
        maskedMaterial.SetTexture("_AlphaTex", mask);
    }

    void OnDestroy()
    {
        segmentation?.Dispose();
    }
}

