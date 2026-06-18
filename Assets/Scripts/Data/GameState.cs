    using System.Collections.Generic;

public class GameState
{
    public int CurrentStep;

    public int SuccessCount;

    public int FailedCount;

    private HashSet<string> flags = new();

    public void AddFlag(string flag)
    {
        flags.Add(flag);
    }

    public bool HasFlag(string flag)
    {
        return flags.Contains(flag);
    }
}