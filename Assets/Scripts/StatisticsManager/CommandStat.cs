using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CommandStat
{
    public string CommandId;

    public int AppearCount;

    public int SuccessCount;

    public int FailCount;

    public float SuccessRate =>
        AppearCount == 0
        ? 0f
        : (float)SuccessCount / AppearCount;
}