using UnityEngine;

public class DragObject : MonoBehaviour
{
    private bool dragging = false;
    private Transform interactorTransform;

    public void StartDrag(GameObject interactor)
    {
        dragging = true;
        interactorTransform = interactor.transform;
    }

    public void EndDrag()
    {
        dragging = false;
        interactorTransform = null;
    }

    void Update()
    {
        if (dragging && interactorTransform != null)
        {
            // Position des Interactors vor dem Objekt
            Vector3 target = interactorTransform.position + interactorTransform.forward * 0.5f;
            transform.position = Vector3.Lerp(transform.position, target, Time.deltaTime * 10f);
        }
    }
}
