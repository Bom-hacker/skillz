using System;
using TMPro;
using UnityEngine;
using System.Collections.Generic;

namespace DefaultNamespace.Screens
{
    public class JournalScreenController : MonoBehaviour
    {
        [Header("Eingabefelder")]
        public TMP_InputField titleInput;
        public TMP_InputField contentInput;

        [Header("Listen-Darstellung")] 
        public Transform listContainer;
        public JournalItemUI itemPrefab;

        [Header("Detail-Ansicht")] 
        public JournalDetailPopUpController detailPopUp;
        
        private readonly List<GameObject> spawnedItems = new List<GameObject>();

        private void Start()
        {
            if (DataManager.Instance != null)
            {
                DataManager.Instance.OnDataChanged += RefreshJournalList;
                RefreshJournalList();
            }
        }

        private void OnDestroy()
        {
            if (DataManager.Instance != null)
            {
                DataManager.Instance.OnDataChanged -= RefreshJournalList;
            }
        }

        public void SaveNewEntry()
        {
            if (string.IsNullOrWhiteSpace(titleInput.text) && string.IsNullOrWhiteSpace(contentInput.text))
                return;
            JournalEntryData newEntry = new JournalEntryData
            {
                id = "journal_" + Guid.NewGuid().ToString("N").Substring(0, 8),
                date = DateTime.Now.ToString("dd.MM.yyyy - HH:mm"),
                title = string.IsNullOrWhiteSpace(titleInput.text) ? "Eintrag" : titleInput.text,
                content = contentInput.text
            };
            
            DataManager.Instance.CurrentData.journalEntries.Insert(0, newEntry);
            DataManager.Instance.SaveData();

            titleInput.text = "";
            contentInput.text = "";
        }

        public void RefreshJournalList()
        {
            foreach (var item in spawnedItems)
            {
                Destroy(item);
            }
            spawnedItems.Clear();
            
            var entries = DataManager.Instance.CurrentData.journalEntries;

            foreach (var entry in entries)
            {
                JournalItemUI itemInstance = Instantiate(itemPrefab, listContainer);
                itemInstance.Setup(entry, detailPopUp.OpenEntry);
                spawnedItems.Add(itemInstance.gameObject);
            }
        }
    }
}