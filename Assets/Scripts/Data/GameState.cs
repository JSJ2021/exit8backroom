    using System.Collections.Generic;

public class GameState
{
    public int CurrentStep;

    public int SuccessCount;

    public int FailedCount;

    private HashSet<string> flags = new();

    public GameFlowState FlowState =
        GameFlowState.Playing;

    public void AddFlag(string flag)
    {
        flags.Add(flag);
    }

    public bool HasFlag(string flag)
    {
        return flags.Contains(flag);
    }

    public void RemoveFlag(string flag)
    {
        flags.Remove(flag);
    }

    public HashSet<string> GetFlags()
    {
        return new HashSet<string>(flags);
    }
}