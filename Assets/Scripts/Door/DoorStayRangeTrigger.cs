using UnityEngine;

public class DoorStayRangeTrigger : MonoBehaviour
{
    [SerializeField]
    private BloodyDoorObject targetDoor;

    [SerializeField]
    private string playerTag = "Player";

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag))
            return;

        if (targetDoor == null)
            return;

        targetDoor.PlayerEnterRange();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag))
            return;

        if (targetDoor == null)
            return;

        targetDoor.PlayerExitRange();
    }
}