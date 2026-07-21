using UnityEngine;

public enum BeepSignalType
{
    RealBeep,
    FakeBeep,
    MonsterAnomalyBeep
}

public class BeepCommandDetector : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private RoundManager roundManager;

    [Header("Movement Check")]
    [SerializeField] private float moveThreshold = 0.02f;

    [Header("Real Beep Rule")]
    [SerializeField] private float stopDeadline = 0.4f;

    [Header("Fake Beep Rule")]
    [SerializeField] private float fakeStopFailTime = 0.5f;

    [Header("Monster Anomaly Rule")]
    [SerializeField] private float monsterStopFailTime = 0.5f;

    private BeepSignalType currentSignalType;

    private bool isChecking;
    private bool hasSubmitted;

    private float signalTimer;
    private float signalDuration;
    private float stoppedTimer;

    private Vector3 lastPlayerPosition;


    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        roundManager = FindObjectOfType<RoundManager>();
        if (player == null)
        {
            Debug.LogError("Player Transform을 찾을 수 없습니다. Player 태그가 올바르게 설정되었는지 확인하세요.");
        }
    }

    private void Update()
    {
        if (!isChecking || hasSubmitted)
            return;

        signalTimer += Time.deltaTime;

        bool isMoving = IsPlayerMoving();

        switch (currentSignalType)
        {
            case BeepSignalType.RealBeep:
                CheckRealBeep(isMoving);
                break;

            case BeepSignalType.FakeBeep:
                CheckFakeBeep(isMoving);
                break;

            case BeepSignalType.MonsterAnomalyBeep:
                CheckMonsterAnomaly(isMoving);
                break;
        }

        if (signalTimer >= signalDuration && !hasSubmitted)
        {
            SubmitResultOnSignalEnd(isMoving);
        }

        lastPlayerPosition = player.position;
    }

    public void StartBeepCheck(BeepSignalType signalType, float duration)
    {
        currentSignalType = signalType;
        signalDuration = duration;

        signalTimer = 0f;
        stoppedTimer = 0f;

        isChecking = true;
        hasSubmitted = false;

        lastPlayerPosition = player.position;

        Debug.Log($"삐 소리 판정 시작: {signalType}");
    }

    private bool IsPlayerMoving()
    {
        float movedDistance = Vector3.Distance(
            player.position,
            lastPlayerPosition
        );

        return movedDistance > moveThreshold;
    }

    private void CheckRealBeep(bool isMoving)
    {
        if (signalTimer <= stopDeadline)
            return;

        if (isMoving)
        {
            Submit(PlayerAction.MovedDuringRealBeep);
        }
    }

    private void CheckFakeBeep(bool isMoving)
    {
        if (isMoving)
        {
            stoppedTimer = 0f;
            return;
        }

        stoppedTimer += Time.deltaTime;

        if (stoppedTimer >= fakeStopFailTime)
        {
            Submit(PlayerAction.StoppedDuringFakeBeep);
        }
    }

    private void CheckMonsterAnomaly(bool isMoving)
    {
        if (isMoving)
        {
            stoppedTimer = 0f;
            return;
        }

        stoppedTimer += Time.deltaTime;

        if (stoppedTimer >= monsterStopFailTime)
        {
            Submit(PlayerAction.StoppedDuringMonsterAnomaly);
        }
    }

    private void SubmitResultOnSignalEnd(bool isMoving)
    {
        switch (currentSignalType)
        {
            case BeepSignalType.RealBeep:
                Submit(PlayerAction.StoppedDuringRealBeep);
                break;

            case BeepSignalType.FakeBeep:
                Submit(PlayerAction.IgnoredFakeBeep);
                break;

            case BeepSignalType.MonsterAnomalyBeep:
                Submit(PlayerAction.EscapedDuringMonsterAnomaly);
                break;
        }
    }

    private void Submit(PlayerAction actionType)
    {
        if (hasSubmitted)
            return;

        hasSubmitted = true;
        isChecking = false;

        roundManager.Submit(actionType);
    }
}