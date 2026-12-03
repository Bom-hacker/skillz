using TMPro;
using UnityEngine;

namespace DefaultNamespace
{
    public class JournalItemUI : MonoBehaviour
    {
        public TextMeshProUGUI dateText;
        public TextMeshProUGUI titleText;
        public TextMeshProUGUI contentText;

        public void Setup(JournalEntryData entry)
        {
            if (dateText != null) dateText.text = entry.date;
            if (titleText != null) titleText.text = entry.title;
            if (contentText != null) contentText.text = entry.content;
        }
    }
}