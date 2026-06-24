using TMPro;
using UnityEngine;

public class RoundUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text roundText;

    private void Awake()
    {
        roundText = GetComponent<TMP_Text>();
    }

    public void UpdateRound(
        int round)
    {
        if(roundText  == null)
        {
            Debug.LogError("Round Text is not assigned in the inspector.");
            return;
        }

        roundText.text =
            $"{round}Day";
    }
}