using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonObject : MonoBehaviour , IInteractable
{

    RoundManager roundManager;
    public float waitTime = 0.5f;
    public MeshRenderer meshRenderer;
    public PlayerAction playerAction = PlayerAction.None;
    private void Awake()
    {
        roundManager = FindAnyObjectByType<RoundManager>();
        meshRenderer = GetComponent<MeshRenderer>();
    }

    public void Interact()
    {
        roundManager.Submit(playerAction);
        StartCoroutine(WaitAndSubmit(waitTime));
    }
    IEnumerator WaitAndSubmit(float waitTime)
    {
        meshRenderer.enabled = false;
        yield return new WaitForSeconds(waitTime);
        meshRenderer.enabled = true;
    }
}
