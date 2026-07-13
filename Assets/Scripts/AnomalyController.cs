using System.Collections.Generic;
using UnityEngine;

public class AnomalyController : MonoBehaviour
{

    private Dictionary<string, AnomalyTarget>
        targets = new();

    private readonly List<GameObject>
        spawnedObjects = new();

    private readonly List<GameObject>
        disabledObjects = new();

    public void ClearCurrent()
    {
        foreach (var obj in spawnedObjects)
        {
            if (obj != null)
            {
                Destroy(obj);
            }
        }

        spawnedObjects.Clear();

        foreach (var obj in disabledObjects)
        {
            if (obj != null)
            {
                obj.SetActive(true);
            }
        }

        disabledObjects.Clear();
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

            case AnomalyType.ReplaceObject:
                ReplaceObject(anomaly);
                break;
        }
    }

    private void SpawnPrefab(
        AnomalyData anomaly)
    {
        string targetId =
            GetTargetId(anomaly);
        if (anomaly.Prefab == null)
        {
            Debug.LogError(
                $"[ANOMALY] Prefab Missing : {anomaly.DisplayName}");

            return;
        }

        if (!targets.TryGetValue(
            targetId,
            out var point))
        {
            Debug.LogError(
                $"[ANOMALY] Spawn Point Missing : {anomaly.TargetId}");

            return;
        }

        GameObject instance =
            Instantiate(
                anomaly.Prefab,
                point.transform.position,
                point.transform.rotation);

        spawnedObjects.Add(instance);
    }

    private void DisableObject(
        AnomalyData anomaly)
    {
        string targetId =
            GetTargetId(anomaly);

        if (!targets.TryGetValue(
            targetId,
            out var target))
        {
            Debug.LogError(
                $"[ANOMALY] Target Missing : {targetId}");

            return;
        }

        target.gameObject.SetActive(false);

        disabledObjects.Add(
            target.gameObject);
    }

    private void EnableObject(
        AnomalyData anomaly)
    {
        string targetId =
            GetTargetId(anomaly);

        if (!targets.TryGetValue(
            targetId,
            out var target))
        {
            Debug.LogError(
                $"[ANOMALY] Target Missing : {targetId}");

            return;
        }

        target.gameObject.SetActive(true);
    }

    private void ReplaceObject(
        AnomalyData anomaly)
    {
        string targetId =
            GetTargetId(anomaly);

        if (!targets.TryGetValue(
            targetId,
            out var target))
        {
            Debug.LogError(
                $"[ANOMALY] Target Missing : {targetId}");

            return;
        }

        if (anomaly.Prefab == null)
        {
            Debug.LogError(
                $"[ANOMALY] Replace Prefab Missing : {anomaly.DisplayName}");

            return;
        }

        Transform targetTransform =
            target.transform;

        GameObject replacement =
            Instantiate(
                anomaly.Prefab,
                targetTransform.position,
                targetTransform.rotation,
                targetTransform.parent);

        spawnedObjects.Add(replacement);

        target.gameObject.SetActive(false);

        disabledObjects.Add(
            target.gameObject);

        Debug.Log(
            $"[ANOMALY] Replace Object : {targetId} -> {anomaly.Prefab.name}");
    }

    private string GetTargetId(
        AnomalyData anomaly)
    {
        if (anomaly.UseRandomTarget &&
            anomaly.RandomTargetIds != null &&
            anomaly.RandomTargetIds.Count > 0)
        {
            int index =
                Random.Range(
                    0,
                    anomaly.RandomTargetIds.Count);

            string selectedId =
                anomaly.RandomTargetIds[index];

            Debug.Log(
                $"[ANOMALY] Random Target Selected : {selectedId}");

            return selectedId;
        }

        return anomaly.TargetId;
    }

    private void Awake()
    {
        RefreshRegistries();
    }

    public void RefreshRegistries()
    {
        RefreshTargets();
    }
    private void RefreshTargets()
    {
        targets.Clear();

        var targetObjects =
            FindObjectsByType<AnomalyTarget>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

        foreach (var target in targetObjects)
        {
            if (string.IsNullOrWhiteSpace(target.TargetId))
                continue;

            if (!targets.TryAdd(target.TargetId, target))
            {
                AnomalyTarget current =
                    targets[target.TargetId];

                bool currentActive =
                    current.gameObject.activeInHierarchy;

                bool newActive =
                    target.gameObject.activeInHierarchy;

                // 같은 TargetId가 여러 개 있으면
                // 비활성 오브젝트보다 활성 오브젝트를 우선 사용
                if (!currentActive && newActive)
                {
                    targets[target.TargetId] = target;
                }
                else if (currentActive == newActive)
                {
                    Debug.LogWarning(
                        $"[ANOMALY] Duplicate TargetId : {target.TargetId}");
                }
            }
        }
    }
}