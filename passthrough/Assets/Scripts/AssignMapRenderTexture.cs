using UnityEngine;

public class AssignMapRenderTexture : MonoBehaviour
{
    public Renderer quadRenderer;
    public RenderTexture mapRenderTexture;

    void FixedUpdate()
    {
        quadRenderer.material.mainTexture = mapRenderTexture;
    }
}
