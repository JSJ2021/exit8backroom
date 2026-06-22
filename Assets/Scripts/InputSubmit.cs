using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputSubmit : MonoBehaviour
{
    public KeyCode submitKey = KeyCode.None;
    public PlayerAction playerAction = PlayerAction.None;
    public RoundManager roundManager;
    // Start is called before the first frame update
    void Awake()
    {
        roundManager = FindAnyObjectByType<RoundManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(submitKey))
        {
            if(roundManager == null)
            {
                Debug.LogError("RoundManager is not assigned.");
                return;
            }
            if(playerAction == PlayerAction.None)
            {
                Debug.LogError("PlayerAction is not assigned.");
                return;
            }
            roundManager.Submit(playerAction);
        }
    }
}
