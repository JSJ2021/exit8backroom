# Command / Anomaly Architecture

## 1. 문서 목적

이 문서는 현재 프로젝트의 **명령(Command)**, **이상현상(Anomaly)**, **출구(Exit)**, **라운드 판정(Round Judge)** 구조를 정리한다.

핵심 목표는 다음과 같다.

- 플레이어가 노트를 읽고 닫은 뒤 명령이 시작된다.
- 명령에 필요한 오브젝트가 씬에 적용된다.
- 이상현상은 명령이 적용된 오브젝트와 출구까지 다시 변형할 수 있다.
- 행동 결과는 즉시 라운드를 끝내지 않고 저장할 수 있다.
- 출구를 통과했을 때 성공 또는 실패가 최종 처리된다.
- 시간 초과는 예외적으로 즉시 성공 또는 실패 처리한다.
- 라운드 종료 후 모든 오브젝트는 기본 상태로 복구된다.

---

# 2. 전체 게임 흐름

```text
라운드 시작
↓
이전 라운드 상태 초기화
↓
노트 생성
↓
플레이어가 노트 읽기
↓
노트 UI 닫기
↓
명령 오브젝트 적용
↓
이상현상 적용
↓
타이머 시작
↓
플레이어 행동 판정
↓
성공 또는 실패 결과 저장
↓
일반문 슬롯 하나를 출구로 지정
↓
플레이어가 출구 통과
↓
저장된 결과에 따라 다음 라운드 또는 1라운드 복귀
```

시간 초과는 아래처럼 별도 처리한다.

```text
시간 초과
↓
JudgeManager 판정
↓
즉시 성공 또는 실패 처리
```

---

# 3. 아키텍처 개요

```text
RoundManager
├─ RoundGenerator
├─ JudgeManager
├─ CommandObjectController
├─ AnomalyController
├─ ExitController
├─ NoteSpawner
├─ RoundUI
├─ StoryManager
└─ StatisticsManager
```

각 시스템의 책임은 명확히 분리한다.

| 시스템 | 책임 |
|---|---|
| `RoundManager` | 라운드 전체 흐름, 타이머, 결과 저장, 성공/실패 확정 |
| `RoundGenerator` | 명령, 이상현상, 환경 조합 생성 |
| `JudgeManager` | 플레이어 행동과 시간 초과 판정 |
| `CommandObjectController` | 명령으로 인한 오브젝트 생성 및 변경 |
| `AnomalyController` | 이상현상으로 인한 오브젝트 생성 및 변경 |
| `ExitController` | 일반문 슬롯을 출구로 지정하고 출구 진입 처리 |
| `DoorSlot` | 문 위치와 외형 단계, 출구 기능 유지 |
| `NoteSpawner` | 노트 생성 및 제거 |
| `RoundUI` | 라운드, 상태, 타이머 표시 |

---

# 4. 핵심 원칙

## 4.1 기능과 외형을 분리한다

문 전체 GameObject를 계속 교체하지 않는다.

대신 고정된 `DoorSlot`이 기능을 유지하고, 자식 외형만 교체한다.

```text
DoorSlot
├─ SlotId
├─ CommandTarget
├─ ExitTrigger
├─ VisualRoot
└─ 현재 문 외형
```

이 구조를 사용하면 출구가 명령이나 이상현상에 의해 다른 문 외형으로 바뀌어도 출구 기능은 유지된다.

예시:

```text
일반문
→ 출구
→ 열린 문
→ 붉은 열린 문
```

위 과정에서 `DoorSlot.IsExit`가 `true`라면 최종 외형이 무엇이든 출구로 작동한다.

---

## 4.2 적용 순서를 고정한다

한 라운드에서 오브젝트는 아래 순서로 적용한다.

```text
기본 오브젝트
↓
명령 오브젝트
↓
이상현상 오브젝트
↓
출구 결과 적용
```

단, 출구 기능은 외형과 별개로 관리한다.

최종 외형 우선순위는 다음과 같다.

```text
이상현상 외형
> 명령 외형
> 출구 외형
> 기본 외형
```

---

## 4.3 복구는 역순으로 처리한다

```text
이상현상 해제
↓
명령 오브젝트 해제
↓
출구 상태 해제
↓
기본 오브젝트 복구
```

---

# 5. 데이터 구조

## 5.1 PlayerAction

플레이어가 제출할 수 있는 행동이다.

