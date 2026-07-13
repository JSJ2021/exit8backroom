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
}
