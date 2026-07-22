# Environment-Based Round Selection Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Select `ZoneData.Environments[CurrentStep]`, generate that environment's command and anomaly using the existing random rules, and spawn the note through the `NoteSpawner` whose ID matches `EnvironmentData.NoteSpawnId`.

**Architecture:** `RoundManager` owns sequential environment selection. `RoundGenerator` only generates content from the environment it receives. `NoteSpawnerController` maps scene `NoteSpawner` instances by ID and refuses to start a round when the requested ID is missing.

**Tech Stack:** Unity, C#, ScriptableObject, MonoBehaviour.

## Global Constraints

- `GameState.CurrentStep` is zero-based: 0 means Round 1.
- `CurrentStep >= ZoneData.Environments.Count` calls `HandleEnding()` and does not create another round.
- Missing or duplicate note-spawn IDs are configuration errors.
- A failed note spawn must leave the round inactive and the timer stopped.
- Existing anomaly probability and random command/anomaly selection remain unchanged.

---

### Task 1: Add environment note-spawn metadata

**Files:**
- Modify: `Assets/Scripts/Data/EnvironmentData.cs`
- Modify: `Assets/Scripts/NoteSystem/NoteSpawner.cs`

**Interfaces:**
- Produces: `EnvironmentData.NoteSpawnId`
- Produces: `NoteSpawner.SpawnId`, `NoteSpawner.TrySpawn()`, `NoteSpawner.Remove()`

- [ ] Add serialized `noteSpawnId` to `EnvironmentData`.
- [ ] Add serialized `spawnId` to `NoteSpawner`.
- [ ] Make `NoteSpawner.TrySpawn()` return `false` for missing prefab or spawn point.
- [ ] Verify two environments can use different IDs in the Inspector.

### Task 2: Add note-spawner registry

**Files:**
- Create: `Assets/Scripts/NoteSystem/NoteSpawnerController.cs`

**Interfaces:**
- Consumes: `NoteSpawner.SpawnId`, `NoteSpawner.TrySpawn()`
- Produces: `bool TrySpawn(string spawnId)`, `void RemoveCurrent()`, `void RefreshRegistries()`

- [ ] Find active and inactive `NoteSpawner` components.
- [ ] Reject empty and duplicate IDs.
- [ ] Remove the previous note before spawning the next note.
- [ ] Retry one registry refresh when an ID is not initially found.
- [ ] Verify a missing ID returns `false`.

### Task 3: Generate a round from a selected environment

**Files:**
- Modify: `Assets/Scripts/RoundSystem/RoundGenerator.cs`

**Interfaces:**
- Consumes: `EnvironmentData.AvailableCommands`, `EnvironmentData.AvailableAnomalies`
- Produces: `RoundData Generate(EnvironmentData environment, float anomalyChance)`

- [ ] Reject null environments and empty command lists.
- [ ] Select one command from the selected environment.
- [ ] Use the existing anomaly probability to optionally select one anomaly.
- [ ] Return a `RoundData` containing the selected environment, command, and anomaly.
- [ ] Preserve a `Generate(ZoneData zone)` overload for existing debug tools.

### Task 4: Select environments sequentially in RoundManager

**Files:**
- Modify: `Assets/Scripts/RoundSystem/RoundManager.cs`
- Reference patch: `Integration/RoundManagerEnvironmentIntegration.cs.txt`

**Interfaces:**
- Consumes: `ZoneData.Environments`, `ZoneData.AnomalyChance`
- Consumes: `RoundGenerator.Generate(EnvironmentData, float)`
- Consumes: `NoteSpawnerController.TrySpawn(string)`
- Produces: sequential round startup and `HandleEnding()`

- [ ] Stop the timer and block input during setup.
- [ ] Clear previous anomaly, command, exit, and note objects.
- [ ] Validate zone and environment list.
- [ ] Call `HandleEnding()` when `CurrentStep` reaches the environment count.
- [ ] Generate a local `RoundData`.
- [ ] Spawn the note using the environment's `NoteSpawnId`.
- [ ] Assign `currentRound` only after successful generation and note spawn.
- [ ] Update round UI with `CurrentStep + 1`.

### Task 5: Inspector and play-mode verification

- [ ] Set each `EnvironmentData.NoteSpawnId`.
- [ ] Assign unique matching IDs to scene `NoteSpawner` components.
- [ ] Test Round 1 uses `Environments[0]`.
- [ ] Test Round 2 uses `Environments[1]`.
- [ ] Test a missing note ID blocks the round.
- [ ] Test the final environment transitions to ending.
