using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class RoundManager : MonoBehaviour
{
    [Header("Zone")]
    [SerializeField]
    private ZoneData zone;

    private StoryManager storyManager;

    private RoundGenerator generator;
    private JudgeManager judgeManager;
    private AnomalyController anomalyController;
    private StatisticsManager statisticsManager;
    public RoundData CurrentRound => currentRound;
    public RoundUI roundUI;
    [SerializeField]
    private CommandObjectController commandObjectController;
    private RoundData currentRound;
    public GameState State { get; private set; }
    [SerializeField]
    private NoteSpawner noteSpawner;
    [SerializeField]
    private ExitController exitController;
    private float elapsedTime;
    private bool isTimerRunning;
    private bool isRoundEnded;
    public void MarkCommandRead()
    {
        if (currentRound == null)
            return;
        if (currentRound.IsCommandRevealed == false)
        {
            commandObjectController.Apply(
                currentRound.Command);
            anomalyController.RefreshRegistries();
            anomalyController.Spawn(
                currentRound.Anomaly);
            State.FlowState =
                GameFlowState.Playing;
            elapsedTime = 0f;
            isTimerRunning = true;
            Debug.Log(
                $"[NOTE] 명령 확인 완료 : {currentRound.Command.DisplayName}");
            if (currentRound.HasAnomaly &&
                currentRound.Anomaly.Timing == AnomalyTiming.OnCommandStart)
            {
                anomalyController.Spawn(
                    currentRound.Anomaly);
            }
        }

        currentRound.IsCommandRevealed = true;
    }

    public bool HasReadCommand()
    {
        if (currentRound == null)
            return false;

        return currentRound.IsCommandRevealed;
    }

    private void PrintRoundInfo()
    {
        Debug.Log(
            $"========== Round {State.CurrentStep + 1} ==========");

        Debug.Log(
            $"Command : {currentRound.Command.DisplayName}");

        if (currentRound.Anomaly != null)
        {
            Debug.Log(
                $"Anomaly : {currentRound.Anomaly.DisplayName}");
        }
        else
        {
            Debug.Log("Anomaly : None");
        }
    }

    public void DebugStartRound(
    EnvironmentData environment,
    CommandData command,
    AnomalyData anomaly)
    {
        currentRound = new RoundData
        {
            Environment = environment,
            Command = command,
            Anomaly = anomaly
        };

        PrintRoundInfo();
    }
    private void UpdateTimer()
    {
        if (!isTimerRunning)
            return;

        if (isRoundEnded)
            return;

        if (currentRound == null)
            return;

        if (State.FlowState != GameFlowState.Playing)
            return;

        elapsedTime += Time.deltaTime;

        roundUI.UpdateTimer(currentRound.Command.TimeLimit - elapsedTime);

        if (elapsedTime >= currentRound.Command.TimeLimit)
        {
            HandleTimeout();
        }
    }
    private void OnRoundFail(
    RoundResult result)
    {
        statisticsManager.RecordCommand(
            currentRound.Command,
            false);

        statisticsManager.RecordAnomaly(
            currentRound.Anomaly,
            false);

        State.FailedCount++;

        Debug.Log(
            $"FAIL : {result.FailType}");
        RestartFromFirstRound();
    }

    public void SpawnNote()
    {
        if (currentRound == null)
            return;

        currentRound.HasNote = true;

        noteSpawner.Spawn();
    }

    public void RemoveNote()
    {
        if (currentRound == null)
            return;

        currentRound.HasNote = false;

        Debug.Log("[NOTE] 쪽지 제거");
    }

    public void HideCommand()
    {
        if (currentRound == null)
            return;

        currentRound.IsCommandRevealed = false;

        Debug.Log("[NOTE] 명령 숨김");
    }

    public void RevealCommand()
    {
        if (currentRound == null)
            return;

        if (!currentRound.HasNote)
        {
            Debug.LogWarning(
                "[NOTE] 읽을 쪽지가 없습니다.");

            return;
        }
        if (!currentRound.IsCommandRevealed)
        {

            Debug.Log(
                $"[NOTE] 최초 확인 : {currentRound.Command.DisplayName}");
        }
        State.FlowState =
            GameFlowState.ReadingNote;

    }
    private void ClearRoundObjectsBeforeExit()
    {
        // 현재 라운드 중 발생한 이상현상 제거
        anomalyController.ClearCurrent();

        // 현재 라운드 명령으로 생성/변경된 오브젝트 복구
        commandObjectController.ClearCurrent();

        // 오브젝트 상태가 바뀌었으니 다시 등록
        anomalyController.RefreshRegistries();

        Debug.Log("[ROUND] 명령 오브젝트 / 이상현상 오브젝트 초기화 완료");
    }
    private void OnRoundSuccess()
    {
        State.SuccessCount++;
        State.CurrentStep++;

        isTimerRunning = false;
        isRoundEnded = true;

        // 핵심:
        // 출구 생성 전에 명령/이상현상 오브젝트 정리
        ClearRoundObjectsBeforeExit();  

        // 현재 CommandData 기준으로 출구 생성 또는 교체
        exitController.ApplyExit(
            currentRound.Command);

        // 방금 생성된 출구를 이상현상 대상으로 등록
        anomalyController.RefreshRegistries();

        // 출구 생성 시점 이상현상이 있다면 적용
        if (currentRound.HasAnomaly &&
            currentRound.Anomaly.Timing == AnomalyTiming.OnExitSpawn)
        {
            anomalyController.Spawn(
                currentRound.Anomaly);
        }

        Debug.Log("[ROUND] 성공. 라운드 오브젝트 정리 후 출구 생성 완료");
    }

    public void SubmitDecision(
    PlayerDecision decision)
    {
        if (!currentRound.IsCommandRevealed)
        {
            Debug.Log(
                "명령을 먼저 확인해야 합니다.");

            return;
        }

        RoundResult result =
            judgeManager.Judge(
                currentRound,
                decision);
        if (!result.IsSuccess &&
            result.FailType == FailType.None)
        {
            Debug.Log("[ROUND] 금지 행동이 아니므로 판정 보류");
            return;
        }
        isRoundEnded = true;
        isTimerRunning = false;
        if (result.IsSuccess)
        {
            OnRoundSuccess();
        }
        else
        {
            OnRoundFail(result);
        }
    }

    public void Submit(PlayerAction action)
    {
        if (!currentRound.IsCommandRevealed)
        {
            Debug.LogWarning(
                "쪽지를 먼저 읽어야 합니다.");

            return;
        }
        PlayerDecision decision = new PlayerDecision
        {
            Action = action,
            ElapsedTime = elapsedTime,
            IsTimeout = false
        };

        Debug.Log("유저행동:"+action.ToString());
        SubmitDecision(decision);
    }
    private void HandleTimeout()
    {
        if (isRoundEnded)
            return;

        isRoundEnded = true;
        isTimerRunning = false;

        if (currentRound.Command.TimeoutResult == TimeoutResult.Success)
        {
            Debug.Log("[SUCCESS] 시간 버티기 성공");

            OnRoundSuccess();
        }
        else
        {
            Debug.Log("[FAIL] 시간 초과");

            RoundResult result = new RoundResult
            {
                IsSuccess = false,
                FailType = FailType.Timeout
            };

            OnRoundFail(result);
        }
    }
    private void Awake()
    {
        generator = new RoundGenerator();

        judgeManager = new JudgeManager();

        anomalyController =
            FindFirstObjectByType<AnomalyController>();
        commandObjectController =
            FindFirstObjectByType<CommandObjectController>();
        statisticsManager =
            FindFirstObjectByType<StatisticsManager>();

        storyManager =
            FindFirstObjectByType<StoryManager>();
        noteSpawner =
            FindFirstObjectByType<NoteSpawner>();
        roundUI = FindFirstObjectByType<RoundUI>();
        exitController =
            FindFirstObjectByType<ExitController>();
        State = new GameState();
    }
    
    public void StartRound()
    {
        anomalyController.ClearCurrent();

        commandObjectController.ClearCurrent();

        exitController.ClearExit();

        anomalyController.RefreshRegistries();

        currentRound =
            generator.Generate(zone);
        currentRound.HasNote = true;
        currentRound.IsCommandRevealed = false;
        elapsedTime = 0f;
        isTimerRunning = false;
        isRoundEnded = false;
        noteSpawner.Spawn();
        roundUI.UpdateRound(State.CurrentStep + 1);
        PrintRoundInfo();
    }

    public void GoToNextRound()
    {
        if (!isRoundEnded)
        {
            Debug.LogWarning("[ROUND] 아직 출구를 사용할 수 없습니다.");
            return;
        }

        Debug.Log("[ROUND] 출구 진입. 다음 라운드 시작");

        StartRound();
    }
    private void RestartFromFirstRound()
    {
        Debug.Log("[ROUND] 틀렸습니다. Round 1부터 다시 시작합니다.");

        anomalyController.ClearCurrent();

        State.CurrentStep = 0;

        StartRound();
    }
    public void StartGame()
    {
        State.CurrentStep = 0;

        StartRound();
    }
    private void Start()
    {
        StartGame();
    }

    private void Update()
    {
        UpdateTimer();
    }
}