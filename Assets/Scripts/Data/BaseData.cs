using UnityEngine;

public abstract class BaseData : ScriptableObject
{
    [Header("Basic")]
    public string Id;
    public string DisplayName;

    [TextArea]
    public string Description;
}
