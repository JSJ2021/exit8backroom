using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField]
    private float interactDistance = 3f;

    public bool IsInteracting { get; private set; }

    //private void Update()
    //{
    //    if (Input.GetKeyDown(KeyCode.E))
    //    {
    //        TryInteract();
    //    }
    //}
    public void OnInteract(InputValue value)
    {
        IsInteracting = value.isPressed;
        if (value.isPressed)
        {
            TryInteract();
            Debug.Log("Interact button pressed");
        }
        else
        {
            Debug.Log("Interact button released");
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
            Debug.Log($"Ray Hit : {hit.collider.name}");

            IInteractable interactable =
                hit.collider.GetComponent<IInteractable>();

            if (interactable == null)
            {
                interactable =
                    hit.collider.GetComponentInParent<IInteractable>();
            }

            if (interactable == null)
            {
                interactable =
                    hit.collider.GetComponentInChildren<IInteractable>();
            }

            if (interactable != null)
            {
                Debug.Log($"Interactable Found : {hit.collider.name}");
                interactable.Interact();
            }
        }
    }
}