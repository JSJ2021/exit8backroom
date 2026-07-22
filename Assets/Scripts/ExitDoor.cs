using UnityEngine;

public class ExitDoor :
    MonoBehaviour,
    IInteractable
{
    [SerializeField]
    private bool canUse = true;
    RoundManager roundManager;
    public string wallTag = "Wall";
    public WallController Controller;
    [SerializeField]
    private bool findController;
    private void Awake()
    {
        roundManager = FindAnyObjectByType<RoundManager>();
        var targetObjects =
            FindObjectsByType<WallController>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
        if(findController)
        {
            foreach (var targetObject in targetObjects)
            {
                if(targetObject.wallTag == wallTag)
                {
                    Controller = targetObject;
                    break;
                }
            }
            if (Controller == null)
            {
                Debug.LogWarning("ExitDoor안에 있는 벽 컨트롤러가 안보입니다.");
            }
        }
    }
    public void Interact()
    {
        Debug.Log(
            $"[EXIT DOOR] 상호작용 요청: {name}");

        if (!canUse)
        {
            Debug.LogWarning(
                $"[EXIT DOOR] 이미 사용 처리된 출구입니다: {name}");

            return;
        }

        if (roundManager == null)
        {
            Debug.LogError(
                "[EXIT DOOR] RoundManager.Instance가 없습니다.");

            return;
        }

        bool accepted =
            roundManager.TryUseExit();

        /*
         * 라운드 이동이 거부된 경우에는 문을 잠그지 않는다.
         *
         * 예:
         * - 일반 커맨드가 아직 Playing 상태
         * - 노트를 읽기 전
         * - 실패가 먼저 확정됨
         * - 다른 출구 이동이 이미 처리 중
         */
        if (!accepted)
        {
            Debug.LogWarning(
                $"[EXIT DOOR] 라운드 이동 요청 거부: {name}");

            return;
        }

        // 실제 성공 또는 엔딩 진행이 승인된 뒤에만 잠금
        canUse = false;

        Debug.Log(
            $"[EXIT DOOR] 출구 사용 승인: {name}");
        if (null != Controller)
        {
            Controller.SetWallActive(false);
        }
        else
        {
            Debug.LogWarning(
                $"[EXIT DOOR] 연결된 WallController가 없습니다: {wallTag}");
        }
    }

    public void ResetExit()
    {
        canUse = true;

        Debug.Log(
            $"[EXIT DOOR] 사용 상태 초기화: {name}");
    }
}
