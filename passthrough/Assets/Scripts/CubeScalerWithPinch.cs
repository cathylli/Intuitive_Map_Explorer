using UnityEngine;

public class CubeScalerWithPinch : MonoBehaviour
{
    public OVRHand leftHand;
    public OVRHand rightHand;

    public Transform cubeToScale;

    public float minScale = 0.05f;
    public float maxScale = 0.3f;

    public float minDistance = 0.05f; // 5 cm
    public float maxDistance = 0.5f;  // 50 cm

    void Update()
    {
        if (leftHand == null || rightHand == null || cubeToScale == null)
            return;

        // Pinch-Status abfragen (Zeigefinger)
        bool leftPinching = leftHand.GetFingerIsPinching(OVRHand.HandFinger.Index);
        bool rightPinching = rightHand.GetFingerIsPinching(OVRHand.HandFinger.Index);

        if (leftPinching && rightPinching)
        {
            // Abstand beider Handpositionen
            float handDistance = Vector3.Distance(leftHand.transform.position, rightHand.transform.position);

            // Abstand → Skala umrechnen
            float t = Mathf.InverseLerp(minDistance, maxDistance, handDistance);
            float targetScale = Mathf.Lerp(minScale, maxScale, t);

            // Würfel skalieren
            cubeToScale.localScale = Vector3.one * targetScale;
        }
    }
}
