using UnityEngine;

public class ExitDoor : MonoBehaviour, IInteractable
{
    [SerializeField]
    private bool canUse = true;

    [SerializeField]
    private bool disableAfterUse = true;

    [SerializeField]
    private bool Open = false;
    public string Id = "Wall";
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
        if (Open)
        {
            OpenWall();
        }
        if (disableAfterUse)
        {
            gameObject.SetActive(false);
        }
    }

    private void OpenWall()
    {
        WallController[] objects = FindObjectsByType<WallController>(FindObjectsSortMode.None);

        foreach (WallController obj in objects)
        {
            // 찾은 오브젝트 또는 컴포넌트 활용
            if(obj.wallTag == Id)
            {
                obj.SetWallActive(false);
                return;
            }
        }
    }

    public void SetCanUse(
        bool value)
    {
        canUse = value;
    }
}