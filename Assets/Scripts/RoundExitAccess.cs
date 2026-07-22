public static class RoundExitAccess
{
    public static bool CanUseExit(
        RoundProgressState state)
    {
        return state ==
               RoundProgressState.Cleared;
    }
}