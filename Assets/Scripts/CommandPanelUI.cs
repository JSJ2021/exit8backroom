using TMPro;
using UnityEngine;

public class CommandPanelUI : MonoBehaviour
{
    [SerializeField]
    private GameObject root;

    [SerializeField]
    private TMP_Text commandText;

    private RoundManager roundManager;
    private StarterAssets.StarterAssetsInputs PlayerInputs;
    private void Awake()
    {
        roundManager =
            FindFirstObjectByType<RoundManager>();
        PlayerInputs = FindAnyObjectByType<StarterAssets.StarterAssetsInputs>();
    }

    private void Start()
    {
        root.SetActive(false);
    }

    public bool IsOpen => root.activeSelf;

    public void Show(CommandData command)
    {
        PlayerInputs.cursorInputForLook = false;
        PlayerInputs.cursorLocked = false;
        Debug.Log("인풋 상황\ncursorInputForLook :" + PlayerInputs.cursorInputForLook + "\n" + "cursorLocked :" + PlayerInputs.cursorLocked);
        root.SetActive(true);

        commandText.text =
            command.DisplayName;
    }

    public void Hide()
    {
        PlayerInputs.cursorInputForLook = true;
        PlayerInputs.cursorLocked = true;
        Debug.Log("인풋 상황\ncursorInputForLook :" + PlayerInputs.cursorInputForLook + "\n" + "cursorLocked :" + PlayerInputs.cursorLocked);
        root.SetActive(false);
    }

    public void OnConfirmButton()
    {
        roundManager.MarkCommandRead();

        Hide();
    }

    private void Update()
    {
        if (!root.activeSelf)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OnConfirmButton();
        }
    }
}