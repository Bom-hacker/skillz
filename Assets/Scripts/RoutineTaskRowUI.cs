using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoutineTaskRowUI : MonoBehaviour
{
    public TMP_Text nameText;
    public TMP_Text statusText;
    public Button actionButton;
    public Image actionIcon;
    public Button deleteButton; // optional, kommt mit dem Detail-Popup

    [Header("Symbole")]
    public Sprite iconBox;   // leeres Kästchen (Check, offen)
    public Sprite iconCheck; // Haken (erledigt)
    public Sprite iconPlus;  // Zähler
    public Sprite iconPlay;  // Timer gestoppt
    public Sprite iconStop;  // Timer läuft

    [Header("Farben")]
    public Color normalColor = new Color(0.1f, 0.2f, 0.17f);
    public Color openColor = new Color(0.65f, 0.2f, 0.2f);
    public Color doneColor = new Color(0.13f, 0.45f, 0.32f);

    public void Setup(RoutineTaskData task, bool interactive)
    {
        SkillNodeData skill = SkillUtil.Find(task.skillId);
        nameText.text = skill != null ? skill.name : "(Skill fehlt)";
        actionButton.interactable = interactive;
        UpdateStatus(task);
    }

    // Wird auch jede Sekunde für Timer-Zeilen aufgerufen
    public void UpdateStatus(RoutineTaskData task)
    {
        bool done = RoutineUtil.IsTaskDone(task);

        statusText.text = RoutineUtil.TaskStatusText(task);
        statusText.color = done ? doneColor : openColor;
        nameText.color = done ? doneColor : normalColor;

        Sprite icon;
        switch (task.type)
        {
            case "Counter":
                icon = done ? iconCheck : iconPlus;
                break;
            case "Timer":
                icon = RoutineUtil.IsRunning(task) ? iconStop : (done ? iconCheck : iconPlay);
                break;
            default:
                icon = done ? iconCheck : iconBox;
                break;
        }

        actionIcon.sprite = icon;
        actionIcon.color = done ? doneColor : normalColor;
    }
}