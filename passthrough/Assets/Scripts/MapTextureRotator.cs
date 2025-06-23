using UnityEngine;

public class MapTextureRotator : MonoBehaviour
{
    [Tooltip("Transform des Objekts, dessen Rotation übernommen werden soll (z. B. Cube)")]
    public Transform cubeTransform;

    private Material mat;

    void Start()
    {
        mat = GetComponent<Renderer>().material;
    }

    void Update()
    {
        if (mat != null && cubeTransform != null)
        {
            // Wir nutzen nur die Y-Rotation (z. B. wie ein Kompass)
            float angle = cubeTransform.eulerAngles.y;
            mat.SetFloat("_Rotation", -angle * Mathf.Deg2Rad); // Umrechnung in Radian
        }
    }
}
