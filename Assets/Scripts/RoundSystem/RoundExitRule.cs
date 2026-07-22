public static class RoundExitRule
{
    public static bool CanUseExit(
        RoundProgressState progressState,
        CommandExitMode exitMode,
        bool isCommandRevealed)
    {
        // 일반 커맨드의 성공이 이미 확정된 상태
        if (progressState ==
            RoundProgressState.Cleared)
        {
            return true;
        }

        // 실패나 엔딩 상태에서는 절대 사용 불가
        if (progressState !=
            RoundProgressState.Playing)
        {
            return false;
        }

        // 노트를 아직 읽지 않았다면 사용 불가
        if (!isCommandRevealed)
        {
            return false;
        }

        // Playing 상태에서 사용할 수 있는 것은
        // 명령 시작 출구뿐이다.
        return exitMode ==
               CommandExitMode.OnCommandStart;
    }
}