using UnityEngine;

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
        if (currentEnding != null)
        {
            Debug.LogWarning(
                "[ENDING] 이미 엔딩이 실행 중입니다.");

            return;
        }

        if (endingPrefab == null)
        {
            Debug.LogError(
                "[ENDING] EndingPrefab이 없습니다.");

            return;
        }

        if (endingSpawnPoint == null)
        {
            Debug.LogError(
                "[ENDING] EndingSpawnPoint가 없습니다.");

            return;
        }

        currentEnding =
            Instantiate(
                endingPrefab,
                endingSpawnPoint.position,
                endingSpawnPoint.rotation);

        Debug.Log(
            $"[ENDING] 엔딩 생성 완료: {endingPrefab.name}");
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