using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputReader : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference sprintAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference interactAction;

    [Header("Dead Zone")]
    [SerializeField] private float moveDeadZone = 0.1f;
    [SerializeField] private float lookDeadZone = 0.1f;

    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }

    public bool IsMoving { get; private set; }
    public bool IsSprinting { get; private set; }
    public bool IsJumping { get; private set; }
    public bool IsInteracting { get; private set; }

    public bool AnyInput { get; private set; }

    private void OnEnable()
    {
        moveAction.action.Enable();
        sprintAction.action.Enable();
        jumpAction.action.Enable();
        interactAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        sprintAction.action.Disable();
        jumpAction.action.Disable();
        interactAction.action.Disable();
    }

    private void Update()
    {
        MoveInput = moveAction.action.ReadValue<Vector2>();

        IsMoving = MoveInput.sqrMagnitude > moveDeadZone * moveDeadZone;

        IsSprinting = sprintAction.action.IsPressed();
        IsJumping = jumpAction.action.IsPressed();
        IsInteracting = interactAction.action.IsPressed();

        AnyInput =
            IsMoving ||
            IsSprinting ||
            IsJumping ||
            IsInteracting;
        if (AnyInput)
        {
            Debug.Log($"Input Detected: Move({MoveInput}), Sprint({IsSprinting}), Jump({IsJumping}), Interact({IsInteracting})");
        }
    }
}