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
    private ExitController exitController;
    private float elapsedTime;
    private bool isTimerRunning;
    private bool isRoundEnded;
    [Header("Zone Settings")]
    [SerializeField]
    private List<ZoneRoundBinding> zoneBindings = new();

    private ZoneRoundBinding currentZoneBinding;
    private NoteSpawner activeNoteSpawner;
    [SerializeField]
    private EndingController endingController;
    private int CurrentRoundNumber
    {
        get
        {
            return State.CurrentStep + 1;
        }
    }
    private ZoneRoundBinding GetBindingForRound(
    int roundNumber)
    {
        ZoneRoundBinding foundBinding = null;

        foreach (ZoneRoundBinding binding in zoneBindings)
        {
            if (binding == null ||
                binding.Zone == null)
            {
                continue;
            }

            if (!binding.Zone.ContainsRound(
                roundNumber))
            {
                continue;
            }

            // 동일한 라운드에 Zone이 두 개 이상 겹치는 경우
            if (foundBinding != null)
            {
                Debug.LogError(
                    $"[ZONE] Round {roundNumber}의 범위가 겹칩니다. " +
                    $"{foundBinding.Zone.name}, {binding.Zone.name}");

                return null;
            }

            foundBinding = binding;
        }

        if (foundBinding == null)
        {
            Debug.LogError(
                $"[ZONE] Round {roundNumber}에 해당하는 Zone이 없습니다.");

            return null;
        }

        if (foundBinding.NoteSpawner == null)
        {
            Debug.LogError(
                $"[ZONE] {foundBinding.Zone.name}에 " +
                "NoteSpawner가 연결되지 않았습니다.");

            return null;
        }

        return foundBinding;
    }

    [ContextMenu("Test Current Zone")]
    private void TestCurrentZone()
    {
        int roundNumber =
            CurrentRoundNumber;

        ZoneRoundBinding binding =
            GetBindingForRound(roundNumber);

        if (binding == null)
            return;

        Debug.Log(
            $"[ZONE TEST] Round {roundNumber}" +
            $"\nZone: {binding.Zone.name}" +
            $"\nNoteSpawner: {binding.NoteSpawner.name}");
    }
    private int GetFinalRoundNumber()
    {
        int finalRoundNumber = 0;

        foreach (ZoneRoundBinding binding in zoneBindings)
        {
            if (binding == null ||
                binding.Zone == null)
            {
                continue;
            }

            finalRoundNumber =
                Mathf.Max(
                    finalRoundNumber,
                    binding.Zone.EndStep);
        }

        return finalRoundNumber;
    }
    public void MarkCommandRead()
    {
        if (currentRound == null)
            return;
        if (currentRound.IsCommandRevealed == false)
        {
            commandObjectController.Apply(
                currentRound.Command,CurrentRound);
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

        activeNoteSpawner?.Remove();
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

        isTimerRunning = false;
        isRoundEnded = true;

        // 출구 생성 전에 기존 명령/이상현상 정리
        anomalyController.ClearCurrent();
        commandObjectController.ClearCurrent();

        activeNoteSpawner?.Remove();

        exitController.ApplyExit(
            currentRound.Command);

        // 새로 생성된 출구를 이상현상 대상으로 다시 등록
        anomalyController.RefreshRegistries();

        if (currentRound.HasAnomaly &&
            currentRound.Anomaly.Timing ==
            AnomalyTiming.OnExitSpawn)
        {
            anomalyController.Spawn(
                currentRound.Anomaly);
        }

        Debug.Log(
            $"[ROUND] Round {CurrentRoundNumber} 성공. 출구 생성");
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
        Debug.Log(
        $"[TRACE] Submit 호출 / Action={action} / Step={State.CurrentStep}");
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
        roundUI = FindFirstObjectByType<RoundUI>();
        exitController =
            FindFirstObjectByType<ExitController>();
        State = new GameState();
    }

    private void StartRound()
    {
        Debug.Log(
            $"[ROUND] Round {CurrentRoundNumber} 시작");

        // 이전 라운드 오브젝트 정리
        anomalyController.ClearCurrent();
        commandObjectController.ClearCurrent();
        exitController.ClearExit();

        // 이전 Zone에서 생성된 노트 제거
        if (activeNoteSpawner != null)
        {
            activeNoteSpawner.Remove();
            activeNoteSpawner = null;
        }

        // 현재 라운드에 해당하는 Zone 검색
        currentZoneBinding =
            GetBindingForRound(
                CurrentRoundNumber);

        if (currentZoneBinding == null)
        {
            Debug.LogError(
                $"[ROUND] Round {CurrentRoundNumber}의 " +
                "Zone을 찾지 못해 라운드를 시작할 수 없습니다.");

            return;
        }

        // 선택된 ZoneData로 기존 방식의 라운드 생성
        currentRound =
            generator.Generate(
                currentZoneBinding.Zone);

        if (currentRound == null)
        {
            Debug.LogError(
                $"[ROUND] {currentZoneBinding.Zone.name}에서 " +
                "라운드 생성에 실패했습니다.");

            return;
        }

        // 라운드 초기 상태
        currentRound.HasNote = true;
        currentRound.IsCommandRevealed = false;

        elapsedTime = 0f;
        isTimerRunning = false;
        isRoundEnded = false;

        // 해당 Zone의 NoteSpawner 선택
        activeNoteSpawner =
            currentZoneBinding.NoteSpawner;

        if (activeNoteSpawner == null)
        {
            Debug.LogError(
                $"[ROUND] {currentZoneBinding.Zone.name}에 " +
                "NoteSpawner가 없습니다.");

            return;
        }

        activeNoteSpawner.Spawn();

        roundUI.UpdateRound(
            CurrentRoundNumber);

        Debug.Log(
            $"[ROUND] Zone : {currentZoneBinding.Zone.name}" +
            $"\nNoteSpawner : {activeNoteSpawner.name}" +
            $"\nCommand : {currentRound.Command?.DisplayName}" +
            $"\nAnomaly : {currentRound.Anomaly?.DisplayName ?? "없음"}");

        PrintRoundInfo();
    }

    public void SkipRound()
    {
        
        State.SuccessCount++;
        State.CurrentStep++;

        isTimerRunning = false;
        isRoundEnded = true;

        // 핵심:
        // 출구 생성 전에 명령/이상현상 오브젝트 정리
        ClearRoundObjectsBeforeExit();

        Debug.Log("[ROUND] 출구 진입. 다음 라운드 시작");

        StartRound();
    }

    public void GoToNextRound()
    {
        if (!isRoundEnded)
        {
            Debug.LogWarning(
                "[ROUND] 라운드가 끝나기 전에는 출구를 사용할 수 없습니다.");

            return;
        }

        int finalRoundNumber =
            GetFinalRoundNumber();

        if (finalRoundNumber <= 0)
        {
            Debug.LogError(
                "[ROUND] 마지막 라운드를 계산할 수 없습니다.");

            return;
        }

        Debug.Log(
            $"[ROUND] 출구 사용. " +
            $"현재 라운드: {CurrentRoundNumber}, " +
            $"마지막 라운드: {finalRoundNumber}");

        // 현재 라운드가 마지막이면 엔딩
        if (CurrentRoundNumber >= finalRoundNumber)
        {
            StartEnding();
            return;
        }

        // 마지막 라운드가 아니라면 다음 라운드
        State.CurrentStep++;

        StartRound();
    }

    private void StartEnding()
    {
        Debug.Log("[ROUND] 마지막 출구 진입. 엔딩 시작");

        isTimerRunning = false;
        isRoundEnded = true;

        anomalyController.ClearCurrent();
        commandObjectController.ClearCurrent();
        exitController.ClearExit();

        if (activeNoteSpawner != null)
        {
            activeNoteSpawner.Remove();
            activeNoteSpawner = null;
        }

        State.FlowState =
            GameFlowState.Ending;

        if (endingController == null)
        {
            Debug.LogError(
                "[ROUND] EndingController가 연결되지 않았습니다.");

            return;
        }

        endingController.PlayEnding();
    }

    private void RestartFromFirstRound()
    {
        isTimerRunning = false;
        isRoundEnded = true;

        anomalyController.ClearCurrent();
        commandObjectController.ClearCurrent();
        exitController.ClearExit();

        activeNoteSpawner?.Remove();
        activeNoteSpawner = null;

        State.CurrentStep = 0;
        State.SuccessCount = 0;
        State.FlowState = GameFlowState.Playing;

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