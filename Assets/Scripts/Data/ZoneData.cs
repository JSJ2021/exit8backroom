using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "Zone",
    menuName = "Game/Zone")]
public class ZoneData : ScriptableObject
{
    public string ZoneName;

    public int StartStep;

    public int EndStep;

    public List<EnvironmentData> Environments;

    [Range(0f, 1f)]
    public float AnomalyChance = 0.3f;
}
