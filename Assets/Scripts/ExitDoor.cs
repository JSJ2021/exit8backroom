using UnityEngine;

public class ExitDoor : MonoBehaviour, IInteractable
{
    private bool canUse = true;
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
            Debug.LogError(
                "[EXIT DOOR] RoundManager.Instance가 없습니다.");

            return;
        }

        canUse = false;

        roundManager.GoToNextRound();
    }
}