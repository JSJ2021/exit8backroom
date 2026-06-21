using UnityEngine;

[CreateAssetMenu(
    menuName = "Game/Conditions/Flag Condition")]
public class FlagConditionData : ConditionData
{
    public string FlagId;

    public bool MustHave = true;

    public override bool Check(GameState state)
    {
        bool hasFlag =
            state.HasFlag(FlagId);

        return MustHave
            ? hasFlag
            : !hasFlag;
    }
}