using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JudgeManager
{
    private RoundResult JudgeNormal(RoundData round, PlayerDecision decision)
    {
        RoundResult result = new();

        if (decision.Action
            != round.Command.CorrectAction) // 다른행동했을때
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

        Debug.Log("이상현상발견됨");

        //if (decision.Action
        //    != round.Anomaly.CorrectAction) // 다른행동했을때
        //{
        //    result.IsSuccess = false;
        //    result.FailType = FailType.WrongCommand;

        //    return result;
        //}
        Debug.Log(decision.Action.ToString());
        Debug.Log("이상현상 일때 통과가능한 행동: "+round.Anomaly.CorrectAction.ToString()+"\n따라야할 명령: "+ round.Command.CorrectAction);
        if (decision.Action
            == round.Anomaly.CorrectAction) // 다른행동했을때
        {
            result.IsSuccess = true;
            result.FailType = FailType.None;
            return result;
        }
        if (decision.Action
               == round.Command.CorrectAction)
        {
            result.IsSuccess = false;
            result.FailType = FailType.WrongAction;
            return result;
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