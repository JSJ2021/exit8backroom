# Beep Command Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Implement the 2-second real/fake beep command using actual player position changes and the existing `RoundManager.Submit(PlayerAction)` judging flow.

**Architecture:** A `BeepCommandController` lives on the command prefab and receives the active `RoundData` when `CommandObjectController` applies the command object. It owns audio playback and movement monitoring, then submits exactly one semantic `PlayerAction`. `JudgeManager` remains responsible for normal/anomaly success decisions.

**Tech Stack:** Unity, C#, MonoBehaviour coroutines, ScriptableObject-based CommandData/AnomalyData.

## Global Constraints

- Real beep duration is 2.0 seconds.
- Real beep movement grace is 0.2 seconds.
- Any actual player position change after the grace period is a violation.
- Fake beep begins only after actual movement is detected.
- Remaining still for 0.5 seconds during a fake beep is a violation.
- A signal submits at most one action.
- Existing normal/anomaly judge branches remain in use.

---

### Task 1: Add Beep Player Actions

**Files:**
- Modify: `Assets/Scripts/Core/PlayerAction.cs`

**Interfaces:**
- Produces: `StopOnRealBeep`, `MoveDuringRealBeep`, `IgnoreFakeBeep`, `StopOnFakeBeep`.

- [ ] Append the four values to the end of `PlayerAction` so existing serialized enum values do not shift.
- [ ] Open existing CommandData and AnomalyData assets and verify their previous action selections are unchanged.

### Task 2: Add the Runtime Beep Controller

**Files:**
- Create: `Assets/Scripts/CommandSystem/BeepCommandController.cs`

**Interfaces:**
- Consumes: `void RoundManager.Submit(PlayerAction action)`, `RoundData.HasAnomaly`, `RoundData.Anomaly`.
- Produces: `void Initialize(RoundData round)`, `void StopMonitoring()`.

- [ ] Add real beep monitoring with a 0.2-second grace period.
- [ ] Add fake beep wait-for-movement and 0.5-second stop detection.
- [ ] Add one-shot submission and cancellation guards.
- [ ] Verify missing audio clips log errors but do not block judging.

### Task 3: Initialize Runtime Controllers from Command Objects

**Files:**
- Modify: `Assets/Scripts/CommandSystem/CommandObjectController.cs`
- Modify: `Assets/Scripts/RoundSystem/RoundManager.cs`

**Interfaces:**
- Consumes: `void BeepCommandController.Initialize(RoundData round)`.
- Produces: `void CommandObjectController.Apply(CommandData command, RoundData round)`.

- [ ] Pass the active RoundData into `CommandObjectController.Apply`.
- [ ] Initialize BeepCommandController components on spawned, enabled, or replacement command objects.
- [ ] Stop active runtime controllers before clearing command objects.

### Task 4: Correct Judge Results

**Files:**
- Modify: `Assets/Scripts/JudgeSystem/JudgeManager.cs`

**Interfaces:**
- Consumes: `CommandData.CorrectAction`, `AnomalyData.CorrectAction`.
- Produces: normal success for `StopOnRealBeep`; anomaly success for `IgnoreFakeBeep`.

- [ ] Keep `JudgeNormal` based on command CorrectAction.
- [ ] Change `JudgeAnomaly` so matching Anomaly.CorrectAction is success.
- [ ] Return WrongAction when the player follows the normal command during an anomaly.
- [ ] Return WrongAnomaly for all other anomaly responses.

### Task 5: Configure and Verify in Play Mode

**Files:**
- Modify Unity assets and prefab through the Inspector.

**Interfaces:**
- CommandData CorrectAction: `StopOnRealBeep`.
- Fake AnomalyData CorrectAction: `IgnoreFakeBeep`.

- [ ] Put BeepCommandController and AudioSource on the beep command prefab.
- [ ] Assign the Player tag to the controlled character root.
- [ ] Assign the fake beep AnomalyData asset to `fakeBeepAnomaly`.
- [ ] Set the fake anomaly's scene operation to `AnomalyType.None`.
- [ ] Verify real beep grace, movement failure, stationary success, fake-beep stop failure, and fake-beep moving success.
