using UnityEngine;
using UnityEngine.SceneManagement;

public class EndingController : MonoBehaviour
{
    [Header("Ending Settings")]
    [SerializeField]
    private GameObject endingPrefab;

    [SerializeField]
    private Transform endingSpawnPoint;

    private GameObject currentEnding;

    public bool IsPlaying =>
        currentEnding != null;
    [ContextMenu("Test Ending")]
    private void TestEnding()
    {
        PlayEnding();
    }
    public void PlayEnding()
    {
        SceneManager.LoadScene("MainManu");
    }

    public void ClearEnding()
    {
        if (currentEnding == null)
            return;

        Destroy(currentEnding);
        currentEnding = null;

        Debug.Log("[ENDING] 엔딩 제거 완료");
    }
}