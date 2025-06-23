using UnityEngine;

public class CubeScalerFromHands : MonoBehaviour
{
    public Transform leftHand;
    public Transform rightHand;
    public Transform cubeToScale;

    public float minScale = 0.05f;
    public float maxScale = 0.3f;

    public float minDistance = 0.05f; // 5 cm
    public float maxDistance = 0.5f;  // 50 cm

    void Update()
    {
        if (leftHand == null || rightHand == null || cubeToScale == null)
            return;

        float handDistance = Vector3.Distance(leftHand.position, rightHand.position);
        float t = Mathf.InverseLerp(minDistance, maxDistance, handDistance);
        float targetScale = Mathf.Lerp(minScale, maxScale, t);

        cubeToScale.localScale = Vector3.one * targetScale;
    }
}
