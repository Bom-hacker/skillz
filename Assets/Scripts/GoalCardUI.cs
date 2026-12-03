using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GoalCardUI : MonoBehaviour
{
    public Button openButton;
    public TMP_Text nameText;
    public TMP_Text progressText;
    public RectTransform progressFill; // der gruene Balken im grauen Balken

    public Color openColor = new Color(0.65f, 0.2f, 0.2f);
    public Color doneColor = new Color(0.13f, 0.45f, 0.32f);

    public void Setup(GoalData goal)
    {
        nameText.text = goal.name;
        progressText.text = GoalUtil.ProgressText(goal);
        progressText.color = goal.isCompleted ? doneColor : openColor;

        // Balkenbreite ueber den rechten Anker einstellen
        progressFill.anchorMax = new Vector2(GoalUtil.Progress01(goal), 1f);
    }
}