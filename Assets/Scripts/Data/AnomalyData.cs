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
    public string DisplayName;  
    public AnomalyCategory Category;
    public AnomalyType Type;
    public string SpawnId;
    public string TargetId;
    public PlayerAction CorrectAction;
    public GameObject Prefab;
}
