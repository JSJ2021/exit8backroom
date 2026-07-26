using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JudgeManager
{
    private RoundResult JudgeNormal(
    RoundData round,
    PlayerDecision decision)
    {
        RoundResult result = new();

        CommandData command = round.Command;

        if (command.RuleType == CommandRuleType.DoAction) // 해야하는 행동
        {
            if (decision.Action != command.CorrectAction) // 명령을 따르지 않았음
            {
                result.IsSuccess = false;
                result.FailType = FailType.WrongCommand;

                return result;
            }

            result.IsSuccess = true; // 명령을 따랐음
            result.FailType = FailType.None;

            return result;
        }

        if (command.RuleType == CommandRuleType.AvoidAction) // 피해야하는 행동
        {
            if (decision.Action == command.ForbiddenAction) // 금지 행동을 했음
            {
                result.IsSuccess = false;
                result.FailType = FailType.WrongCommand;

                return result;
            }

            // 핵심:
            // 금지 행동이 아니면 실패도 성공도 아님.
            // 라운드를 계속 진행시킴.
            result.IsSuccess = false;
            result.FailType = FailType.None;

            return result;
        }

        result.IsSuccess = false;
        result.FailType = FailType.WrongCommand;

        return result;
    }


    private RoundResult JudgeAnomaly(RoundData round, PlayerDecision decision)
    {
        RoundResult result = new();

        Debug.Log("이상현상 발견됨");
        Debug.Log("플레이어 행동: " + decision.Action);
        Debug.Log(
            "이상현상일 때 통과 가능한 행동: " +
            round.Anomaly.CorrectAction +
            "\n따라야 할 명령: " +
            round.Command.CorrectAction);

        if (decision.Action == round.Anomaly.CorrectAction)
        {
            result.IsSuccess = true;
            result.FailType = FailType.None;

            return result;
        }

        if (round.Command.RuleType == CommandRuleType.DoAction && // 해야하는 행동
            decision.Action == round.Command.CorrectAction) // 명령을 따랐지만 이상현상에 맞지 않는 행동
        {
            result.IsSuccess = false;
            result.FailType = FailType.WrongAction; // 잘못된 행동을 했음

            return result;
        }

        if (round.Command.RuleType == CommandRuleType.AvoidAction && // 피해야하는 행동
            decision.Action == round.Command.ForbiddenAction) // 명령을 따랐지만 이상현상에 맞지 않는 행동
        {
            result.IsSuccess = true;
            result.FailType = FailType.None; // 잘못된 명령을 따랐음

            return result;
        }

        result.IsSuccess = false; // 이상현상에 맞지 않는 행동을 했음
        result.FailType = FailType.WrongAnomaly;

        return result;
    }

    private RoundResult JudgeTimeout(
    CommandData command)
    {
        RoundResult result = new();

        Debug.Log("[JudgeTimeout]판정실행");
        if (command.TimeoutResult == TimeoutResult.Success)
        {
            result.IsSuccess = true;
            result.FailType = FailType.None;
            Debug.Log("[JudgeTimeout]시간초과로 성공");
            return result;
        }

        result.IsSuccess = false;
        result.FailType = FailType.Timeout;
        Debug.Log("[JudgeTimeout]시간초과로 실패");
        return result;
    }

    public RoundResult Judge(
        RoundData round,
        PlayerDecision decision)
    {
        RoundResult result = new RoundResult();

        CommandData command = round.Command;
        Debug.Log("[Judge]판정실행");
        if (decision.IsTimeout &&
        decision.ElapsedTime >= command.TimeLimit)
        {
            return JudgeTimeout(command);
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