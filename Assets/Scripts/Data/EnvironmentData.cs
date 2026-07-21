using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(menuName = "Game/Environment")]
public class EnvironmentData : BaseData
{
    [Header("Round Content")]
    [FormerlySerializedAs("AvailableCommands")]
    [SerializeField]
    private List<CommandData> availableCommands = new();

    [FormerlySerializedAs("AvailableAnomalies")]
    [SerializeField]
    private List<AnomalyData> availableAnomalies = new();

    [Header("Note")]
    [SerializeField]
    private string noteSpawnId;

    public IReadOnlyList<CommandData> AvailableCommands =>
        availableCommands;

    public IReadOnlyList<AnomalyData> AvailableAnomalies =>
        availableAnomalies;

    public string NoteSpawnId =>
        noteSpawnId;
}