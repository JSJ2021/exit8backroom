using UnityEngine;

public class ActionTrigger : MonoBehaviour, IInteractable
{
    [SerializeField]
    private PlayerAction action;
    RoundManager roundManager;
    private void Awake()
    {
        roundManager = FindObjectOfType<RoundManager>();
    }

    public void Interact()
    {
        roundManager.Submit(action);
    }
}