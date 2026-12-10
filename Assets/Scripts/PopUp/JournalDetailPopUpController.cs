using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class JournalDetailPopUpController : MonoBehaviour
{

    [Header("UI Elemente im Detail-PopUp")]
    public TextMeshProUGUI dateText;
    public TMP_InputField titleInput;
    public TMP_InputField contentInput;
    
    private JournalEntryData currentEntry;

    public void OpenEntry(JournalEntryData entry)
    {
        currentEntry = entry;
        if (dateText != null) dateText.text = entry.date;
        if (titleInput != null) titleInput.text = entry.title;
        if (contentInput != null) contentInput.text = entry.content;
        
        gameObject.SetActive(true);
    }

    public void SaveChanges()
    {
        if (currentEntry == null) return;

        if (string.IsNullOrWhiteSpace(titleInput.text) && string.IsNullOrWhiteSpace(contentInput.text)) return;
        
        currentEntry.title = string.IsNullOrWhiteSpace(titleInput.text) ? "Eintrag" : titleInput.text;
        currentEntry.content = contentInput.text;
        
        currentEntry.date = DateTime.Now.ToString("dd.MM.yyyy - HH:mm") + " (edited)";
        
        DataManager.Instance.SaveData();
        Close();
    }

    public void DeleteEntry()
    {
        if (currentEntry == null) return;
        
        DataManager.Instance.CurrentData.journalEntries.Remove(currentEntry);
        
        DataManager.Instance.SaveData();
        Close();
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}
