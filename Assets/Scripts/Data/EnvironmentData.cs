using System.Collections;

using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "Environment",
    menuName = "Game/Environment")]
public class EnvironmentData : BaseData
{
    [Header("Pools")]
    public List<CommandData> AvailableCommands;

    public List<AnomalyData> AvailableAnomalies;
}