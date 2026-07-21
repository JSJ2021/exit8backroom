using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "ZoneData",
    menuName = "Game/Zone Data")]
public class ZoneData : ScriptableObject
{
    [Header("Round Range")]
    [Min(1)]
    public int StartStep = 1;

    [Min(1)]
    public int EndStep = 1;

    [Header("Round Content")]
    public List<EnvironmentData> Environments = new();

    [Range(0f, 1f)]
    public float AnomalyChance = 0.5f;

    public bool ContainsRound(int roundNumber)
    {
        return roundNumber >= StartStep &&
               roundNumber <= EndStep;
    }

    private void OnValidate()
    {
        StartStep = Mathf.Max(1, StartStep);

        if (EndStep < StartStep)
        {
            EndStep = StartStep;
        }
    }
}