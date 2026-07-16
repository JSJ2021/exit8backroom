# DoorSlot Exit Flow Notes

## Scope

This note describes the runtime wiring added after `DoorSlot` was connected to
the door prefab.

The goal is to make the existing `DoorSlot` participate in command visuals and
exit creation.

## Runtime Flow

When a command is revealed, `RoundManager.MarkCommandRead()` still calls
`CommandObjectController.Apply()`.

For `ReplaceObject` commands, `CommandObjectController` now prefers this path:

```text
CommandData
-> CommandTarget
-> CommandTarget.DoorSlot
-> DoorSlot.SetCommandVisual()
```

If `CommandData.CommandObjectPrefab` is set, that prefab is used as the command
visual. If it is empty, `CommandData.Prefab` is used.

If a target has no `DoorSlot`, the old instantiate-and-disable path is still
used as a fallback.

## Exit Creation

Player action results are no longer finalized immediately.

```text
Player action
-> JudgeManager.Judge()
-> RoundManager.StorePendingResult()
-> ExitController.CreateExit()
-> DoorSlot.SetExit(true, true)
-> ExitTrigger.OnTriggerEnter()
-> RoundManager.OnExitEntered()
-> OnRoundSuccess() or OnRoundFail()
```

Timeouts are still finalized immediately and do not create an exit.

## Prefab Setup

`Door_B_Grp.prefab` now has:

- `DoorSlot`
- `ExitTrigger`
- trigger `BoxCollider`

`DoorSlot.visualRoot` points to the door prefab root transform.
`DoorSlot.exitVisualPrefab` points to `Door_EXIT_Red.prefab`.

The original door children are still kept in place. Runtime visuals created by
`DoorSlot` are tracked and removed by `DoorSlot` itself.

## Important Limitation

This is a minimal connection step, not a full visual-slot conversion.

The current door prefab is still a visible door object, so command or exit
visuals are instantiated on top of the existing door. A later cleanup step can
convert the prefab into a pure empty slot with a dedicated visual child.