```csharp
public enum PlayerAction
{
    None,
    Observe,
    Interact,
    UseItem,
    MoveForward,
    MoveBack,
    Escape,
    Run,
    LookAway,
    EnterExit
}
```

---

## 5.2 CommandRuleType

명령의 기본 판정 형태다.

```csharp
public enum CommandRuleType
{
    DoAction,
    AvoidAction
}
```

- `DoAction`: 제한시간 안에 특정 행동을 해야 성공
- `AvoidAction`: 제한시간 동안 특정 행동을 하지 않아야 성공

---

## 5.3 TimeoutResult

시간 초과 시 결과다.

```csharp
public enum TimeoutResult
{
    Fail,
    Success
}
```

예시:

```text
괴물에게 도망치세요
→ TimeoutResult.Fail

30초 동안 뛰지 마시오
→ TimeoutResult.Success
```

---

## 5.4 CommandObjectType

명령이 씬 오브젝트에 적용하는 방식이다.

```csharp
public enum CommandObjectType
{
    None,
    SpawnPrefab,
    DisableObject,
    EnableObject,
    ReplaceObject
}
```

---

## 5.5 AnomalyType

이상현상이 씬 오브젝트에 적용하는 방식이다.

```csharp
public enum AnomalyType
{
    SpawnPrefab,
    DisableObject,
    EnableObject,
    ReplaceObject
}
```

---

## 5.6 PendingRoundResult

행동 판정 후 출구 통과 전까지 저장되는 결과다.

```csharp
public enum PendingRoundResult
{
    Undecided,
    Success,
    Fail
}
```

- `Undecided`: 미션 진행 중
- `Success`: 성공 결과 저장, 출구 생성
- `Fail`: 실패 결과 저장, 출구 생성

---

# 6. CommandData

```csharp
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Command")]
public class CommandData : ScriptableObject
{
    [Header("Basic")]
    public string Id;
    public string DisplayName;
    [TextArea]
    public string Description;

    [Header("Judge")]
    public CommandRuleType RuleType;
    public PlayerAction CorrectAction;
    public PlayerAction ForbiddenAction;
    public float TimeLimit = 30f;
    public TimeoutResult TimeoutResult;

    [Header("Command Object")]
    public CommandObjectType ObjectType;
    public GameObject Prefab;

    public bool UseRandomTarget;
    public string TargetId;
    public List<string> RandomTargetIds = new();

    public string SpawnId;
}
```

## 예시: 30초 동안 뛰지 마시오

```text
RuleType = AvoidAction
ForbiddenAction = Run
TimeLimit = 30
TimeoutResult = Success
ObjectType = None
```

## 예시: 열린 문으로 들어가지 마시오

```text
RuleType = AvoidAction
ForbiddenAction = Interact
TimeLimit = 20
TimeoutResult = Success
ObjectType = ReplaceObject
UseRandomTarget = true
RandomTargetIds =
- Door_A
- Door_B
- Door_C
Prefab = OpenDoorPrefab
```

---

# 7. AnomalyData

```csharp
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Anomaly")]
public class AnomalyData : ScriptableObject
{
    [Header("Basic")]
    public string Id;
    public string DisplayName;
    [TextArea]
    public string Description;

    [Header("Judge")]
    public PlayerAction CorrectAction;

    [Header("Scene Effect")]
    public AnomalyType Type;
    public GameObject Prefab;

    public bool UseRandomTarget;
    public string TargetId;
    public List<string> RandomTargetIds = new();

    public string SpawnId;
}
```

예시:

```text
붉은 출구 문

Type = ReplaceObject
TargetId = Exit
Prefab = RedExitDoorPrefab
CorrectAction = MoveBack
```

---

# 8. RoundData

```csharp
public class RoundData
{
    public EnvironmentData Environment;
    public CommandData Command;
    public AnomalyData Anomaly;

    public bool HasNote;
    public bool IsCommandRevealed;

    public bool HasAnomaly =>
        Anomaly != null;
}
```

---

# 9. DoorSlot

`DoorSlot`은 문 위치와 기능을 유지하는 핵심 클래스다.

