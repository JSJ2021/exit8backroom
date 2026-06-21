using UnityEngine;

public class NoteObject :
    MonoBehaviour,
    IInteractable
{
    private RoundManager roundManager;
    private CommandPanelUI commandPanel;

    private void Awake()
    {
        roundManager =
            FindFirstObjectByType<RoundManager>();

        commandPanel =
            FindFirstObjectByType<CommandPanelUI>();
    }

    public void Interact()
    {
        Debug.Log("상용작용됨");
        if (roundManager == null)
            return;
        Debug.Log("라운드 매니져존재");
        if (commandPanel == null)
        {
            Debug.Log(commandPanel);
            return;
        }
        Debug.Log("패널과 라운드 매니져존재");
        commandPanel.Show(
            roundManager.CurrentRound.Command);
        roundManager.CurrentRound.IsCommandRevealed = true;
    }
}