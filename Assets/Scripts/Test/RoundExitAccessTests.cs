
using UnityEngine.Assertions;

public class RoundExitAccessTests
{
    
    public void PlayingState_CannotUseExit()
    {
        Assert.IsFalse(
            RoundExitAccess.CanUseExit(
                RoundProgressState.Playing));
    }

    
    public void ClearedState_CanUseExit()
    {
        Assert.IsTrue(
            RoundExitAccess.CanUseExit(
                RoundProgressState.Cleared));
    }

    
    public void FailedState_CannotUseExit()
    {
        Assert.IsFalse(
            RoundExitAccess.CanUseExit(
                RoundProgressState.Failed));
    }

    
    public void EndingState_CannotUseExit()
    {
        Assert.IsFalse(
            RoundExitAccess.CanUseExit(
                RoundProgressState.Ending));
    }
}