```csharp
using UnityEngine;

public class DoorSlot : MonoBehaviour
{
    [SerializeField]
    private string slotId;

    [SerializeField]
    private Transform visualRoot;

    [SerializeField]
    private GameObject defaultVisualPrefab;

    [SerializeField]
    private GameObject exitVisualPrefab;

    private GameObject currentVisual;

    private GameObject commandVisualPrefab;
    private GameObject anomalyVisualPrefab;

    public string SlotId => slotId;

    public bool IsExit { get; private set; }

    public bool IsExitAccessible { get; private set; }

    private void Awake()
    {
        RefreshVisual();
    }

    public void SetExit(
        bool isExit,
        bool isAccessible)
    {
        IsExit = isExit;
        IsExitAccessible = isAccessible;

        RefreshVisual();
    }

    public void SetExitAccessible(
        bool accessible)
    {
        IsExitAccessible = accessible;
    }

    public void SetCommandVisual(
        GameObject prefab)
    {
        commandVisualPrefab = prefab;
        RefreshVisual();
    }

    public void ClearCommandVisual()
    {
        commandVisualPrefab = null;
        RefreshVisual();
    }

    public void SetAnomalyVisual(
        GameObject prefab)
    {
        anomalyVisualPrefab = prefab;
        RefreshVisual();
    }

    public void ClearAnomalyVisual()
    {
        anomalyVisualPrefab = null;
        RefreshVisual();
    }

    public void ResetSlot()
    {
        IsExit = false;
        IsExitAccessible = false;

        commandVisualPrefab = null;
        anomalyVisualPrefab = null;

        RefreshVisual();
    }

    private void RefreshVisual()
    {
        if (currentVisual != null)
        {
            Destroy(currentVisual);
        }

        GameObject selectedPrefab =
            anomalyVisualPrefab != null
                ? anomalyVisualPrefab
                : commandVisualPrefab != null
                    ? commandVisualPrefab
                    : IsExit
                        ? exitVisualPrefab
                        : defaultVisualPrefab;

        if (selectedPrefab == null)
            return;

        currentVisual =
            Instantiate(
                selectedPrefab,
                visualRoot.position,
                visualRoot.rotation,
                visualRoot);
    }
}
```

---

# 10. CommandTarget

기존 `CommandTarget`은 슬롯을 식별하기 위한 역할만 가진다.

```csharp
using UnityEngine;

public class CommandTarget : MonoBehaviour
{
    [SerializeField]
    private string targetId;

    [SerializeField]
    private DoorSlot doorSlot;

    public string TargetId => targetId;

    public DoorSlot DoorSlot => doorSlot;
}
```

`CommandTarget`은 `DoorSlot`과 같은 오브젝트에 붙여도 된다.

```text
DoorSlot_A
├─ DoorSlot
├─ CommandTarget
├─ ExitTrigger
└─ VisualRoot
```

---

# 11. CommandObjectController

명령 오브젝트 적용을 담당한다.

```csharp
using System.Collections.Generic;
using UnityEngine;

public class CommandObjectController : MonoBehaviour
{
    private readonly Dictionary<string, CommandTarget>
        targets = new();

    private readonly List<DoorSlot>
        changedSlots = new();

    private void Awake()
    {
        RefreshTargets();
    }

    public void RefreshTargets()
    {
        targets.Clear();

        var foundTargets =
            FindObjectsByType<CommandTarget>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

        foreach (var target in foundTargets)
        {
            if (string.IsNullOrWhiteSpace(
                target.TargetId))
            {
                continue;
            }

            if (!targets.TryAdd(
                target.TargetId,
                target))
            {
                Debug.LogWarning(
                    $"[COMMAND] Duplicate TargetId : {target.TargetId}");
            }
        }
    }

    public DoorSlot Apply(
        CommandData command)
    {
        if (command == null)
            return null;

        if (command.ObjectType ==
            CommandObjectType.None)
        {
            return null;
        }

        string targetId =
            GetTargetId(command);

        if (!targets.TryGetValue(
            targetId,
            out var target))
        {
            Debug.LogError(
                $"[COMMAND] Target Missing : {targetId}");

            return null;
        }

        DoorSlot slot =
            target.DoorSlot;

        if (slot == null)
        {
            Debug.LogError(
                $"[COMMAND] DoorSlot Missing : {targetId}");

            return null;
        }

        switch (command.ObjectType)
        {
            case CommandObjectType.ReplaceObject:
                slot.SetCommandVisual(
                    command.Prefab);

                changedSlots.Add(slot);
                return slot;

            case CommandObjectType.DisableObject:
                slot.gameObject.SetActive(false);
                changedSlots.Add(slot);
                return slot;

            case CommandObjectType.EnableObject:
                slot.gameObject.SetActive(true);
                changedSlots.Add(slot);
                return slot;
        }

        return null;
    }

    public void ClearCurrent()
    {
        foreach (var slot in changedSlots)
        {
            if (slot == null)
                continue;

            slot.gameObject.SetActive(true);
            slot.ClearCommandVisual();
        }

        changedSlots.Clear();
    }

    private string GetTargetId(
        CommandData command)
    {
        if (command.UseRandomTarget &&
            command.RandomTargetIds != null &&
            command.RandomTargetIds.Count > 0)
        {
            int index =
                Random.Range(
                    0,
                    command.RandomTargetIds.Count);

            return command.RandomTargetIds[index];
        }

        return command.TargetId;
    }
}
```

