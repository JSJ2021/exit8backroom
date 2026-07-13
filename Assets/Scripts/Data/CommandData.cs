using UnityEngine;

public enum CommandObjectType
{
    None,
    SpawnPrefab,
    DisableObject,
    EnableObject,
    ReplaceObject
}
public enum ExitOpenMode
{
    OpenOnCommandComplete, // 명령 성공 후 열림
    OpenImmediately        // 처음부터 열려 있음
}
[CreateAssetMenu(
    fileName = "Command",
    menuName = "Game/Command")]
public class CommandData : BaseData
{
    public CommandRuleType RuleType;
    [Header("DoAction일때 당장 해야할 행동")]
    public PlayerAction CorrectAction;
    [Header("AvoidAction일때 하지말아야할 행동")]
    public PlayerAction ForbiddenAction;

    public float TimeLimit = 10f;

    public TimeoutResult TimeoutResult;

    [Header("Command Object Effect")]
    public CommandObjectType ObjectType;
    public string TargetId;

    public GameObject Prefab;
    [Header("명령 수행 오브젝트")]
    public GameObject CommandObjectPrefab;

    // 비어 있으면 모든 CommandTarget 중 선택
    public string CommandTargetGroupId;

    [Header("출구")]
    public ExitOpenMode ExitOpenMode;
}
