using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;

namespace DefaultNamespace
{
    public class JournalItemUI : MonoBehaviour
    {
        public TextMeshProUGUI dateText;
        public TextMeshProUGUI titleText;
        public TextMeshProUGUI contentText;
        public Button itemButton;
        
        private JournalEntryData currentEntry;
        private Action<JournalEntryData> onClickCallback;

        public void Setup(JournalEntryData entry, Action<JournalEntryData> onClick)
        {
            currentEntry = entry;
            onClickCallback = onClick;
            
            if (dateText != null) dateText.text = entry.date;
            if (titleText != null) titleText.text = entry.title;
            if (contentText != null) contentText.text = entry.content.Length > 80 ? entry.content.Substring(0, 80) + "..." : entry.content;

            if (itemButton != null)
            {
                itemButton.onClick.RemoveAllListeners();
                itemButton.onClick.AddListener(() => onClickCallback?.Invoke(currentEntry));
            }
        }
    }
}