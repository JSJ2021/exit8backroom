using System.Collections.Generic;
using UnityEngine;

public class AnomalyController : MonoBehaviour
{
    private Dictionary<string, AnomalySpawnPoint>
        spawnPoints = new();
    private Dictionary<string, AnomalyTarget>
        targets = new();
    private readonly List<GameObject>
    disabledObjects = new();
    private GameObject currentInstance;

    public void ClearCurrent()
    {
        if (currentInstance != null)
        {
            Destroy(currentInstance);

            currentInstance = null;
        }

        foreach (var obj in disabledObjects)
        {
            if (obj != null)
            {
                obj.SetActive(true);
            }
        }

        disabledObjects.Clear();
    }
    public void Execute(
        PlayerAction action)
    {

    }

    private void DisableObject(
    AnomalyData anomaly)
    {
        if (!targets.TryGetValue(
            anomaly.TargetId,
            out var target))
        {
            return;
        }

        target.gameObject.SetActive(false);

        disabledObjects.Add(
            target.gameObject);
    }

    private void SpawnPrefab(
    AnomalyData anomaly)
    {
        if (!spawnPoints.TryGetValue(
            anomaly.SpawnId,
            out var point))
        {
            Debug.LogError(
                $"Spawn Point Missing : {anomaly.SpawnId}");

            return;
        }

        currentInstance =
            Instantiate(
                anomaly.Prefab,
                point.transform.position,
                point.transform.rotation);
    }
    private void EnableObject(
    AnomalyData anomaly)
    {
        if (!targets.TryGetValue(
            anomaly.TargetId,
            out var target))
        {
            Debug.LogError(
                $"Target Missing : {anomaly.TargetId}");

            return;
        }

        target.gameObject.SetActive(true);
    }

    public void Spawn(
    AnomalyData anomaly)
    {
        ClearCurrent();

        if (anomaly == null)
            return;

        switch (anomaly.Type)
        {
            case AnomalyType.SpawnPrefab:
                SpawnPrefab(anomaly);
                break;

            case AnomalyType.DisableObject:
                DisableObject(anomaly);
                break;

            case AnomalyType.EnableObject:
                EnableObject(anomaly);
                break;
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
        var targetObjects =
            FindObjectsByType<AnomalyTarget>(
        FindObjectsSortMode.None);

        foreach (var target in targetObjects)
        {
            targets.Add(
                target.TargetId,
                target);
        }
    }
}