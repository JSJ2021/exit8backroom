using System.Collections;
using UnityEngine;

/// <summary>
/// Handles the runtime behavior of the command:
/// "Stop when the 2-second beep is heard."
///
/// Real beep:
/// - Allows a short reaction grace period.
/// - Any actual position change after the grace period submits a violation.
/// - Remaining still until the signal ends submits success.
///
/// Fake beep anomaly:
/// - Waits until the player is actually moving before playing.
/// - Remaining still for the configured duration submits an anomaly violation.
/// - Continuing to move until the signal ends submits anomaly success.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public sealed class BeepCommandController : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip realBeepClip;
    [SerializeField] private AudioClip fakeBeepClip;

    [Header("Fake Beep Identification")]
    [Tooltip("Assign the exact AnomalyData asset that represents the fake beep.")]
    [SerializeField] private AnomalyData fakeBeepAnomaly;

    [Header("Player")]
    [SerializeField] private Transform player;
    [SerializeField] private string playerTag = "Player";

    [Header("Timing")]
    [Min(0.01f)]
    [SerializeField] private float signalDuration = 2f;

    [Min(0f)]
    [SerializeField] private float realBeepGraceTime = 0.2f;

    [Min(0.01f)]
    [SerializeField] private float fakeBeepStopDuration = 0.5f;

    [Header("Movement Detection")]
    [Tooltip("Position change smaller than this is treated as physics jitter.")]
    [Min(0.0001f)]
    [SerializeField] private float positionThreshold = 0.005f;

    [Tooltip("Minimum per-frame movement required before a fake beep may begin.")]
    [Min(0.0001f)]
    [SerializeField] private float fakeBeepStartMovementThreshold = 0.01f;

    private RoundData round;
    private Coroutine monitoringCoroutine;
    private bool hasSubmitted;
    private bool isCancelled;
    RoundManager roundManager;

    private void Awake()
    {
        roundManager = FindAnyObjectByType<RoundManager>();
        if(roundManager == null)
        {
            Debug.LogWarning("[BeepCommandController Error]roundManager Null");
        }
    }
    private void Reset()
    {
        audioSource = GetComponent<AudioSource>();
    }

    /// <summary>
    /// Supplies the active round and starts monitoring on the next frame.
    /// Starting on the next frame lets RoundManager finish applying the
    /// command object, anomaly object, and timer state first.
    /// </summary>
    public void Initialize(RoundData activeRound)
    {
        StopMonitoring();

        round = activeRound;
        hasSubmitted = false;
        isCancelled = false;

        if (round == null)
        {
            Debug.LogError("[BEEP] RoundData is null.", this);
            return;
        }

        if (!TryResolvePlayer())
        {
            return;
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        monitoringCoroutine = StartCoroutine(RunSignalNextFrame());
    }

    public void StopMonitoring()
    {
        isCancelled = true;

        if (monitoringCoroutine != null)
        {
            StopCoroutine(monitoringCoroutine);
            monitoringCoroutine = null;
        }

        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }

    private IEnumerator RunSignalNextFrame()
    {
        yield return null;

        if (isCancelled || hasSubmitted)
        {
            yield break;
        }

        if (IsFakeBeepRound())
        {
            yield return RunFakeBeep();
        }
        else
        {
            yield return RunRealBeep();
        }

        monitoringCoroutine = null;
    }

    private IEnumerator RunRealBeep()
    {
        Debug.Log("[BEEP] Real beep started.", this);
        PlayClip(realBeepClip, "real");

        float elapsed = 0f;
        Vector3 previousPosition = player.position;

        while (elapsed < signalDuration)
        {
            if (isCancelled || hasSubmitted)
            {
                yield break;
            }

            yield return null;

            float deltaTime = Time.deltaTime;
            elapsed += deltaTime;

            Vector3 currentPosition = player.position;

            // Movement during the reaction window is allowed. Resetting the
            // reference position here prevents grace-period movement from
            // being counted after the grace ends.
            if (elapsed <= realBeepGraceTime)
            {
                previousPosition = currentPosition;
                continue;
            }

            if (HasMoved(previousPosition, currentPosition, positionThreshold))
            {
                SubmitOnce(PlayerAction.MoveDuringRealBeep);
                yield break;
            }

            previousPosition = currentPosition;
        }

        SubmitOnce(PlayerAction.StopOnRealBeep);
    }

    private IEnumerator RunFakeBeep()
    {
        Debug.Log("[BEEP] Waiting for player movement before fake beep.", this);

        Vector3 previousPosition = player.position;

        // The fake signal is only allowed to begin while the player is
        // actually moving. Input alone is intentionally not used.
        while (!isCancelled && !hasSubmitted)
        {
            yield return null;

            Vector3 currentPosition = player.position;

            if (HasMoved(
                previousPosition,
                currentPosition,
                fakeBeepStartMovementThreshold))
            {
                previousPosition = currentPosition;
                break;
            }

            previousPosition = currentPosition;
        }

        if (isCancelled || hasSubmitted)
        {
            yield break;
        }

        Debug.Log("[BEEP] Fake beep started while player was moving.", this);
        PlayClip(fakeBeepClip, "fake");

        float elapsed = 0f;
        float stationaryTime = 0f;

        while (elapsed < signalDuration)
        {
            if (isCancelled || hasSubmitted)
            {
                yield break;
            }

            yield return null;

            float deltaTime = Time.deltaTime;
            elapsed += deltaTime;

            Vector3 currentPosition = player.position;
            bool moved = HasMoved(
                previousPosition,
                currentPosition,
                positionThreshold);

            if (moved)
            {
                stationaryTime = 0f;
            }
            else
            {
                stationaryTime += deltaTime;

                if (stationaryTime >= fakeBeepStopDuration)
                {
                    SubmitOnce(PlayerAction.StopOnFakeBeep);
                    yield break;
                }
            }

            previousPosition = currentPosition;
        }

        SubmitOnce(PlayerAction.IgnoreFakeBeep);
    }

    private bool IsFakeBeepRound()
    {
        return round.HasAnomaly &&
               fakeBeepAnomaly != null &&
               round.Anomaly == fakeBeepAnomaly;
    }

    private bool TryResolvePlayer()
    {
        if (player != null)
        {
            return true;
        }

        GameObject playerObject = GameObject.FindGameObjectWithTag(playerTag);

        if (playerObject == null)
        {
            Debug.LogError(
                $"[BEEP] Player with tag '{playerTag}' was not found.",
                this);
            return false;
        }

        player = playerObject.transform;
        return true;
    }

    private static bool HasMoved(
        Vector3 previousPosition,
        Vector3 currentPosition,
        float threshold)
    {
        return Vector3.Distance(previousPosition, currentPosition) >= threshold;
    }

    private void PlayClip(AudioClip clip, string clipType)
    {
        if (audioSource == null)
        {
            Debug.LogError(
                $"[BEEP] AudioSource is missing. {clipType} beep judging will continue.",
                this);
            return;
        }

        if (clip == null)
        {
            Debug.LogError(
                $"[BEEP] {clipType} beep AudioClip is missing. Judging will continue.",
                this);
            return;
        }

        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.Play();
    }

    private void SubmitOnce(PlayerAction action)
    {
        if (hasSubmitted || isCancelled)
        {
            return;
        }

        hasSubmitted = true;

        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }

        if (roundManager == null)
        {
            Debug.LogError("[BEEP] RoundManager.Instance is null.", this);
            return;
        }

        Debug.Log($"[BEEP] Submit: {action}", this);
        roundManager.Submit(action);
    }

    private void OnDisable()
    {
        StopMonitoring();
    }

    private void OnDestroy()
    {
        StopMonitoring();
    }
}
