using UnityEngine;

public class NoteSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject notePrefab;

    [SerializeField]
    private Transform spawnPoint;

    private GameObject currentNote;

    public bool HasNote => currentNote != null;
    [ContextMenu("Do Something")]
    public void Spawn()
    {
        Remove();

        currentNote =
            Instantiate(
                notePrefab,
                spawnPoint.position,
                spawnPoint.rotation);

        Debug.Log("쪽지 생성");
    }

    public void Remove()
    {
        if (currentNote != null)
        {
            Destroy(currentNote);

            currentNote = null;
        }
    }

}