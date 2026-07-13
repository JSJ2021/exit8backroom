using System.Collections.Generic;
using UnityEngine;

public class CommandObjectController : MonoBehaviour
{

    private readonly Dictionary<string, CommandTarget>
        targets = new();

    private readonly List<GameObject>
        spawnedObjects = new();

    private readonly List<GameObject>
        disabledObjects = new();

    private readonly List<GameObject>
        enabledObjects = new();

    private void Awake()
    {
        var points =
            FindObjectsByType<CommandTarget>(
                FindObjectsSortMode.None);

        foreach (var point in points)
        {
            if (targets.ContainsKey(point.TargetId))
            {
                Debug.LogError(
                    $"[COMMAND OBJECT] Duplicate SpawnId : {point.TargetId}");

                continue;
            }

            targets.Add(
                point.TargetId,
                point);
        }
    }

    public void Apply(
        CommandData command)
    {
        if (command == null)
            return;

        switch (command.ObjectType)
        {
            case CommandObjectType.None:
                break;

            case CommandObjectType.SpawnPrefab:
                SpawnPrefab(command);
                break;

            case CommandObjectType.DisableObject:
                DisableObject(command);
                break;

            case CommandObjectType.EnableObject:
                EnableObject(command);
                break;

            case CommandObjectType.ReplaceObject:
                ReplaceObject(command);
                break;
        }
    }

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

        foreach (var obj in enabledObjects)
        {
            if (obj != null)
            {
                obj.SetActive(false);
            }
        }

        enabledObjects.Clear();
    }

    private void SpawnPrefab(
        CommandData command)
    {
        if (command.Prefab == null)
        {
            Debug.LogError(
                $"[COMMAND OBJECT] Prefab Missing : {command.DisplayName}");

            return;
        }

        if (!targets.TryGetValue(
            command.TargetId,
            out var point))
        {
            Debug.LogError(
                $"[COMMAND OBJECT] SpawnPoint Missing : {command.TargetId}");

            return;
        }

        GameObject instance =
            Instantiate(
                command.Prefab,
                point.transform.position,
                point.transform.rotation);

        spawnedObjects.Add(instance);

        Debug.Log(
            $"[COMMAND OBJECT] Spawned : {command.Prefab.name}");
    }

    private void DisableObject(
        CommandData command)
    {
        if (!targets.TryGetValue(
            command.TargetId,
            out var target))
        {
            Debug.LogError(
                $"[COMMAND OBJECT] Target Missing : {command.TargetId}");

            return;
        }

        target.gameObject.SetActive(false);

        disabledObjects.Add(
            target.gameObject);

        Debug.Log(
            $"[COMMAND OBJECT] Disabled : {command.TargetId}");
    }

    private void EnableObject(
        CommandData command)
    {
        if (!targets.TryGetValue(
            command.TargetId,
            out var target))
        {
            Debug.LogError(
                $"[COMMAND OBJECT] Target Missing : {command.TargetId}");

            return;
        }

        target.gameObject.SetActive(true);

        enabledObjects.Add(
            target.gameObject);

        Debug.Log(
            $"[COMMAND OBJECT] Enabled : {command.TargetId}");
    }

    private void ReplaceObject(
        CommandData command)
    {
        if (!targets.TryGetValue(
            command.TargetId,
            out var target))
        {
            Debug.LogError(
                $"[COMMAND OBJECT] Target Missing : {command.TargetId}");

            return;
        }

        if (command.Prefab == null)
        {
            Debug.LogError(
                $"[COMMAND OBJECT] Replace Prefab Missing : {command.DisplayName}");

            return;
        }

        Transform targetTransform =
            target.transform;

        GameObject replacement =
            Instantiate(
                command.Prefab,
                targetTransform.position,
                targetTransform.rotation,
                targetTransform.parent);

        spawnedObjects.Add(replacement);

        target.gameObject.SetActive(false);

        disabledObjects.Add(
            target.gameObject);

        Debug.Log(
            $"[COMMAND OBJECT] Replaced : {command.TargetId} -> {command.Prefab.name}");
    }
}