using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Wird auf das Input Field gelegt
public class SkillPickerField : MonoBehaviour
{
    public TMP_InputField input;
    public Transform suggestionsContainer;
    public GameObject suggestionItemPrefab;
    public int maxSuggestions = 5;

    private string selectedId;

    void Awake()
    {
        input.onValueChanged.AddListener(OnTextChanged);
    }

    // ID des gewaehlten Skills (aus der Liste gewaehlt oder Name komplett eingetippt)
    public string GetSkillId()
    {
        return selectedId ?? SkillUtil.ResolveId(input.text);
    }

    public void Clear()
    {
        selectedId = null;
        input.SetTextWithoutNotify("");
        ClearSuggestions();
    }

    private void OnTextChanged(string text)
    {
        selectedId = null;
        ClearSuggestions();

        if (string.IsNullOrWhiteSpace(text) ||
            DataManager.Instance == null || DataManager.Instance.CurrentData == null)
            return;

        string search = text.Trim();

        var matches = DataManager.Instance.CurrentData.skills
            .Where(s => !string.IsNullOrEmpty(s.name) &&
                        s.name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
            .OrderByDescending(s => s.name.StartsWith(search, StringComparison.OrdinalIgnoreCase))
            .ThenBy(s => s.name)
            .Take(maxSuggestions)
            .ToList();

        foreach (SkillNodeData skill in matches)
        {
            GameObject item = Instantiate(suggestionItemPrefab, suggestionsContainer);
            TMP_Text[] texts = item.GetComponentsInChildren<TMP_Text>();

            texts[0].text = skill.name;
            if (texts.Length > 1) texts[1].text = "Level " + SkillUtil.GetLevel(skill.currentXP);

            SkillNodeData chosen = skill;
            item.GetComponent<Button>().onClick.AddListener(() => Select(chosen));
        }
    }

    private void Select(SkillNodeData skill)
    {
        selectedId = skill.id;
        input.SetTextWithoutNotify(skill.name);
        ClearSuggestions();
    }

    private void ClearSuggestions()
    {
        foreach (Transform child in suggestionsContainer)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
    }
}