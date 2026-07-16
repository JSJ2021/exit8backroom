using System.Collections.Generic;
using UnityEngine;

public class ExitController : MonoBehaviour
{
    [Header("Exit Setting")]
    [SerializeField]
    private ExitCreateType exitCreateType;

    [SerializeField]
    private GameObject exitPrefab;

    [Header("Spawn Mode")]
    [SerializeField]
    private string spawnId = "DefaultExit";

    [Header("Replace Mode")]
    [SerializeField]
    private string targetId = "MainExitTarget";

    private readonly Dictionary<string, ExitSpawnPoint>
        spawnPoints = new();

    private readonly Dictionary<string, ExitTarget>
        targets = new();

    private GameObject currentExit;

    private GameObject replacedOriginalObject;

    private void Awake()
    {
        RefreshRegistries();
    }

    public void RefreshRegistries()
    {
        spawnPoints.Clear();
        targets.Clear();

        var points =
            FindObjectsByType<ExitSpawnPoint>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

        foreach (var point in points)
        {
            if (string.IsNullOrWhiteSpace(point.SpawnId))
                continue;

            if (spawnPoints.ContainsKey(point.SpawnId))
            {
                Debug.LogError(
                    $"[EXIT] Duplicate SpawnId : {point.SpawnId}");

                continue;
            }

            spawnPoints.Add(
                point.SpawnId,
                point);
        }

        var targetObjects =
            FindObjectsByType<ExitTarget>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

        foreach (var target in targetObjects)
        {
            if (string.IsNullOrWhiteSpace(target.TargetId))
                continue;

            if (targets.ContainsKey(target.TargetId))
            {
                Debug.LogError(
                    $"[EXIT] Duplicate TargetId : {target.TargetId}");

                continue;
            }

            targets.Add(
                target.TargetId,
                target);
        }
    }

    public void ApplyExit(
    CommandData command)
    {
        ClearExit();

        RefreshRegistries();

        ExitCreateType selectedType =
            exitCreateType;

        string selectedSpawnId =
            spawnId;

        string selectedTargetId =
            targetId;

        GameObject selectedPrefab =
            exitPrefab;

        if (command != null &&
            command.UseCustomExit)
        {
            selectedType =
                command.ExitCreateType;

            selectedSpawnId =
                command.ExitSpawnId;

            selectedTargetId =
                command.ExitTargetId;

            if (command.ExitPrefabOverride != null)
            {
                selectedPrefab =
                    command.ExitPrefabOverride;
            }
        }

        switch (selectedType)
        {
            case ExitCreateType.SpawnPrefab:
                SpawnExit(
                    selectedPrefab,
                    selectedSpawnId);
                break;

            case ExitCreateType.ReplaceObject:
                ReplaceObjectToExit(
                    selectedPrefab,
                    selectedTargetId);
                break;
        }
    }

    public void ClearExit()
    {
        if (currentExit != null)
        {
            Destroy(currentExit);
            currentExit = null;
        }

        if (replacedOriginalObject != null)
        {
            replacedOriginalObject.SetActive(true);
            replacedOriginalObject = null;
        }
    }

    private void SpawnExit(
    GameObject prefab,
    string selectedSpawnId)
    {
        if (prefab == null)
        {
            Debug.LogError("[EXIT] Exit Prefab Missing");
            return;
        }

        if (!spawnPoints.TryGetValue(
            selectedSpawnId,
            out var point))
        {
            Debug.LogError(
                $"[EXIT] SpawnPoint Missing : {selectedSpawnId}");

            return;
        }

        currentExit =
            Instantiate(
                prefab,
                point.transform.position,
                point.transform.rotation);

        Debug.Log(
            $"[EXIT] Exit Spawned : {selectedSpawnId}");
    }

    private void ReplaceObjectToExit(
    GameObject prefab,
    string selectedTargetId)
    {
        if (prefab == null)
        {
            Debug.LogError("[EXIT] Exit Prefab Missing");
            return;
        }

        if (!targets.TryGetValue(
            selectedTargetId,
            out var target))
        {
            Debug.LogError(
                $"[EXIT] Target Missing : {selectedTargetId}");

            return;
        }

        Transform targetTransform =
            target.transform;

        currentExit =
            Instantiate(
                prefab,
                targetTransform.position,
                targetTransform.rotation,
                targetTransform.parent);

        replacedOriginalObject =
            target.gameObject;

        replacedOriginalObject.SetActive(false);

        Debug.Log(
            $"[EXIT] Object Replaced To Exit : {selectedTargetId}");
    }
}