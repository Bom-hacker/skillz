using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GoalDetailPopUp : MonoBehaviour
{
    public TMP_Text titleText;
    public TMP_Text infoText;
    public TMP_Text progressText;
    public TMP_InputField progressInput;
    public Button updateButton;
    public Button deleteButton;
    public Button closeButton;
    public ConfirmPopup confirmPopup;

    private string currentId;

    void Awake()
    {
        updateButton.onClick.AddListener(ApplyProgress);
        deleteButton.onClick.AddListener(AskDelete);
        closeButton.onClick.AddListener(() => gameObject.SetActive(false));
    }

    void OnEnable()
    {
        if (DataManager.Instance != null) DataManager.Instance.OnDataChanged += Refresh;
    }

    void OnDisable()
    {
        if (DataManager.Instance != null) DataManager.Instance.OnDataChanged -= Refresh;
    }

    public void Show(string goalId)
    {
        currentId = goalId;
        gameObject.SetActive(true);
        Refresh();
    }

    private void Refresh()
    {
        GoalData goal = GoalUtil.Find(currentId);
        if (goal == null)
        {
            gameObject.SetActive(false);
            return;
        }

        SkillNodeData skill = SkillUtil.Find(goal.skillId);

        titleText.text = goal.name;
        infoText.text =
            (string.IsNullOrEmpty(goal.goal) ? "" : goal.goal + "\n") +
            "Skill: " + (skill != null ? skill.name : "-") + "\n" +
            "Zeitraum: " + (string.IsNullOrEmpty(goal.time) ? "-" : goal.time) + "\n" +
            "Schwierigkeit: " + goal.difficulty + "\n" +
            "Belohnung: " + goal.xpReward + " XP" + (goal.isCompleted ? " (erhalten)" : "");
        progressText.text = GoalUtil.ProgressText(goal);
        progressInput.SetTextWithoutNotify(GoalUtil.FormatValue(goal.currentValue));
    }

    private void ApplyProgress()
    {
        if (!GoalUtil.TryParse(progressInput.text, out float value))
        {
            Debug.LogWarning("GoalDetail: Bitte eine Zahl eingeben.");
            return;
        }

        GoalUtil.SetProgress(currentId, value);
    }

    private void AskDelete()
    {
        GoalData goal = GoalUtil.Find(currentId);
        if (goal == null) return;

        string id = currentId;
        confirmPopup.Show("\"" + goal.name + "\" wirklich löschen?", () =>
        {
            DataManager.Instance.CurrentData.goals.RemoveAll(g => g.id == id);
            DataManager.Instance.SaveData(); // Refresh schliesst das Popup
        });
    }
}