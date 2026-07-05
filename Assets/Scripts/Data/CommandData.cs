using UnityEngine;

[CreateAssetMenu(
    fileName = "Command",
    menuName = "Game/Command")]
public class CommandData : BaseData
{
    public PlayerAction CorrectAction;

    public CommandRuleType RuleType;

    public PlayerAction ForbiddenAction;

    public float TimeLimit = 10f;

    public TimeoutResult TimeoutResult;
}
