using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "StoryEvent",
    menuName = "Game/Story Event")]
public class StoryEventData : BaseData
{
    public bool TriggerOnce = true;

    public List<ConditionData> Conditions =
        new();

    public string FlagToSet;
}