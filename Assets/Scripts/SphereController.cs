using UnityEngine;

public class SphereController : MonoBehaviour
{
    public Transform rigTransform; // Referenz auf den Camera Rig
    private Vector3 offset;

    void Start()
    {
        if (rigTransform == null)
        {
            Debug.LogError("SphereController: rigTransform ist nicht zugewiesen!");
            return;
        }

        // Berechne den Start-Offset
        offset = transform.position - rigTransform.position;
    }

    void LateUpdate()
    {
        // Sphere folgt dem Rig mit konstantem Offset
        if (rigTransform != null)
        {
            transform.position = rigTransform.position + offset;
        }
    }
}