출구 슬롯도 `targets`에 포함되므로, 같은 라운드에서 명령 오브젝트 대상으로 다시 선택할 수 있다.

---

# 12. AnomalyController

이상현상은 명령이 적용된 슬롯과 출구 슬롯을 포함해 다시 변경할 수 있다.

```csharp
using System.Collections.Generic;
using UnityEngine;

public class AnomalyController : MonoBehaviour
{
    private readonly Dictionary<string, CommandTarget>
        targets = new();

    private readonly List<DoorSlot>
        changedSlots = new();

    private void Awake()
    {
        RefreshTargets();
    }

    public void RefreshTargets()
    {
        targets.Clear();

        var foundTargets =
            FindObjectsByType<CommandTarget>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

        foreach (var target in foundTargets)
        {
            if (string.IsNullOrWhiteSpace(
                target.TargetId))
            {
                continue;
            }

            targets[target.TargetId] = target;
        }
    }

    public DoorSlot Apply(
        AnomalyData anomaly)
    {
        if (anomaly == null)
            return null;

        RefreshTargets();

        string targetId =
            GetTargetId(anomaly);

        if (!targets.TryGetValue(
            targetId,
            out var target))
        {
            Debug.LogError(
                $"[ANOMALY] Target Missing : {targetId}");

            return null;
        }

        DoorSlot slot =
            target.DoorSlot;

        if (slot == null)
            return null;

        switch (anomaly.Type)
        {
            case AnomalyType.ReplaceObject:
                slot.SetAnomalyVisual(
                    anomaly.Prefab);

                changedSlots.Add(slot);
                return slot;

            case AnomalyType.DisableObject:
                slot.gameObject.SetActive(false);
                changedSlots.Add(slot);
                return slot;

            case AnomalyType.EnableObject:
                slot.gameObject.SetActive(true);
                changedSlots.Add(slot);
                return slot;
        }

        return null;
    }

    public void ClearCurrent()
    {
        foreach (var slot in changedSlots)
        {
            if (slot == null)
                continue;

            slot.gameObject.SetActive(true);
            slot.ClearAnomalyVisual();
        }

        changedSlots.Clear();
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

            return anomaly.RandomTargetIds[index];
        }

        return anomaly.TargetId;
    }
}
```

---

# 13. ExitController

`ExitController`는 미션 결과가 결정된 뒤 일반문 슬롯 하나를 출구로 지정한다.

```csharp
using System.Collections.Generic;
using UnityEngine;

public class ExitController : MonoBehaviour
{
    private readonly List<DoorSlot>
        slots = new();

    private DoorSlot currentExit;

    private void Awake()
    {
        RefreshSlots();
    }

    public void RefreshSlots()
    {
        slots.Clear();

        var foundSlots =
            FindObjectsByType<DoorSlot>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

        slots.AddRange(foundSlots);
    }

    public DoorSlot CreateExit()
    {
        ClearExit();
        RefreshSlots();

        if (slots.Count == 0)
        {
            Debug.LogError(
                "[EXIT] DoorSlot이 없습니다.");

            return null;
        }

        int index =
            Random.Range(
                0,
                slots.Count);

        currentExit =
            slots[index];

        currentExit.SetExit(
            true,
            true);

        Debug.Log(
            $"[EXIT] Exit Created : {currentExit.SlotId}");

        return currentExit;
    }

    public void ClearExit()
    {
        if (currentExit == null)
            return;

        currentExit.SetExit(
            false,
            false);

        currentExit = null;
    }

    public bool IsCurrentExit(
        DoorSlot slot)
    {
        return currentExit == slot;
    }
}
```

