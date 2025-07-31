using UnityEngine;
using Mediapipe.SelfieSegmentation;

public class SelfieSegmentationTest : MonoBehaviour
{
    public Material maskedMaterial; // Material mit MaskedShader
    public SelfieSegmentationResource resource;
    public Texture2D inputImage; // Hier das Bild direkt zuweisen

    private SelfieSegmentation segmentation;

    void Start()
    {
        segmentation = new SelfieSegmentation(resource);
        ProcessInputImage();
    }

    private void ProcessInputImage()
    {
        if (inputImage == null)
        {
            Debug.LogError("Kein Input-Bild zugewiesen! Bitte weise ein Texture2D im Inspector zu.");
            return;
        }

        ProcessSelectedImage(inputImage);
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

