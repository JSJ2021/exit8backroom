# Project Instructions

## Required documents

아키텍처 또는 게임 시스템을 수정하기 전에 다음 문서를 읽는다.

- `Docs/CommandAnomalyArchitecture.md`

설계 문서와 기존 코드가 충돌하면 임의로 결정하지 말고 사용자에게 충돌 내용을 보고한다.

## Unity rules

- Unity C# 프로젝트다.
- 기존 MonoBehaviour와 ScriptableObject 구조를 우선 재사용한다.
- Inspector에서 설정할 데이터는 `[SerializeField]`를 사용한다.
- `FindObjectOfType`과 전역 Singleton의 무분별한 추가를 피한다.
- Scene과 Prefab은 명시적으로 요청받지 않으면 수정하지 않는다.
- 기존 public API를 변경할 경우 영향받는 클래스를 먼저 조사한다.

## Workflow

1. 관련 설계 문서를 읽는다.
2. 현재 구현을 조사한다.
3. 구현 계획을 작성한다.
4. 한 번에 하나의 기능 단위만 구현한다.
5. 변경된 파일과 테스트 방법을 설명한다.