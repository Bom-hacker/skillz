using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoutineCardUI : MonoBehaviour
{
    public Button headerButton;      // Tippen klappt die Aufgaben auf und zu
    public TMP_Text nameText;
    public TMP_Text scheduleText;
    public TMP_Text countText;       // z. B. "1/3"
    public RectTransform chevron;    // Pfeil, zeigt zugeklappt nach rechts
    public Transform tasksContainer;
    public CanvasGroup group;

    public Color openColor = new Color(0.65f, 0.2f, 0.2f);
    public Color doneColor = new Color(0.13f, 0.45f, 0.32f);

    public bool IsExpanded { get { return tasksContainer.gameObject.activeSelf; } }

    public void Setup(RoutineData routine, bool available)
    {
        nameText.text = routine.name;
        scheduleText.text = RoutineUtil.ScheduleText(routine);

        countText.text = RoutineUtil.DoneCount(routine) + "/" + routine.tasks.Count;
        countText.color = RoutineUtil.IsRoutineDone(routine) ? doneColor : openColor;

        group.alpha = available ? 1f : 0.5f; // heute nicht dran: ausgegraut
        headerButton.interactable = available;
    }

    public void SetExpanded(bool expanded)
    {
        tasksContainer.gameObject.SetActive(expanded);
        if (chevron != null) chevron.localRotation = Quaternion.Euler(0f, 0f, expanded ? -90f : 0f);
    }
}