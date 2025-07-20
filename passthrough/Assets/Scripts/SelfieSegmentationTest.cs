using UnityEngine;
using Mediapipe.SelfieSegmentation;

public class SelfieSegmentationTest : MonoBehaviour
{
    public Texture2D testImage; // dein Bild aus Assets
    public Material maskedMaterial; // Material mit MaskedShader
    public SelfieSegmentationResource resource;

    private SelfieSegmentation segmentation;

    void Start()
    {
        segmentation = new SelfieSegmentation(resource);
        segmentation.ProcessImage(testImage);

        // Maske setzen
        Texture mask = segmentation.texture;

        // Im Material die Texturen zuweisen
        maskedMaterial.SetTexture("_MainTex", testImage);
        maskedMaterial.SetTexture("_AlphaTex", mask);
    }

    void OnDestroy()
    {
        segmentation?.Dispose();
    }
}

