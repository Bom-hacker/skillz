using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class RoutinesScreenController : MonoBehaviour
{
    private enum RoutineFilter { Active, Inactive }

    [Header("Liste")]
    public RectTransform listContainer;
    public RoutineCardUI cardPrefab;
    public RoutineTaskRowUI taskRowPrefab;

    [Header("Kopfzeile")]
    public Button addButton;
    public Button filterButton;
    public GameObject filterPanel;
    public Button filterActiveButton;
    public Button filterInactiveButton;
    public Color selectedColor = new Color(0.82f, 0.92f, 0.86f);
    public Color normalColor = new Color(1f, 1f, 1f, 0f);

    [Header("Popups")]
    public GameObject newRoutinePopup;

    private RoutineFilter filter = RoutineFilter.Active;
    private readonly Dictionary<string, bool> expanded = new Dictionary<string, bool>();
    private readonly List<(RoutineTaskData task, RoutineTaskRowUI row)> timerRows =
        new List<(RoutineTaskData task, RoutineTaskRowUI row)>();

    void Awake()
    {
        addButton.onClick.AddListener(() =>
        {
            if (newRoutinePopup != null) newRoutinePopup.SetActive(true);
        });
        filterButton.onClick.AddListener(() => filterPanel.SetActive(!filterPanel.activeSelf));
        filterActiveButton.onClick.AddListener(() => SetFilter(RoutineFilter.Active));
        filterInactiveButton.onClick.AddListener(() => SetFilter(RoutineFilter.Inactive));
    }

    void OnEnable()
    {
        filterPanel.SetActive(false);
        if (DataManager.Instance != null) DataManager.Instance.OnDataChanged += Refresh;

        RoutineUtil.RefreshPeriods();
        Refresh();
        StartCoroutine(TickLoop());
    }

    void OnDisable()
    {
        if (DataManager.Instance != null) DataManager.Instance.OnDataChanged -= Refresh;
        StopAllCoroutines();
    }

    private IEnumerator TickLoop()
    {
        WaitForSeconds wait = new WaitForSeconds(1f);

        while (true)
        {
            yield return wait;

            RoutineUtil.RefreshPeriods(); // neuer Tag, während die App offen ist
            RoutineUtil.TickTimers();     // beendet Timer, die ihr Ziel erreicht haben

            foreach (var entry in timerRows)
            {
                if (entry.row != null) entry.row.UpdateStatus(entry.task);
            }
        }
    }

    private void SetFilter(RoutineFilter newFilter)
    {
        filter = newFilter;
        filterPanel.SetActive(false);
        Refresh();
    }

    private void Refresh()
    {
        Highlight(filterActiveButton, filter == RoutineFilter.Active);
        Highlight(filterInactiveButton, filter == RoutineFilter.Inactive);

        if (DataManager.Instance == null || DataManager.Instance.CurrentData == null) return;

        foreach (Transform child in listContainer)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
        timerRows.Clear();

        // Heute fällige Routinen zuerst, die anderen ausgegraut darunter
        var routines = DataManager.Instance.CurrentData.routines
            .Where(r => r.isActive == (filter == RoutineFilter.Active))
            .OrderByDescending(r => RoutineUtil.IsAvailable(r))
            .ToList();

        foreach (RoutineData routine in routines)
            BuildCard(routine);
    }

    private void BuildCard(RoutineData routine)
    {
        bool available = RoutineUtil.IsAvailable(routine);

        RoutineCardUI card = Instantiate(cardPrefab, listContainer);
        card.Setup(routine, available);

        foreach (RoutineTaskData task in routine.tasks)
        {
            RoutineTaskRowUI row = Instantiate(taskRowPrefab, card.tasksContainer);
            row.Setup(task, available);

            string routineId = routine.id;
            string taskId = task.id;
            row.actionButton.onClick.AddListener(() => RoutineUtil.Press(routineId, taskId));

            if (task.type == "Timer") timerRows.Add((task, row));
        }

        // Fällige, unerledigte Routinen sind standardmäßig aufgeklappt
        bool open;
        if (!expanded.TryGetValue(routine.id, out open))
            open = available && !RoutineUtil.IsRoutineDone(routine);
        card.SetExpanded(open && available);

        string id = routine.id;
        card.headerButton.onClick.AddListener(() =>
        {
            bool now = !card.IsExpanded;
            expanded[id] = now;
            card.SetExpanded(now);
            LayoutRebuilder.ForceRebuildLayoutImmediate(listContainer);
        });
    }

    private void Highlight(Button button, bool selected)
    {
        button.image.color = selected ? selectedColor : normalColor;
    }
}