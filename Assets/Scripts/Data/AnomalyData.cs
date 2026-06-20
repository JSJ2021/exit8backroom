using UnityEngine;

public enum AnomalyCategory
{
    Visual,
    Audio,
    Object,
    Creature,
    Story
}

[CreateAssetMenu(
    fileName = "Anomaly",
    menuName = "Game/Anomaly")]
public class AnomalyData : BaseData // 이상현상
{
    public AnomalyCategory Category;
    public string SpawnId;
    public PlayerAction CorrectAction;
    public GameObject Prefab;
}
