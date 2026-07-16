# DoorSlot 2단계 구현 메모

## 범위

이 문서는 `Docs/CommandAnomalyArchitecture.md`의 구현 순서 중 2단계에
해당하는 내용을 정리한다.

2단계는 고정된 문 슬롯 구조만 추가한다.

- `DoorSlot`
- `CommandTarget.DoorSlot`

처음 2단계 구현에서는 명령 적용, 이상현상 적용, 출구 생성, 라운드 판정,
Scene, Prefab 변경을 포함하지 않았다.

이후 수동 설정 요청에 따라 `Door_B_Grp` 프리팹과 `Door.unity` 씬에는
`DoorSlot` 연결 설정만 추가했다.

## 구현 파일

### `Assets/Scripts/Door/DoorSlot.cs`

`DoorSlot`은 문 기능과 문 외형을 분리한다.

`DoorSlot`이 보관하는 값은 다음과 같다.

- `SlotId`
- `IsExit`
- `IsExitAccessible`
- 기본 외형 프리팹
- 출구 외형 프리팹
- 명령 외형 프리팹
- 이상현상 외형 프리팹

외형 우선순위는 다음과 같다.

```text
이상현상 외형
> 명령 외형
> 출구 외형
> 기본 외형
```

이 우선순위는 설계 문서와 같다.

### `Assets/Scripts/Id/CommandTarget.cs`

`CommandTarget`은 이제 다음 값을 노출한다.

- `TargetId`
- `DoorSlot`

기존 public `TargetId` 필드는 private `targetId` 필드로 바뀌었다.
기존 Scene과 Prefab에 저장된 값을 유지하기 위해
`[FormerlySerializedAs("TargetId")]`를 사용한다.

이 방식은 기존 직렬화 값을 유지하면서 외부에는 읽기 전용 프로퍼티만
노출한다.

## 발견한 에러

2단계 구현 중 아래 EditMode 테스트 어셈블리가 추가되었다.

```text
Assets/Tests/EditMode/EditModeTests.asmdef
Assets/Tests/EditMode/DoorSlotTests.cs
```

Unity는 이 테스트 어셈블리를 별도 어셈블리로 컴파일했고, 현재 프로젝트의
기본 런타임 어셈블리에 있는 스크립트를 볼 수 없었다.

Unity 로그의 에러는 다음과 같았다.

```text
error CS0246: The type or namespace name 'DoorSlot' could not be found
error CS0246: The type or namespace name 'CommandTarget' could not be found
```

원인은 `DoorSlot` 또는 `CommandTarget` 구현이 아니라 테스트 어셈블리
경계였다.

## 수정 내용

깨진 `Assets/Tests/EditMode` 테스트 어셈블리를 제거했다.

테스트 어셈블리가 참조할 수 있는 런타임 asmdef가 생기기 전까지,
런타임 스크립트를 직접 참조하는 EditMode 테스트 asmdef를 추가하지 않는다.

현재 프로젝트처럼 런타임 스크립트가 기본 어셈블리에 있는 상태에서는,
이 단계의 검증은 Unity의 일반 스크립트 컴파일을 기준으로 한다.

## Scene / Prefab 설정

`Assets/Prefabs/Environment/LoafbrrAssets/Interiors_A/prefabs/Door/Door_B_Grp.prefab`
에 `DoorSlot` 컴포넌트를 추가했다.

기존 `CommandTarget`은 같은 프리팹 안의 `DoorSlot`을 참조한다.

`Assets/Scenes/Demo/Door.unity`에 배치된 `Door_B_Grp` 인스턴스 25개에는
기존 `CommandTarget.TargetId`와 같은 값으로 `DoorSlot.slotId` override를
추가했다. Unity 직렬화 경로에서는 `CommandTarget`의 내부 필드명인
`targetId`가 사용된다.

예시:

```text
CommandTarget.TargetId = Door_10
DoorSlot.slotId = Door_10
```

현재 문 프리팹은 이미 보이는 문 외형 자체이므로, 중복 생성 방지를 위해
아래 값은 아직 비워 둔다.

- `visualRoot`
- `defaultVisualPrefab`
- `exitVisualPrefab`

이 세 값은 씬의 문 구조를 `빈 슬롯 + VisualRoot + 외형 프리팹` 형태로
전환하는 단계에서 설정한다.

## 후속 작업

나중에 자동화 테스트가 필요하면 먼저 게임 런타임 스크립트용 asmdef를
만든다. 그 다음 해당 런타임 asmdef를 참조하는 EditMode 테스트 asmdef를
만든다.