---

# 14. ExitTrigger

출구로 지정된 슬롯을 플레이어가 통과했을 때 결과를 확정한다.

```csharp
using UnityEngine;

public class ExitTrigger : MonoBehaviour
{
    [SerializeField]
    private DoorSlot doorSlot;

    private void OnTriggerEnter(
        Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (!doorSlot.IsExit)
            return;

        if (!doorSlot.IsExitAccessible)
            return;

        RoundManager.Instance
            .OnExitEntered(doorSlot);
    }
}
```

---

# 15. JudgeManager

## 15.1 전체 판정

```csharp
public RoundResult Judge(
    RoundData round,
    PlayerDecision decision)
{
    CommandData command =
        round.Command;

    if (decision.IsTimeout &&
        decision.ElapsedTime >=
        command.TimeLimit)
    {
        return JudgeTimeout(command);
    }

    if (round.HasAnomaly)
    {
        return JudgeAnomaly(
            round,
            decision);
    }

    return JudgeNormal(
        round,
        decision);
}
```

---

## 15.2 시간 초과

```csharp
private RoundResult JudgeTimeout(
    CommandData command)
{
    RoundResult result = new();

    if (command.TimeoutResult ==
        TimeoutResult.Success)
    {
        result.IsSuccess = true;
        result.FailType = FailType.None;
    }
    else
    {
        result.IsSuccess = false;
        result.FailType = FailType.Timeout;
    }

    return result;
}
```

---

## 15.3 이상현상 없음

```csharp
private RoundResult JudgeNormal(
    RoundData round,
    PlayerDecision decision)
{
    RoundResult result = new();

    CommandData command =
        round.Command;

    if (command.RuleType ==
        CommandRuleType.DoAction)
    {
        if (decision.Action !=
            command.CorrectAction)
        {
            result.IsSuccess = false;
            result.FailType =
                FailType.WrongCommand;

            return result;
        }

        result.IsSuccess = true;
        result.FailType = FailType.None;

        return result;
    }

    if (command.RuleType ==
        CommandRuleType.AvoidAction)
    {
        if (decision.Action ==
            command.ForbiddenAction)
        {
            result.IsSuccess = false;
            result.FailType =
                FailType.WrongCommand;

            return result;
        }

        // 판정 보류
        result.IsSuccess = false;
        result.FailType = FailType.None;

        return result;
    }

    result.IsSuccess = false;
    result.FailType = FailType.WrongCommand;

    return result;
}
```

---

## 15.4 이상현상 있음

```csharp
private RoundResult JudgeAnomaly(
    RoundData round,
    PlayerDecision decision)
{
    RoundResult result = new();

    if (decision.Action ==
        round.Anomaly.CorrectAction)
    {
        result.IsSuccess = true;
        result.FailType = FailType.None;

        return result;
    }

    if (round.Command.RuleType ==
        CommandRuleType.AvoidAction &&
        decision.Action ==
        round.Command.ForbiddenAction)
    {
        result.IsSuccess = false;
        result.FailType =
            FailType.WrongCommand;

        return result;
    }

    if (round.Command.RuleType ==
        CommandRuleType.DoAction &&
        decision.Action ==
        round.Command.CorrectAction)
    {
        result.IsSuccess = false;
        result.FailType =
            FailType.WrongAction;

        return result;
    }

    result.IsSuccess = false;
    result.FailType =
        FailType.WrongAnomaly;

    return result;
}
```

---

# 16. RoundManager 핵심 흐름

## 16.1 상태 변수

```csharp
private RoundData currentRound;

private PendingRoundResult
    pendingResult =
        PendingRoundResult.Undecided;

private RoundResult pendingJudgeResult;

private float elapsedTime;
private bool isTimerRunning;
private bool isRoundEnded;
```

---

## 16.2 라운드 시작

```csharp
private void StartRound()
{
    anomalyController.ClearCurrent();
    commandObjectController.ClearCurrent();
    exitController.ClearExit();

    currentRound =
        roundGenerator.Generate(currentZone);

    currentRound.HasNote = true;
    currentRound.IsCommandRevealed = false;

    pendingResult =
        PendingRoundResult.Undecided;

    pendingJudgeResult = null;

    elapsedTime = 0f;
    isTimerRunning = false;
    isRoundEnded = false;

    noteSpawner.Spawn();

    roundUI.UpdateRound(
        State.CurrentStep + 1);

    roundUI.UpdateState(
        "명령 확인 전");
}
```

