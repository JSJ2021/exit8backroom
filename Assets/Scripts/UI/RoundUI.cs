using TMPro;
using UnityEngine;

public class RoundUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text roundText;
    [SerializeField]
    private TMP_Text timerText;

    public void UpdateTimer(float remainingTime)
    {
        int displayTime =
            Mathf.CeilToInt(
                Mathf.Max(0f, remainingTime));

        timerText.text =
            $"Time : {displayTime}";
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