using UnityEngine;

public class NoteSpawner : MonoBehaviour
{
    [SerializeField]
    private NoteObject notePrefab;

    [SerializeField]
    private Transform spawnPoint;

    private NoteObject currentNote;

    public bool HasNote => currentNote != null;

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
            Destroy(currentNote.gameObject);

            currentNote = null;
        }
    }
}