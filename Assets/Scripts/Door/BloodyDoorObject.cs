using System.Collections;
using UnityEngine;

public class BloodyDoorObject :
    MonoBehaviour,
    IInteractable
{
    [Header("Stay Condition")]
    [SerializeField]
    private float requiredStayTime = 3f;

    [SerializeField]
    private bool resetTimerWhenPlayerLeaves = true;

    [Header("Handle Visual")]
    [SerializeField]
    private Renderer handleRenderer;

    [SerializeField]
    private Material bloodyHandleMaterial;

    [SerializeField]
    private int materialIndex = 0;

    [Header("Animation")]
    [SerializeField]
    private Animator handleAnimator;

    [SerializeField]
    private string bloodyTriggerName = "BecomeBloody";

    [Header("Sound")]
    [SerializeField]
    private AudioSource audioSource;

    [SerializeField]
    private AudioClip bloodySound;

    [Header("Interaction")]
    [SerializeField]
    private bool oneTimeOnly = true;

    [SerializeField]
    private RoundManager roundManager;

    private bool isPlayerInside;
    private bool canInteract;
    private bool isUsed;
    private bool isRevealed;

    private Coroutine stayCoroutine;

    private void Awake()
    {
        roundManager = FindAnyObjectByType<RoundManager>();
    }

    public void PlayerEnterRange()
    {
        if (isRevealed)
            return;

        isPlayerInside = true;

        if (stayCoroutine == null)
        {
            stayCoroutine = StartCoroutine(StayTimerRoutine());
        }
    }

    public void PlayerExitRange()
    {
        isPlayerInside = false;

        if (resetTimerWhenPlayerLeaves && !isRevealed)
        {
            if (stayCoroutine != null)
            {
                StopCoroutine(stayCoroutine);
                stayCoroutine = null;
            }
        }
    }

    private IEnumerator StayTimerRoutine()
    {
        float timer = 0f;

        while (timer < requiredStayTime)
        {
            if (!isPlayerInside && resetTimerWhenPlayerLeaves)
            {
                stayCoroutine = null;
                yield break;
            }

            timer += Time.deltaTime;
            yield return null;
        }

        RevealBloodyHandle();

        stayCoroutine = null;
    }

    private void RevealBloodyHandle()
    {
        if (isRevealed)
            return;

        isRevealed = true;
        canInteract = true;

        ChangeHandleMaterial();
        PlayHandleAnimation();
        PlaySound();

        Debug.Log("문 손잡이가 피 묻은 손잡이로 변했습니다. 이제 상호작용 가능합니다.");
    }

    private void ChangeHandleMaterial()
    {
        if (handleRenderer == null)
            return;

        if (bloodyHandleMaterial == null)
            return;

        Material[] materials = handleRenderer.materials;

        if (materialIndex < 0 || materialIndex >= materials.Length)
            return;

        materials[materialIndex] = bloodyHandleMaterial;
        handleRenderer.materials = materials;
    }

    private void PlayHandleAnimation()
    {
        if (handleAnimator == null)
            return;

        handleAnimator.SetTrigger(bloodyTriggerName);
    }

    private void PlaySound()
    {
        if (audioSource == null)
            return;

        if (bloodySound == null)
            return;

        audioSource.PlayOneShot(bloodySound);
    }

    public void Interact()
    {
        if (!canInteract)
        {
            Debug.Log("아직 이 문은 상호작용할 수 없습니다.");
            return;
        }

        if (oneTimeOnly && isUsed)
        {
            Debug.Log("이미 사용한 문입니다.");
            return;
        }

        Debug.Log("피 묻은 손잡이 문과 상호작용했습니다.");

        isUsed = true;

        roundManager.Submit(PlayerAction.Anomaly);

        // 여기서 원하는 결과 연결
        // 예시:
        // DoorOpen();
        // RoundManager.Success();
        // RoundManager.Fail();
    }
}