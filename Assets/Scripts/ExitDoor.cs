using UnityEngine;

public class ExitDoor : MonoBehaviour, IInteractable
{
    [SerializeField]
    private bool canUse = true;

    [SerializeField]
    private bool disableAfterUse = true;

    RoundManager roundManager;

    private void Awake()
    {
        roundManager = FindAnyObjectByType<RoundManager>();
    }

    public void Interact()
    {
        if (!canUse)
            return;

        if (roundManager == null)
        {
            Debug.LogError("[EXIT DOOR] RoundManager.Instance is null");
            return;
        }

        Debug.Log("[EXIT DOOR] 출구문 상호작용");

        canUse = false;

        roundManager.GoToNextRound();

        if (disableAfterUse)
        {
            gameObject.SetActive(false);
        }
    }

    public void SetCanUse(
        bool value)
    {
        canUse = value;
    }
}