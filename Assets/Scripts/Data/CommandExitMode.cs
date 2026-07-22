public enum CommandExitMode
{
    // 기존 방식:
    // 명령을 성공한 뒤 출구 생성
    AfterCommandClear,

    // 노트를 닫고 명령이 시작될 때 출구 생성
    OnCommandStart
}