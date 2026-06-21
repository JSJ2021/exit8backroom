using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField]
    private float interactDistance = 3f;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryInteract();
        }
    }

    private void TryInteract()
    {
        Camera cam = Camera.main;

        Ray ray = new Ray(
            cam.transform.position,
            cam.transform.forward);

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactDistance))
        {
            Debug.Log($"Interacting with {hit.collider.name}");
            if (hit.collider.TryGetComponent(
                out IInteractable interactable))
            {
                Debug.Log($"Interacting with {hit.collider.name}");
                interactable.Interact();
            }
        }
    }
}