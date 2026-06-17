using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class RoundManager : MonoBehaviour
{
    [SerializeField]
    private ZoneData zone;

    private RoundGenerator generator;

    private RoundData currentRound;
    private JudgeManager judgeManager =
    new JudgeManager();
    private void Test(
    PlayerAction action)
    {
        PlayerDecision decision =
            new PlayerDecision
            {
                Action = action,
                ElapsedTime = 1f
            };

        RoundResult result =
            judgeManager.Judge(
                currentRound,
                decision);
        Debug.Log(
    $"Player Action : {action}");
        Debug.Log(
            $"Result : {result.IsSuccess}");

        Debug.Log(
            $"FailType : {result.FailType}");
    }

    private void Awake()
    {
        generator = new RoundGenerator();
    }

    public void StartRound()
    {
        currentRound =
            generator.Generate(zone);

        Debug.Log(
            $"Command : {currentRound.Command.DisplayName}");

        if (currentRound.Anomaly != null)
        {
            Debug.Log(
                $"Anomaly : {currentRound.Anomaly.DisplayName}");
        }
        else
        {
            Debug.Log(
                "Anomaly : None");
        }
        Debug.Log(
    $"Command : {currentRound.Command.DisplayName}");

        Debug.Log(
            $"Correct Action : {currentRound.Command.CorrectAction}");
    }

    private void Start()
    {
        StartRound();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Test(PlayerAction.Interact);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            Test(PlayerAction.Observe);
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            Test(PlayerAction.MoveBack);
        }
    }
}