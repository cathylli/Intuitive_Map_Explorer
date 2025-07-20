using UnityEngine;

public class AssignRenderTexture : MonoBehaviour
{
    public Camera mapCamera;
    public RenderTexture mapRenderTexture;

    void Start()
    {
        if (mapCamera != null && mapRenderTexture != null)
        {
            mapCamera.targetTexture = mapRenderTexture;
        }
    }
}
