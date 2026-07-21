using System.Collections.Generic;
using UnityEngine;

public class CommandObjectController : MonoBehaviour
{
    private readonly Dictionary<string, CommandTarget> targets = new();

    private readonly List<GameObject> spawnedObjects = new();
    private readonly List<GameObject> disabledObjects = new();
    private readonly List<GameObject> enabledObjects = new();
    private readonly List<BeepCommandController> activeBeepControllers = new();

    private void Awake()
    {
        RefreshRegistries();
    }

    public void RefreshRegistries()
    {
        targets.Clear();


        var targetObjects = FindObjectsByType<CommandTarget>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None);

        foreach (var target in targetObjects)
        {
            if (string.IsNullOrWhiteSpace(target.TargetId))
            {
                continue;
            }

            if (!targets.TryAdd(target.TargetId, target))
            {
                Debug.LogError(
                    $"[COMMAND OBJECT] Duplicate TargetId: {target.TargetId}",
                    target);
            }
        }
    }

    /// <summary>
    /// Applies the command's scene effect and initializes runtime command
    /// components with the current round.
    /// </summary>
    public void Apply(CommandData command, RoundData round)
    {
        if (command == null)
        {
            return;
        }

        GameObject runtimeRoot = null;

        switch (command.ObjectType)
        {
            case CommandObjectType.None:
                break;

            case CommandObjectType.SpawnPrefab:
                runtimeRoot = SpawnPrefab(command);
                break;

            case CommandObjectType.DisableObject:
                DisableObject(command);
                break;

            case CommandObjectType.EnableObject:
                runtimeRoot = EnableObject(command);
                break;

            case CommandObjectType.ReplaceObject:
                runtimeRoot = ReplaceObject(command);
                break;

            default:
                Debug.LogError(
                    $"[COMMAND OBJECT] Unsupported type: {command.ObjectType}");
                break;
        }

        InitializeRuntimeComponents(runtimeRoot, round);
    }

    public void ClearCurrent()
    {
        foreach (var controller in activeBeepControllers)
        {
            if (controller != null)
            {
                controller.StopMonitoring();
            }
        }

        activeBeepControllers.Clear();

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

    private GameObject SpawnPrefab(CommandData command)
    {
        if (command.Prefab == null)
        {
            Debug.LogError(
                $"[COMMAND OBJECT] Prefab Missing: {command.DisplayName}");
            return null;
        }

        if (!targets.TryGetValue(command.TargetId, out var point))
        {
            Debug.LogError(
                $"[COMMAND OBJECT] SpawnPoint Missing: {command.TargetId}");
            return null;
        }

        GameObject instance = Instantiate(
            command.Prefab,
            point.transform.position,
            point.transform.rotation);

        spawnedObjects.Add(instance);
        return instance;
    }

    private void DisableObject(CommandData command)
    {
        if (!targets.TryGetValue(command.TargetId, out var target))
        {
            Debug.LogError(
                $"[COMMAND OBJECT] Target Missing: {command.TargetId}");
            return;
        }

        GameObject targetObject = target.gameObject;

        if (!targetObject.activeSelf)
        {
            return;
        }

        targetObject.SetActive(false);
        disabledObjects.Add(targetObject);
    }

    private GameObject EnableObject(CommandData command)
    {
        if (!targets.TryGetValue(command.TargetId, out var target))
        {
            Debug.LogError(
                $"[COMMAND OBJECT] Target Missing: {command.TargetId}");
            return null;
        }

        GameObject targetObject = target.gameObject;

        if (!targetObject.activeSelf)
        {
            targetObject.SetActive(true);
            enabledObjects.Add(targetObject);
        }

        return targetObject;
    }

    private GameObject ReplaceObject(CommandData command)
    {
        if (!targets.TryGetValue(command.TargetId, out var target))
        {
            Debug.LogError(
                $"[COMMAND OBJECT] Target Missing: {command.TargetId}");
            return null;
        }

        if (command.Prefab == null)
        {
            Debug.LogError(
                $"[COMMAND OBJECT] Replace Prefab Missing: {command.DisplayName}");
            return null;
        }

        Transform targetTransform = target.transform;

        GameObject replacement = Instantiate(
            command.Prefab,
            targetTransform.position,
            targetTransform.rotation,
            targetTransform.parent);

        spawnedObjects.Add(replacement);

        if (target.gameObject.activeSelf)
        {
            target.gameObject.SetActive(false);
            disabledObjects.Add(target.gameObject);
        }

        return replacement;
    }

    private void InitializeRuntimeComponents(
        GameObject runtimeRoot,
        RoundData round)
    {
        if (runtimeRoot == null)
        {
            return;
        }

        var controllers = runtimeRoot.GetComponentsInChildren<BeepCommandController>(
            true);

        foreach (var controller in controllers)
        {
            controller.Initialize(round);
            activeBeepControllers.Add(controller);
        }
    }
}