---

## 16.3 노트를 닫을 때

```csharp
public void MarkCommandRead()
{
    if (currentRound == null)
        return;

    if (currentRound.IsCommandRevealed)
        return;

    currentRound.IsCommandRevealed = true;

    commandObjectController.Apply(
        currentRound.Command);

    anomalyController.RefreshTargets();

    anomalyController.Apply(
        currentRound.Anomaly);

    elapsedTime = 0f;
    isTimerRunning = true;

    State.FlowState =
        GameFlowState.Playing;

    roundUI.UpdateState(
        "명령 수행 중");
}
```

이 시점에는 아직 출구를 만들지 않는다.

---

## 16.4 플레이어 행동 제출

```csharp
public void Submit(
    PlayerAction action)
{
    if (currentRound == null)
        return;

    if (isRoundEnded)
        return;

    if (!currentRound.IsCommandRevealed)
        return;

    if (pendingResult !=
        PendingRoundResult.Undecided)
    {
        return;
    }

    PlayerDecision decision = new()
    {
        Action = action,
        ElapsedTime = elapsedTime,
        IsTimeout = false
    };

    RoundResult result =
        judgeManager.Judge(
            currentRound,
            decision);

    // AvoidAction에서 금지 행동이 아닌 경우
    if (!result.IsSuccess &&
        result.FailType ==
        FailType.None)
    {
        return;
    }

    StorePendingResult(result);
}
```

---

## 16.5 행동 결과 저장과 출구 생성

```csharp
private void StorePendingResult(
    RoundResult result)
{
    pendingJudgeResult = result;

    pendingResult =
        result.IsSuccess
            ? PendingRoundResult.Success
            : PendingRoundResult.Fail;

    isTimerRunning = false;

    exitController.CreateExit();

    roundUI.UpdateState(
        result.IsSuccess
            ? "미션 성공 - 출구를 찾으세요"
            : "미션 실패 - 출구를 찾으세요");
}
```

성공과 실패 모두 출구를 생성한다.

---

## 16.6 출구 통과

```csharp
public void OnExitEntered(
    DoorSlot exitSlot)
{
    if (isRoundEnded)
        return;

    if (!exitController
        .IsCurrentExit(exitSlot))
    {
        return;
    }

    if (pendingResult ==
        PendingRoundResult.Undecided)
    {
        return;
    }

    isRoundEnded = true;

    if (pendingResult ==
        PendingRoundResult.Success)
    {
        OnRoundSuccess();
    }
    else
    {
        OnRoundFail(
            pendingJudgeResult);
    }
}
```

---

## 16.7 시간 초과 즉시 처리

```csharp
private void HandleTimeout()
{
    if (isRoundEnded)
        return;

    PlayerDecision decision = new()
    {
        Action = PlayerAction.None,
        ElapsedTime = elapsedTime,
        IsTimeout = true
    };

    RoundResult result =
        judgeManager.Judge(
            currentRound,
            decision);

    isRoundEnded = true;
    isTimerRunning = false;

    if (result.IsSuccess)
    {
        OnRoundSuccess();
    }
    else
    {
        OnRoundFail(result);
    }
}
```

시간 초과에서는 출구를 생성하지 않고 즉시 결과를 처리한다.

---

# 17. 라운드 성공과 실패

## 17.1 성공

```csharp
private void OnRoundSuccess()
{
    State.SuccessCount++;
    State.CurrentStep++;

    StartRound();
}
```

## 17.2 실패

```csharp
private void OnRoundFail(
    RoundResult result)
{
    State.FailedCount++;

    RestartFromFirstRound();
}
```

## 17.3 첫 라운드 복귀

```csharp
private void RestartFromFirstRound()
{
    State.CurrentStep = 0;
    State.SuccessCount = 0;

    StartRound();
}
```

---

# 18. 예시 시나리오

## 18.1 30초 동안 뛰지 마시오

```text
노트 닫음
↓
타이머 시작
↓
다른 행동
→ 무시
↓
Run 입력
→ 실패 결과 저장
→ 출구 생성
→ 출구 통과
→ 1라운드 복귀
```

30초 동안 뛰지 않은 경우:

