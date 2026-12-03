using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewGoalPopUpController : MonoBehaviour
{
    public TMP_InputField nameInput;
    public SkillPickerField skillPicker;
    public TMP_InputField targetInput;
    public TMP_InputField unitInput;
    public TMP_InputField timeInput;
    public TMP_Dropdown difficultyDropdown; // Optionen: Easy, Medium, Hard
    public Button saveButton;
    public Button closeButton;

    void Awake()
    {
        saveButton.onClick.AddListener(Save);
        if (closeButton != null) closeButton.onClick.AddListener(() => gameObject.SetActive(false));
    }

    void OnEnable()
    {
        nameInput.text = "";
        skillPicker.Clear();
        targetInput.text = "";
        unitInput.text = "";
        timeInput.text = "";
        difficultyDropdown.value = Mathf.Min(1, difficultyDropdown.options.Count - 1); // Medium
        difficultyDropdown.RefreshShownValue();
    }

    private void Save()
    {
        if (string.IsNullOrWhiteSpace(nameInput.text))
        {
            Debug.LogWarning("NewGoal: Bitte einen Namen eingeben.");
            return;
        }

        string skillId = skillPicker.GetSkillId();
        if (string.IsNullOrEmpty(skillId))
        {
            Debug.LogWarning("NewGoal: Skill nicht gefunden.");
            return;
        }

        if (!GoalUtil.TryParse(targetInput.text, out float target) || target <= 0f)
        {
            Debug.LogWarning("NewGoal: Bitte einen Zielwert größer 0 eingeben.");
            return;
        }

        string difficulty = difficultyDropdown.options[difficultyDropdown.value].text;

        GoalData goal = new GoalData
        {
            id = "goal_" + Guid.NewGuid().ToString("N").Substring(0, 8),
            name = nameInput.text.Trim(),
            skillId = skillId,
            goal = "",
            time = timeInput.text.Trim(),
            difficulty = difficulty,
            targetValue = target,
            currentValue = 0f,
            unit = unitInput.text.Trim(),
            isCompleted = false,
            xpReward = GoalUtil.DefaultXp(difficulty)
        };

        DataManager.Instance.CurrentData.goals.Add(goal);
        DataManager.Instance.SaveData();
        gameObject.SetActive(false);
    }
}