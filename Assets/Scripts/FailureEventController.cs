using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class FailureEventController : MonoBehaviour
{
    [Header("Failure Event")]
    [SerializeField]
    private GameObject failureEventPrefab;

    [SerializeField]
    private Transform failureEventSpawnPoint;

    [SerializeField]
    [Min(0.1f)]
    private float failureEventDuration = 3f;

    [Header("Player Input")]
    [SerializeField]
    private PlayerInput playerInput;

    private GameObject currentFailureEvent;
    private Coroutine failureRoutine;


    [SerializeField]
    private Transform failureEventTeleportPoint;
    [Header("Teleport")]
    [SerializeField]
    private Transform player;
    public bool IsPlaying =>
        failureRoutine != null;

    public bool TryPlay(
        Action onCompleted)
    {
        if (failureRoutine != null)
        {
            Debug.LogWarning(
                "[FAILURE EVENT] 실패 연출이 이미 실행 중입니다.");

            return false;
        }

        if (failureEventPrefab == null)
        {
            Debug.LogError(
                "[FAILURE EVENT] FailureEventPrefab이 없습니다.");

            return false;
        }

        if (failureEventSpawnPoint == null)
        {
            Debug.LogError(
                "[FAILURE EVENT] FailureEventSpawnPoint가 없습니다.");

            return false;
        }

        failureRoutine =
            StartCoroutine(
                PlayRoutine(onCompleted));

        return true;
    }

    private IEnumerator PlayRoutine(
    Action onCompleted)
    {
        SetPlayerInputEnabled(false);

        currentFailureEvent =
            Instantiate(
                failureEventPrefab,
                failureEventSpawnPoint.position,
                failureEventSpawnPoint.rotation);

        Debug.Log(
            $"[FAILURE EVENT] 실패 연출 시작. " +
            $"Duration={failureEventDuration}");

        yield return new WaitForSecondsRealtime(
            failureEventDuration);

        ClearFailureEvent();


        failureRoutine = null;

        // 텔레포트가 끝난 뒤 첫 라운드 재시작
        onCompleted?.Invoke();

        // 라운드 준비가 끝난 뒤 입력 복구
        SetPlayerInputEnabled(true);

        Debug.Log(
            "[FAILURE EVENT] 실패 연출 종료");
        SceneManager.LoadScene("exit_back_test");
    }
    [ContextMenu("시작지점TP")]
    private void TeleportPlayer()
    {
        if (player == null)
        {
            Debug.LogError(
                "[TP] Player가 연결되지 않았습니다.");

            return;
        }

        if (failureEventTeleportPoint == null)
        {
            Debug.LogError(
                "[TP] FailureEventTeleportPoint가 연결되지 않았습니다.");

            return;
        }

        Debug.Log(
            $"[TP BEFORE] " +
            $"Position={player.position}, " +
            $"Rotation={player.rotation.eulerAngles}");

        player.SetPositionAndRotation(
            failureEventTeleportPoint.position,
            failureEventTeleportPoint.rotation);

        Debug.Log(
            $"[TP AFTER] " +
            $"Position={player.position}, " +
            $"Rotation={player.rotation.eulerAngles}");
    }

    private void SetPlayerInputEnabled(
        bool isEnabled)
    {
        if (playerInput == null)
        {
            Debug.LogWarning(
                "[FAILURE EVENT] PlayerInput이 연결되지 않았습니다.");

            return;
        }

        if (isEnabled)
        {
            playerInput.ActivateInput();
        }
        else
        {
            playerInput.DeactivateInput();
        }
    }


    private void ClearFailureEvent()
    {
        if (currentFailureEvent == null)
            return;

        Destroy(currentFailureEvent);
        currentFailureEvent = null;
    }

    public void ForceStop()
    {
        if (failureRoutine != null)
        {
            StopCoroutine(failureRoutine);
            failureRoutine = null;
        }

        ClearFailureEvent();
        SetPlayerInputEnabled(true);
    }

    private void OnDisable()
    {
        if (failureRoutine == null &&
            currentFailureEvent == null)
        {
            return;
        }

        ForceStop();
    }

    [ContextMenu("Test Failure Event")]
    private void TestFailureEvent()
    {
        TryPlay(
            () =>
            {
                Debug.Log(
                    "[FAILURE EVENT TEST] 완료 콜백 실행");
            });
    }
}