using System.Collections;
using System.Collections.Generic;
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


    private RoundData currentRound;
    public GameState State { get; private set; }
    [SerializeField]
    private NoteSpawner noteSpawner;
    public void MarkCommandRead()
    {
        if (currentRound == null)
            return;

        currentRound.IsCommandRevealed = true;

        Debug.Log(
            $"[NOTE] 명령 확인 완료 : {currentRound.Command.DisplayName}");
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
            currentRound.IsCommandRevealed = true;

            Debug.Log(
                $"[NOTE] 최초 확인 : {currentRound.Command.DisplayName}");
        }
        State.FlowState =
            GameFlowState.ReadingNote;

    }

    private void OnRoundSuccess()
    {
        statisticsManager.RecordCommand(
            currentRound.Command,
            true);

        statisticsManager.RecordAnomaly(
            currentRound.Anomaly,
            true);

        storyManager.CheckEvents(
                State);

        State.SuccessCount++;

        State.CurrentStep++;

        Debug.Log("SUCCESS");

        StartRound();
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

        if (result.IsSuccess)
        {
            OnRoundSuccess();
        }
        else
        {
            OnRoundFail(result);
        }
    }

    private void Submit(PlayerAction action)
    {
        if (!currentRound.IsCommandRevealed)
        {
            Debug.LogWarning(
                "쪽지를 먼저 읽어야 합니다.");

            return;
        }
        PlayerDecision decision =
            new PlayerDecision
            {
                Action = action,
                ElapsedTime = 1f
            };
        Debug.Log("유저행동:"+action.ToString());
        SubmitDecision(decision);
    }

    private void Awake()
    {
        generator = new RoundGenerator();

        judgeManager = new JudgeManager();

        anomalyController =
            FindFirstObjectByType<AnomalyController>();
        statisticsManager =
            FindFirstObjectByType<StatisticsManager>();

        storyManager =
            FindFirstObjectByType<StoryManager>();
        noteSpawner =
            FindFirstObjectByType<NoteSpawner>();

        State = new GameState();
    }
    
    public void StartRound()
    {
        currentRound =
            generator.Generate(zone); //
        anomalyController.Spawn(
            currentRound.Anomaly); //이상현상
        currentRound.HasNote = true;
        currentRound.IsCommandRevealed = false;
        noteSpawner.Spawn();
        PrintRoundInfo();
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
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Debug.Log("1번 입력");
            Submit(PlayerAction.Interact);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            Submit(PlayerAction.Observe);
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            Submit(PlayerAction.MoveBack);
        }

        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            Submit(PlayerAction.Escape);
        }
    }
}