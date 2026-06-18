using UnityEngine;

public abstract class ConditionData : ScriptableObject
{
    public abstract bool Check(GameState state);
}