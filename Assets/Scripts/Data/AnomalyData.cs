using System.Collections.Generic;
using UnityEngine;

public enum AnomalyCategory
{
    Visual,
    Audio,
    Object,
    Creature,
    Story
}

public enum AnomalyType
{
    SpawnPrefab,
    DisableObject,
    EnableObject,
    ReplaceObject
}

public enum AnomalyTiming
{
    OnCommandStart, // 노트 닫고 명령 시작할 때
    OnExitSpawn     // 라운드 성공 후 출구 생성될 때
}

[CreateAssetMenu(
    fileName = "Anomaly",
    menuName = "Game/Anomaly")]
public class AnomalyData : BaseData // 이상현상
{
    public AnomalyCategory Category;
    public AnomalyType Type;
    [Header("타겟 아이디")]
    public string TargetId;
    public PlayerAction CorrectAction;

    public bool UseRandomTarget;
    public List<string> RandomTargetIds = new();

    public GameObject Prefab;
    public AnomalyTiming Timing;
}
