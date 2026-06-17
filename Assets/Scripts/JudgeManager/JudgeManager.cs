using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JudgeManager
{
    private RoundResult JudgeNormal(RoundData round, PlayerDecision decision)
    {
        RoundResult result = new();

        if (decision.Action
            != (PlayerAction)round.Command.CorrectAction) // 다른행동했을때
        {
            result.IsSuccess = false;
            result.FailType = FailType.WrongCommand;

            return result;
        }

        result.IsSuccess = true;
        result.FailType = FailType.None;

        return result;
    }


    private RoundResult JudgeAnomaly(RoundData round, PlayerDecision decision)
    {
        RoundResult result = new();
        if (round.HasAnomaly)
        {
            if (decision.Action
               != round.Anomaly.CorrectAction)
            {
                result.IsSuccess = false;
                result.FailType = FailType.WrongAction;
            }
        }

        result.IsSuccess = true;
        result.FailType = FailType.None;

        return result;
    }
    public RoundResult Judge(
        RoundData round,
        PlayerDecision decision)
    {
        RoundResult result = new();

        if (decision.ElapsedTime >
            round.Command.TimeLimit) // 시간초과
        {
            result.IsSuccess = false;
            result.FailType = FailType.Timeout;

            return result;
        }

        if (round.HasAnomaly) //이상현상존재시
        {
            return JudgeAnomaly(
                round,
                decision);
        }

        return JudgeNormal( // 이상현장 없을시
            round,
            decision);
    }
}