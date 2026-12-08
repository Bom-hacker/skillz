using TMPro;
using UnityEngine;

public class JournalDetailPopUpController : MonoBehaviour
{

    [Header("UI Elemente im Detail-PopUp")]
    public TextMeshProUGUI dateText;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI contentText;

    public void OpenEntry(JournalEntryData entry)
    {
        if (dateText != null) dateText.text = entry.date;
        if (titleText != null) titleText.text = entry.title;
        if (contentText != null) contentText.text = entry.content;
        
        gameObject.SetActive(true);
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}
