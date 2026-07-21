using UnityEngine;

public class ProximityDoorPrefabChanger : MonoBehaviour
{
    [Header("Door")]
    [SerializeField] private GameObject closedDoorRoot;
    [SerializeField] private GameObject openedDoorPrefab;

    [Header("Spawn")]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform openedDoorParent;

    [Header("Trigger")]
    [SerializeField] private string playerTag = "Player";

    private GameObject spawnedOpenedDoor;
    private bool hasChanged;

    private void Reset()
    {
        MeshCollider col = GetComponent<MeshCollider>();
        if (col != null)
        {
            col.isTrigger = true;
        }

        if (closedDoorRoot == null && transform.parent != null)
        {
            closedDoorRoot = transform.parent.gameObject;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasChanged)
            return;

        if (!other.CompareTag(playerTag))
            return;

        ChangeToOpenedDoor();
    }

    public void ChangeToOpenedDoor()
    {
        if (hasChanged)
            return;

        if (openedDoorPrefab == null)
        {
            Debug.LogWarning("Opened Door Prefab이 비어있습니다.");
            return;
        }

        hasChanged = true;

        Transform source = spawnPoint != null ? spawnPoint : closedDoorRoot.transform;
        Transform parent = openedDoorParent != null ? openedDoorParent : closedDoorRoot.transform.parent;

        spawnedOpenedDoor = Instantiate(
            openedDoorPrefab,
            source.position,
            source.rotation,
            parent
        );

        closedDoorRoot.SetActive(false);
    }

    public void ResetDoor()
    {
        if (spawnedOpenedDoor != null)
        {
            Destroy(spawnedOpenedDoor);
            spawnedOpenedDoor = null;
        }

        hasChanged = false;

        if (closedDoorRoot != null)
        {
            closedDoorRoot.SetActive(true);
        }
    }
}