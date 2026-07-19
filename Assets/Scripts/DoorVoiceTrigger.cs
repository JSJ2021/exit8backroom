using UnityEngine;

public class DoorVoiceTrigger : MonoBehaviour
{
    [Header("사람 목소리")]
    [SerializeField] private AudioSource voiceAudio;

    [Header("설정")]
    [SerializeField] private bool playOnlyOnce = true;
    [SerializeField] private bool stopWhenPlayerLeaves = false;

    private bool hasPlayed;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (playOnlyOnce && hasPlayed)
            return;

        if (voiceAudio == null)
        {
            Debug.LogWarning("Voice AudioSource가 설정되지 않았습니다.");
            return;
        }

        voiceAudio.Play();
        hasPlayed = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (stopWhenPlayerLeaves && voiceAudio != null)
        {
            voiceAudio.Stop();
        }
    }

    public void ResetTrigger()
    {
        hasPlayed = false;

        if (voiceAudio != null)
            voiceAudio.Stop();
    }
}