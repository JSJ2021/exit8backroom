using UnityEngine;

[CreateAssetMenu(
    fileName = "Command",
    menuName = "Game/Command")]
public class CommandData : BaseData
{
    public PlayerAction CorrectAction;

    public float TimeLimit = 10f;
}
