using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewRoutinePopupController : MonoBehaviour
{
    [Header("Routine")]
    public TMP_InputField nameInput;
    public TMP_Dropdown repeatDropdown;   // Reihenfolge: Täglich, Wöchentlich, Monatlich
    public TMP_Dropdown weekdayDropdown;  // Reihenfolge: Montag bis Sonntag
    public TMP_InputField dayOfMonthInput;

    [Header("Aufgabe")]
    public SkillPickerField skillPicker;
    public TMP_Dropdown typeDropdown;     // Reihenfolge: Check, Counter, Timer
    public TMP_InputField targetInput;
    public TMP_InputField xpInput;
    public Button addTaskButton;

    [Header("Schon hinzugefügte Aufgaben")]
    public Transform pendingContainer;
    public PendingTaskRowUI pendingRowPrefab;

    [Header("Buttons")]
    public Button saveButton;
    public Button closeButton;

    // Die Dropdowns werden ueber die Position ausgewertet, die Beschriftung ist frei waehlbar
    private static readonly string[] RepeatValues = { "Daily", "Weekly", "Monthly" };
    private static readonly string[] TypeValues = { "Check", "Counter", "Timer" };

    private readonly List<RoutineTaskData> pendingTasks = new List<RoutineTaskData>();

    void Awake()
    {
        addTaskButton.onClick.AddListener(AddTask);
        saveButton.onClick.AddListener(Save);
        if (closeButton != null) closeButton.onClick.AddListener(() => gameObject.SetActive(false));

        repeatDropdown.onValueChanged.AddListener(_ => UpdateVisibility());
        typeDropdown.onValueChanged.AddListener(_ => UpdateVisibility());
    }

    void OnEnable()
    {
        nameInput.text = "";
        repeatDropdown.SetValueWithoutNotify(0);
        weekdayDropdown.SetValueWithoutNotify(0);
        dayOfMonthInput.text = "";
        ClearTaskFields();
        pendingTasks.Clear();
        RebuildPending();
        UpdateVisibility();
    }

    // Zeigt nur die Felder, die zur Auswahl passen
    private void UpdateVisibility()
    {
        int repeat = repeatDropdown.value;
        weekdayDropdown.gameObject.SetActive(repeat == 1);
        dayOfMonthInput.gameObject.SetActive(repeat == 2);

        int type = typeDropdown.value;
        targetInput.gameObject.SetActive(type != 0);

        TMP_Text placeholder = targetInput.placeholder as TMP_Text;
        if (placeholder != null)
            placeholder.text = type == 2 ? "Dauer in Stunden, z. B. 2" : "Anzahl, z. B. 3";
    }

    private void ClearTaskFields()
    {
        skillPicker.Clear();
        typeDropdown.SetValueWithoutNotify(0);
        targetInput.text = "";
        xpInput.text = "";
    }

    private void AddTask()
    {
        string skillId = skillPicker.GetSkillId();
        if (string.IsNullOrEmpty(skillId))
        {
            Debug.LogWarning("NewRoutine: Skill nicht gefunden.");
            return;
        }

        int type = typeDropdown.value;
        float target = 1f;

        if (type != 0)
        {
            if (!GoalUtil.TryParse(targetInput.text, out float value) || value <= 0f)
            {
                Debug.LogWarning("NewRoutine: Bitte einen Wert größer 0 eingeben.");
                return;
            }

            // Counter: ganze Anzahl, Timer: Stunden werden in Minuten umgerechnet
            target = type == 1 ? Mathf.Max(1f, Mathf.Round(value)) : value * 60f;
        }

        if (!int.TryParse(xpInput.text, out int xp) || xp < 0) xp = 10; // Standard: 10 XP

        pendingTasks.Add(new RoutineTaskData
        {
            id = "task_" + Guid.NewGuid().ToString("N").Substring(0, 8),
            skillId = skillId,
            type = TypeValues[type],
            target = target,
            progress = 0f,
            timerStartUtc = "",
            xp = xp
        });

        ClearTaskFields();
        UpdateVisibility();
        RebuildPending();
    }

    private void RebuildPending()
    {
        foreach (Transform child in pendingContainer)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        foreach (RoutineTaskData task in pendingTasks)
        {
            PendingTaskRowUI row = Instantiate(pendingRowPrefab, pendingContainer);

            SkillNodeData skill = SkillUtil.Find(task.skillId);
            string skillName = skill != null ? skill.name : "?";
            row.label.text = skillName + " - " + Describe(task) + " - " + task.xp + " XP";

            RoutineTaskData captured = task;
            row.removeButton.onClick.AddListener(() =>
            {
                pendingTasks.Remove(captured);
                RebuildPending();
            });
        }
    }

    private static string Describe(RoutineTaskData task)
    {
        switch (task.type)
        {
            case "Counter": return Mathf.RoundToInt(task.target) + "x";
            case "Timer": return RoutineUtil.FormatTarget(task.target);
            default: return "Check";
        }
    }

    private void Save()
    {
        if (string.IsNullOrWhiteSpace(nameInput.text))
        {
            Debug.LogWarning("NewRoutine: Bitte einen Namen eingeben.");
            return;
        }

        if (pendingTasks.Count == 0)
        {
            Debug.LogWarning("NewRoutine: Bitte mindestens eine Aufgabe hinzufügen (Button 'Aufgabe hinzufügen').");
            return;
        }

        int repeat = repeatDropdown.value;
        int dayOfMonth = 1;

        if (repeat == 2 && (!int.TryParse(dayOfMonthInput.text, out dayOfMonth) || dayOfMonth < 1 || dayOfMonth > 31))
        {
            Debug.LogWarning("NewRoutine: Bitte einen Tag zwischen 1 und 31 eingeben.");
            return;
        }

        RoutineData routine = new RoutineData
        {
            id = "routine_" + Guid.NewGuid().ToString("N").Substring(0, 8),
            name = nameInput.text.Trim(),
            repeat = RepeatValues[repeat],
            weekday = (weekdayDropdown.value + 1) % 7, // Montag = 1 ... Sonntag = 0
            dayOfMonth = dayOfMonth,
            isActive = true,
            periodKey = "",
            rewardGiven = false,
            tasks = new List<RoutineTaskData>(pendingTasks)
        };

        // Ist sie heute schon dran, startet der Durchlauf sofort (ohne Zuruecksetzen)
        if (RoutineUtil.IsDue(routine, DateTime.Today))
            routine.periodKey = RoutineUtil.DayKey(DateTime.Today);

        DataManager.Instance.CurrentData.routines.Add(routine);
        DataManager.Instance.SaveData();
        gameObject.SetActive(false);
    }
}