```text
30초 경과
→ 시간 초과 성공
→ 즉시 다음 라운드
```

---

## 18.2 붉은 문은 열지 마시오

```text
명령 외형 적용
→ 일반문 하나가 붉은 문으로 변경

이상현상 없음
→ 흰색 출구 또는 정상 출구를 선택하면 성공 결과 저장

붉은 문을 열면
→ 실패 결과 저장
→ 출구 생성
→ 출구 통과 시 1라운드 복귀
```

이상현상 예시:

```text
EXIT가 붙은 붉은 문
→ 이상현상 정답 행동에 따라 판정

초록 문 등장
→ 초록 문을 여는 행동이 이상현상 정답
```

---

# 19. 디버그 도구

디버그 패널에서 다음 기능을 제공하는 것이 좋다.

```text
현재 RoundData 출력
현재 Command 출력
현재 Anomaly 출력
현재 PendingRoundResult 출력
타이머 시작/정지
강제 성공
강제 실패
출구 강제 생성
출구 슬롯 ID 출력
명령 오브젝트 강제 적용
이상현상 강제 적용
모든 슬롯 초기화
```

---

# 20. 폴더 구조

```text
Assets/Scripts
├─ Core
│  ├─ GameState.cs
│  ├─ GameFlowState.cs
│  └─ PendingRoundResult.cs
│
├─ RoundSystem
│  ├─ RoundManager.cs
│  ├─ RoundGenerator.cs
│  └─ RoundData.cs
│
├─ CommandSystem
│  ├─ CommandData.cs
│  ├─ CommandRuleType.cs
│  ├─ CommandObjectType.cs
│  ├─ CommandObjectController.cs
│  └─ CommandTarget.cs
│
├─ AnomalySystem
│  ├─ AnomalyData.cs
│  ├─ AnomalyType.cs
│  └─ AnomalyController.cs
│
├─ ExitSystem
│  ├─ DoorSlot.cs
│  ├─ ExitController.cs
│  └─ ExitTrigger.cs
│
├─ JudgeSystem
│  ├─ JudgeManager.cs
│  ├─ RoundResult.cs
│  ├─ PlayerDecision.cs
│  ├─ PlayerAction.cs
│  ├─ TimeoutResult.cs
│  └─ FailType.cs
│
├─ Interaction
│  ├─ IInteractable.cs
│  ├─ PlayerInteractor.cs
│  └─ ActionTrigger.cs
│
├─ NoteSystem
│  ├─ NoteObject.cs
│  └─ NoteSpawner.cs
│
├─ UI
│  ├─ CommandPanelUI.cs
│  └─ RoundUI.cs
│
├─ Statistics
│  └─ StatisticsManager.cs
│
└─ Debug
   ├─ StoryDebugPanel.cs
   └─ RoundDebugPanel.cs
```

---

# 21. 구현 순서

1. `PendingRoundResult` 추가
2. `DoorSlot` 구현
3. 씬의 일반문을 `DoorSlot` 구조로 변경
4. `ExitTrigger` 구현
5. `ExitController` 구현
6. `CommandObjectController`를 슬롯 외형 변경 방식으로 수정
7. `AnomalyController`를 슬롯 외형 변경 방식으로 수정
8. `RoundManager.Submit()`을 결과 저장 방식으로 수정
9. `RoundManager.OnExitEntered()` 구현
10. 시간 초과 즉시 처리 연결
11. 라운드 종료 복구 테스트
12. 디버그 패널 연결

---

# 22. 최종 성공 기준

- 노트를 닫기 전에는 명령과 이상현상이 시작되지 않는다.
- 명령 오브젝트가 지정된 문 슬롯에 적용된다.
- 이상현상이 명령 오브젝트와 출구까지 다시 변형할 수 있다.
- 외형이 변경되어도 출구 기능은 유지된다.
- 행동 성공 시 출구가 생성된다.
- 행동 실패 시에도 출구가 생성된다.
- 출구 통과 시 저장된 성공 또는 실패가 처리된다.
- 시간 초과는 즉시 처리된다.
- 실패 시 첫 라운드로 돌아간다.
- 성공 시 다음 라운드로 이동한다.
- 라운드가 끝나면 모든 문 슬롯이 기본 상태로 복구된다.
- 이전에 출구였던 슬롯도 다음 라운드에서 다시 선택될 수 있다.
