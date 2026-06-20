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

    private RoundData currentRound;
    public GameState State { get; private set; }


    public void RevealCommand()
    {
        currentRound.IsCommandRevealed = true;

        Debug.Log(
            $"명령 : {currentRound.Command.DisplayName}");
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

        State = new GameState();
    }

    public void StartRound()
    {
        currentRound =
            generator.Generate(zone);
        anomalyController.Spawn(
            currentRound.Anomaly);
        currentRound.IsCommandRevealed = false;
        PrintRoundInfo();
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