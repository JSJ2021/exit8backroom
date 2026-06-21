using System.Collections.Generic;
using UnityEngine;

public class AnomalyController : MonoBehaviour
{
    private Dictionary<string, AnomalySpawnPoint>
        spawnPoints = new();

    private GameObject currentInstance;

    public void ClearCurrent()
    {
        if (currentInstance != null)
        {
            Destroy(currentInstance);
        }
    }
    public void Execute(
        PlayerAction action)
    {

    }
    public void Spawn(
    AnomalyData anomaly)
    {
        ClearCurrent();

        if (anomaly == null)
            return;

        if (anomaly.Prefab == null)
            return;

        if (!spawnPoints.TryGetValue(
            anomaly.SpawnId,
            out var point))
        {
            Debug.LogError(
                $"Spawn Point Missing : {anomaly.SpawnId}");

            return;
        }

        if (anomaly.Prefab != null)
        {
            currentInstance =
                Instantiate(
                    anomaly.Prefab,
                    point.transform.position,
                    point.transform.rotation);
        }
        else
        {
            Debug.LogError(
                $"Prefab Missing : {anomaly.SpawnId}");
        }
    }
    private void Awake()
    {
        var points =
            FindObjectsByType<AnomalySpawnPoint>(
                FindObjectsSortMode.None);

        foreach (var point in points)
        {
            spawnPoints.Add(
                point.SpawnId,
                point);
        }
    }
}