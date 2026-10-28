using TMPro;
using UnityEngine;

public class SummaryStepRow : MonoBehaviour
{
    [SerializeField] private TMP_Text stepNameText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text pointsText;

    public void Setup(
        string stepName,
        float duration,
        int points)
    {
        stepNameText.text = stepName;

        timeText.text =
            duration.ToString("F2") + "s";

        pointsText.text =
            "+" + points;
    }
}