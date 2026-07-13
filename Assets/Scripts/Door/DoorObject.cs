using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorObject : MonoBehaviour ,IInteractable
{
    public PlayerAction playerAction = PlayerAction.Escape;
    public RoundManager roundManager;
    public void Interact()
    {
        Debug.Log("»ó¿ëÀÛ¿ëµÊ" + playerAction.ToString());
        roundManager.Submit(playerAction);
    }

    // Start is called before the first frame update
    void Awake()
    {
        roundManager = FindAnyObjectByType<RoundManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
