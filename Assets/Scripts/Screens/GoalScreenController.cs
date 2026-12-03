using UnityEngine;
using UnityEngine.UI;

public class GoalsScreenController : MonoBehaviour
{
    private enum GoalFilter { All, InProgress, Completed }

    [Header("Liste")]
    public Transform listContainer;
    public GoalCardUI cardPrefab;

    [Header("Kopfzeile")]
    public Button addButton;
    public Button filterButton;
    public GameObject filterPanel;
    public Button filterAllButton;
    public Button filterInProgressButton;
    public Button filterCompletedButton;
    public Color selectedColor = new Color(0.82f, 0.92f, 0.86f);
    public Color normalColor = new Color(1f, 1f, 1f, 0f);

    [Header("Popups")]
    public GameObject newGoalPopup;
    public GoalDetailPopUp goalDetailPopUp;

    private GoalFilter filter = GoalFilter.All;

    void Awake()
    {
        addButton.onClick.AddListener(() => newGoalPopup.SetActive(true));
        filterButton.onClick.AddListener(() => filterPanel.SetActive(!filterPanel.activeSelf));
        filterAllButton.onClick.AddListener(() => SetFilter(GoalFilter.All));
        filterInProgressButton.onClick.AddListener(() => SetFilter(GoalFilter.InProgress));
        filterCompletedButton.onClick.AddListener(() => SetFilter(GoalFilter.Completed));
    }

    void OnEnable()
    {
        filterPanel.SetActive(false);
        if (DataManager.Instance != null) DataManager.Instance.OnDataChanged += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        if (DataManager.Instance != null) DataManager.Instance.OnDataChanged -= Refresh;
    }

    private void SetFilter(GoalFilter newFilter)
    {
        filter = newFilter;
        filterPanel.SetActive(false);
        Refresh();
    }

    private void Refresh()
    {
        Highlight(filterAllButton, filter == GoalFilter.All);
        Highlight(filterInProgressButton, filter == GoalFilter.InProgress);
        Highlight(filterCompletedButton, filter == GoalFilter.Completed);

        if (DataManager.Instance == null || DataManager.Instance.CurrentData == null) return;

        foreach (Transform child in listContainer)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        foreach (GoalData goal in DataManager.Instance.CurrentData.goals)
        {
            if (filter == GoalFilter.Completed && !goal.isCompleted) continue;
            if (filter == GoalFilter.InProgress && goal.isCompleted) continue;

            GoalCardUI card = Instantiate(cardPrefab, listContainer);
            card.Setup(goal);

            string id = goal.id;
            card.openButton.onClick.AddListener(() => goalDetailPopUp.Show(id));
        }
    }

    private void Highlight(Button button, bool selected)
    {
        button.image.color = selected ? selectedColor : normalColor;
    }
}