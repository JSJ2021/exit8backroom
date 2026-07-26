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
    private RoundProgressState roundProgressState =
    RoundProgressState.Playing;
    public RoundProgressState ProgressState =>
    roundProgressState;
    private bool isCommandStartExitSpawned;
    private bool isResolvingRound;
    private bool isExitTransitioning;
    private int CurrentRoundNumber
    {
        get
        {
            return State.CurrentStep + 1;
        }
    }
    [Header("Failure Event")]
    [SerializeField]
    private FailureEventController failureEventController;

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
        if(currentRound.IsCommandRevealed == false)
        {
            currentRound.IsCommandRevealed = true;
            Debug.Log("[COMMAND] MarkCommandRead 호출됨");

            if (currentRound == null)
            {
                Debug.LogError("[COMMAND] currentRound가 null");
                return;
            }

            if (currentRound.Command == null)
            {
                Debug.LogError("[COMMAND] currentRound.Command가 null");
                return;
            }
            Debug.Log(
            $"[COMMAND] 명령 시작" +
            $"\nCommand={currentRound.Command.name}" +
            $"\nExitMode={currentRound.Command.ExitMode}" +
            $"\nRevealed={currentRound.IsCommandRevealed}");

        SpawnCommandStartExitIfNeeded();

        commandObjectController.Apply(
            currentRound.Command, currentRound);

        anomalyController.RefreshRegistries();

        if (currentRound.HasAnomaly &&
            currentRound.Anomaly != null &&
            currentRound.Anomaly.Timing ==
            AnomalyTiming.OnCommandStart)
        {
            anomalyController.Spawn(
                currentRound.Anomaly);
        }

        elapsedTime = 0f;
        isTimerRunning = true;
        isRoundEnded = false;

        roundProgressState =
            RoundProgressState.Playing;

        roundUI.UpdateTimer(
            currentRound.Command.TimeLimit);


        Debug.Log(
            "[COMMAND] SpawnCommandStartExitIfNeeded 호출 직전");

        
        }
    }
    private void SpawnCommandStartExitIfNeeded()
    {
        Debug.Log("[EXIT START] 시작 출구 검사");

        if (currentRound == null)
        {
            Debug.LogError("[EXIT START] currentRound가 null");
            return;
        }

        if (currentRound.Command == null)
        {
            Debug.LogError("[EXIT START] Command가 null");
            return;
        }

        Debug.Log(
            $"[EXIT START] 검사 값" +
            $"\nCommand={currentRound.Command.name}" +
            $"\nExitMode={currentRound.Command.ExitMode}" +
            $"\nRevealed={currentRound.IsCommandRevealed}" +
            $"\nAlreadySpawned={isCommandStartExitSpawned}");

        if (!currentRound.IsCommandRevealed)
        {
            Debug.LogWarning(
                "[EXIT START] 명령이 공개되지 않아 생성하지 않음");

            return;
        }

        if (currentRound.Command.ExitMode !=
            CommandExitMode.OnCommandStart)
        {
            Debug.LogWarning(
                $"[EXIT START] ExitMode가 OnCommandStart가 아님: " +
                $"{currentRound.Command.ExitMode}");

            return;
        }

        if (isCommandStartExitSpawned)
        {
            Debug.LogWarning(
                "[EXIT START] 이미 출구 생성 처리됨");

            return;
        }

        if (exitController == null)
        {
            Debug.LogError(
                "[EXIT START] ExitController가 연결되지 않음");

            return;
        }

        Debug.Log(
            "[EXIT START] ExitController.ApplyExit 호출");

        exitController.ApplyExit(
            currentRound.Command);

        isCommandStartExitSpawned = true;

        anomalyController.RefreshRegistries();

        if (currentRound.HasAnomaly &&
            currentRound.Anomaly != null &&
            currentRound.Anomaly.Timing ==
            AnomalyTiming.OnExitSpawn)
        {
            anomalyController.Spawn(
                currentRound.Anomaly);
        }

        Debug.Log(
            "[EXIT START] 시작 출구 생성 처리 완료");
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

    private bool TryBeginResolution(
    string source)
    {
        if (isResolvingRound)
        {
            Debug.LogWarning(
                $"[ROUND RESOLUTION] 중복 판정 거부. " +
                $"Source={source}");

            return false;
        }

        if (roundProgressState !=
            RoundProgressState.Playing)
        {
            Debug.LogWarning(
                $"[ROUND RESOLUTION] 현재 상태에서는 판정할 수 없습니다. " +
                $"Source={source}, " +
                $"State={roundProgressState}");

            return false;
        }

        isResolvingRound = true;

        Debug.Log(
            $"[ROUND RESOLUTION] 판정 시작. " +
            $"Source={source}, " +
            $"Round={CurrentRoundNumber}");

        return true;
    }
    private void CompleteCommandStartExitSuccess()
    {
        isTimerRunning = false;
        isRoundEnded = true;

        roundProgressState =
            RoundProgressState.Cleared;

        State.SuccessCount++;

        anomalyController.ClearCurrent();
        commandObjectController.ClearCurrent();

        if (activeNoteSpawner != null)
        {
            activeNoteSpawner.Remove();
            activeNoteSpawner = null;
        }


        Debug.Log(
            $"[COMMAND START EXIT SUCCESS] " +
            $"Round={CurrentRoundNumber}, " +
            $"Command={currentRound.Command.name}, " +
            $"State={roundProgressState}");
    }

    private bool AdvanceAfterExit()
    {
        int finalRoundNumber =
            GetFinalRoundNumber();

        if (finalRoundNumber <= 0)
        {
            Debug.LogError(
                "[EXIT] 마지막 라운드를 계산할 수 없습니다.");

            isExitTransitioning = false;
            return false;
        }

        Debug.Log(
            $"[EXIT ADVANCE] " +
            $"Current={CurrentRoundNumber}, " +
            $"Final={finalRoundNumber}");

        if (CurrentRoundNumber >=
            finalRoundNumber)
        {
            StartEnding();
            return true;
        }

        State.CurrentStep++;

        StartRound();

        return true;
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
        string failureReason =
            result != null
                ? result.FailType.ToString()
                : "UnknownJudgeFailure";

        StartFailureSequence(
            failureReason);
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
        isTimerRunning = false;
        isRoundEnded = true;

        roundProgressState =
            RoundProgressState.Cleared;

        State.SuccessCount++;

        anomalyController.ClearCurrent();
        commandObjectController.ClearCurrent();

        activeNoteSpawner?.Remove();
            

        if (!isCommandStartExitSpawned)
        {

            anomalyController.RefreshRegistries();

            if (currentRound.HasAnomaly &&
                currentRound.Anomaly != null &&
                currentRound.Anomaly.Timing ==
                AnomalyTiming.OnExitSpawn)
            {
                anomalyController.Spawn(
                    currentRound.Anomaly);
            }
            exitController.ApplyExit(
                currentRound.Command);
        }

        Debug.Log(
            $"[ROUND SUCCESS] " +
            $"Round={CurrentRoundNumber}, " +
            $"State={roundProgressState}");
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
        Debug.Log("[SubmitDecision]"+result.IsSuccess+"," + result.FailType);
        if (!result.IsSuccess &&
            result.FailType == FailType.None)
        {
            Debug.Log("[ROUND] 금지 행동이 아니므로 판정 보류");
            return;
        }
        HandleJudgeResult(result);
    }
    private void HandleJudgeResult(
    RoundResult result)
    {
        if (result == null)
        {
            Debug.LogError(
                "[JUDGE] 판정 결과가 null입니다.");

            return;
        }

        if (currentRound == null ||
            currentRound.Command == null)
        {
            Debug.LogError(
                "[JUDGE] 현재 라운드 또는 커맨드가 없습니다.");

            return;
        }

        if (roundProgressState !=
            RoundProgressState.Playing)
        {
            Debug.LogWarning(
                $"[JUDGE] Playing 상태가 아니므로 판정을 무시합니다. " +
                $"State={roundProgressState}");

            return;
        }

        bool isCommandStartExit =
            currentRound.Command.ExitMode ==
            CommandExitMode.OnCommandStart;

        /*
         * 판정 성공
         */
        if (result.IsSuccess) // 성공
        {
            /*
             * 시작 출구 커맨드는 판정 성공만으로 끝나지 않는다.
             * 실제 출구에 들어가야 성공이다.
             */
            //if (isCommandStartExit)
            //{
            //    Debug.Log(
            //        "[JUDGE] OnCommandStart 커맨드의 성공 판정을 " +
            //        "보류합니다. 출구 진입을 기다립니다.");

            //    return;
            //}

            if (!TryBeginResolution(
                    "JudgeSuccess"))
            {
                return;
            }

            OnRoundSuccess();
            return;
        }

        /*
         * 성공도 실패도 아닌 대기 결과
         *
         * AvoidAction 커맨드 등에서는 정상 행동이 들어와도
         * 아직 라운드를 끝내지 않는 결과가 나올 수 있다.
         */
        if (result.FailType ==
            FailType.None)
        {
            return;
        }

        /*
         * 잘못된 행동은 일반 커맨드와 시작 출구 커맨드
         * 모두 즉시 실패한다.
         */
        if (!TryBeginResolution(
                $"JudgeFail:{result.FailType}"))
        {
            return;
        }

        OnRoundFail(result); // 실패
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
    private void HandleTimeout() // 시간 초과 처리
    {
        if (!isTimerRunning)
            return;

        if (roundProgressState !=
            RoundProgressState.Playing)
        {
            return;
        }

        if (currentRound == null ||
            currentRound.Command == null)
        {
            Debug.LogError(
                "[TIMEOUT] 현재 라운드 또는 커맨드가 없습니다.");

            return;
        }

        /*
         * 시간 초과가 감지되는 즉시 타이머를 정지한다.
         * 여러 프레임에서 반복 호출되는 것을 방지한다.
         */
        isTimerRunning = false;

        if (!TryBeginResolution(
                "Timeout"))
        {
            return;
        }

        /*
         * 시작 출구 커맨드는 제한 시간 안에
         * 출구로 나가지 못하면 무조건 실패한다.
         */
        Debug.Log(
            $"[TIMEOUT] " +
            $"Round={CurrentRoundNumber}, " +
            $"Command={currentRound.Command.name}, " +
            $"ExitMode={currentRound.Command.ExitMode}");
        if (currentRound.Command.ExitMode ==
            CommandExitMode.OnCommandStart)
        {
            OnCommandStartExitTimeout();
            return;
        }

        /*
         * 일반 커맨드는 기존 TimeoutResult 규칙을 유지한다.
         */
        HandleNormalCommandTimeout();
    }
    private void HandleNormalCommandTimeout()
    {
        if (currentRound.Command.TimeoutResult ==
            TimeoutResult.Success)
        {
            OnRoundSuccess();
            return;
        }

        OnNormalCommandTimeoutFail();
    }
    private void OnNormalCommandTimeoutFail()
    {
        StartFailureSequence(
            "NormalCommandTimeout");
    }
    private void OnCommandStartExitTimeout()
    {
        StartFailureSequence(
            "CommandStartExitTimeout");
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
        failureEventController = FindFirstObjectByType<FailureEventController>();   
    }

    private void StartRound()
    {
        isResolvingRound = false;
        isExitTransitioning = false;
        isCommandStartExitSpawned = false;

        roundProgressState =
            RoundProgressState.Playing;
        Debug.Log(
            $"[ROUND] Round {CurrentRoundNumber} 시작");
        isCommandStartExitSpawned = false;
        anomalyController.ClearCurrent();
        commandObjectController.ClearCurrent();
        exitController.ClearExit();

        if (activeNoteSpawner != null)
        {
            activeNoteSpawner.Remove();
            activeNoteSpawner = null;
        }

        currentZoneBinding =
            GetBindingForRound(
                CurrentRoundNumber);

        if (currentZoneBinding == null)
            return;

        currentRound =
           generator.Generate(
                currentZoneBinding.Zone);

        if (currentRound == null)
        {
            Debug.LogError(
                "[ROUND] 라운드 생성 실패");

            return;
        }

        currentRound.HasNote = true;
        currentRound.IsCommandRevealed = false;

        elapsedTime = 0f;
        isTimerRunning = false;
        isRoundEnded = false;

        // 중요
        roundProgressState =
            RoundProgressState.Playing;

        activeNoteSpawner =
            currentZoneBinding.NoteSpawner;

        if (activeNoteSpawner == null)
        {
            Debug.LogError(
                "[ROUND] NoteSpawner가 없습니다.");

            return;
        }

        activeNoteSpawner.Spawn();

        roundUI.UpdateRound(
            CurrentRoundNumber);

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
    public bool TryUseExit()
    {
        if (State.FlowState ==
            GameFlowState.FailureEvent ||
        roundProgressState ==
            RoundProgressState.Failed)
        {
            Debug.LogWarning(
                "[EXIT] 실패 연출 중에는 출구를 사용할 수 없습니다.");

            return false;
        }
        if (currentRound == null ||
            currentRound.Command == null)
        {
            Debug.LogError(
                "[EXIT] 현재 라운드 또는 커맨드가 없습니다.");

            return false;
        }

        if (isExitTransitioning)
        {
            Debug.LogWarning(
                "[EXIT] 이미 출구 이동을 처리하고 있습니다.");

            return false;
        }

        CommandData command =
            currentRound.Command;

        bool canUseExit =
            RoundExitRule.CanUseExit(
                roundProgressState,
                command.ExitMode,
                currentRound.IsCommandRevealed);

        Debug.Log(
            $"[EXIT CHECK] " +
            $"Round={CurrentRoundNumber}, " +
            $"State={roundProgressState}, " +
            $"ExitMode={command.ExitMode}, " +
            $"Revealed={currentRound.IsCommandRevealed}, " +
            $"Allowed={canUseExit}");

        if (!canUseExit)
        {
            Debug.LogWarning(
                $"[EXIT] 출구 사용 거부. " +
                $"현재 상태: {roundProgressState}, " +
                $"출구 모드: {command.ExitMode}");

            return false;
        }

        /*
         * OnCommandStart 커맨드는 아직 Playing 상태다.
         * 출구 진입 자체로 성공을 확정한다.
         */
        if (roundProgressState ==
            RoundProgressState.Playing)
        {
            if (command.ExitMode !=
                CommandExitMode.OnCommandStart)
            {
                Debug.LogError(
                    "[EXIT] Playing 상태에서 허용되지 않은 출구입니다.");

                return false;
            }

            if (!TryBeginResolution(
                    "CommandStartExit"))
            {
                return false;
            }

            CompleteCommandStartExitSuccess();
        }

        /*
         * 일반 커맨드는 이 시점에 이미 Cleared 상태다.
         */
        if (roundProgressState !=
            RoundProgressState.Cleared)
        {
            Debug.LogWarning(
                $"[EXIT] 성공 상태가 아니므로 이동을 중단합니다. " +
                $"State={roundProgressState}");

            return false;
        }

        isExitTransitioning = true;

        bool advanced =
            AdvanceAfterExit();

        if (!advanced)
        {
            isExitTransitioning = false;
            return false;
        }

        return true;
    }
    public void GoToNextRound()
    {
        TryUseExit();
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
        if (!isTimerRunning)
            return;

        if (roundProgressState !=
            RoundProgressState.Playing)
        {
            return;
        }

        if (currentRound == null ||
            currentRound.Command == null)
        {
            return;
        }

        elapsedTime += Time.deltaTime;

        float remainingTime =
            currentRound.Command.TimeLimit -
            elapsedTime;

        remainingTime =
            Mathf.Max(0f, remainingTime);

        roundUI.UpdateTimer(
            remainingTime);

        if (remainingTime <= 0f)
        {
            HandleTimeout();
        }
    }

    private void StartFailureSequence( // 실패 루틴
    string failureReason)
    {
        if (State.FlowState ==
                GameFlowState.FailureEvent ||
            failureEventController != null &&
            failureEventController.IsPlaying)
        {
            Debug.LogWarning(
                "[FAILURE] 실패 이벤트가 이미 진행 중입니다.");

            return;
        }

        isTimerRunning = false;
        isRoundEnded = true;
        isExitTransitioning = false;

        roundProgressState =
            RoundProgressState.Failed;

        State.FlowState =
            GameFlowState.FailureEvent;

        State.FailedCount++;

        Debug.LogWarning(
            $"[FAILURE] 실패 확정" +
            $"\nRound={CurrentRoundNumber}" +
            $"\nReason={failureReason}");

        exitController.ClearExit();
        anomalyController.ClearCurrent();
        commandObjectController.ClearCurrent();

        if (activeNoteSpawner != null)
        {
            activeNoteSpawner.Remove();
            activeNoteSpawner = null;
        }

        if (failureEventController == null)
        {
            Debug.LogError(
                "[FAILURE] FailureEventController가 없습니다. " +
                "실패 이벤트 없이 재시작합니다.");

            RestartAfterFailureEvent();
            return;
        }

        bool started =
            failureEventController.TryPlay(
                RestartAfterFailureEvent);

        if (!started)
        {
            Debug.LogError(
                "[FAILURE] 실패 이벤트 시작 실패. " +
                "즉시 재시작합니다.");

            RestartAfterFailureEvent();
        }
    }
    private void RestartAfterFailureEvent()
    {
        Debug.Log(
            "[FAILURE] 실패 이벤트 완료. " +
            "첫 라운드로 복귀합니다.");

        State.CurrentStep = 0;
        State.SuccessCount = 0;

        State.FlowState =
            GameFlowState.Playing;

        isTimerRunning = false;
        isRoundEnded = false;
        isResolvingRound = false;
        isExitTransitioning = false;
        isCommandStartExitSpawned = false;

        roundProgressState =
            RoundProgressState.Playing;

        StartRound();
    }

}