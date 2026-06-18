using UnityEngine;

[CreateAssetMenu(
    menuName = "Game/Conditions/Step Condition")]
public class StepConditionData : ConditionData
{
    public int RequiredStep;

    public override bool Check(GameState state)
    {
        return state.CurrentStep >= RequiredStep;
    }
}