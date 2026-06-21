using TMPro;
using UnityEngine;

public class CommandPanelUI : MonoBehaviour
{
    [SerializeField]
    private GameObject root;

    [SerializeField]
    private TMP_Text commandText;

    private RoundManager roundManager;

    private void Awake()
    {
        roundManager =
            FindFirstObjectByType<RoundManager>();
    }

    private void Start()
    {
        root.SetActive(false);
    }

    public bool IsOpen => root.activeSelf;

    public void Show(CommandData command)
    {
        root.SetActive(true);

        commandText.text =
            command.DisplayName;
    }

    public void Hide()
    {
        root.SetActive(false);
    }

    public void OnConfirmButton()
    {
        roundManager.MarkCommandRead();

        Hide();
    }
}