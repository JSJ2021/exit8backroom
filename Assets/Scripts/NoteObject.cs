using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoteObject : MonoBehaviour
{
    public RoundManager RoundManager;

    public void Interact()
    {
        RoundManager.RevealCommand();
    }
}