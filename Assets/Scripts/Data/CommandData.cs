using UnityEngine;

public enum CommandObjectType
{
    None,
    SpawnPrefab,
    DisableObject,
    EnableObject,
    ReplaceObject
}
public enum ExitCreateType
{
    SpawnPrefab,
    ReplaceObject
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

    [Header("Exit Settings")]
    public CommandExitMode ExitMode =
    CommandExitMode.AfterCommandClear;

    public bool UseCustomExit;

    public ExitCreateType ExitCreateType;

    public string ExitSpawnId;

    public string ExitTargetId;

    public GameObject ExitPrefabOverride;
}
