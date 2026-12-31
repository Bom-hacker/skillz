using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

namespace DefaultNamespace
{
    public class SkillTreeVisualizer : MonoBehaviour
    {
        [Header("References")] 
        public RectTransform treeContainer; // Bereich auf SkillTreeMainScreen, in dem der Baum liegt
        public SkillNodeUI skillNodePrefab; // Prefab für einen einzelnen Skill
        public RectTransform linePrefab; // Ein einfaches dünnes UI Image als Verbindungslinie

        [Header("Navigation (Drill-Down)")] 
        public Button backButton;
        public string userDisplayName = "Du";
        
        [Header("Layout Abstände")]
        public float horizontalSpacing = 260f;
        public float verticalSpacing = 280f;
        public float topNodeY = 350f;
        
        
       public SkillDetailPopup skillDetailPopup;

        private readonly List<GameObject> spawnedObjects = new List<GameObject>();

        private string currentRootId = null;
        private void Start()
        {
            if (backButton != null)
            {
                backButton.onClick.RemoveAllListeners();
                backButton.onClick.AddListener(ZoomOut);
            }
            if (DataManager.Instance != null)
            {
                DataManager.Instance.OnDataChanged += DrawSkillTree;
                DrawSkillTree();
            }
        }

        private void OnDestroy()
        {
            if (DataManager.Instance != null)
                DataManager.Instance.OnDataChanged -= DrawSkillTree;
        }

        public void DrawSkillTree()
        {
            // 1. Alten Baum aufräumen
            foreach (var obj in spawnedObjects)
            {
                Destroy(obj);
            }
            spawnedObjects.Clear();
            if (DataManager.Instance == null || DataManager.Instance.CurrentData == null)
                return;
            
            var allSkills = DataManager.Instance.CurrentData.skills;
            if (allSkills == null) return;
            
            var visibleSkills = allSkills.Where(s => IsVisible(s, allSkills)).ToList();

            if (backButton != null)
            {
                backButton.gameObject.SetActive(!string.IsNullOrEmpty(currentRootId));
            }

            if (string.IsNullOrEmpty(currentRootId))
            {
                var rootSkills = visibleSkills
                    .Where(s => string.IsNullOrEmpty(s.parentSkillId) || !visibleSkills.Any(p => p.id == s.parentSkillId))
                    .ToList();

                SkillNodeData userNodeData = new SkillNodeData
                {
                    id = "__USER__",
                    name = userDisplayName,
                    description = "Dein Skill-Profil"
                };
                
                Vector2 topPos = new Vector2(0f, topNodeY);
                SkillNodeUI userNode = SpawnNodeVisual(userNodeData, topPos);
                userNode.Clicked = _ => { };
                DrawChildrenRow(topPos, rootSkills);
            }
            else
            {
                SkillNodeData focusedSkill = visibleSkills.FirstOrDefault(s => s.id == currentRootId);

                if (focusedSkill == null)
                {
                    currentRootId = null;
                    DrawSkillTree();
                    return;
                }
                Vector2 topPos = new Vector2(0f, topNodeY);
                SkillNodeUI topNode = SpawnNodeVisual(focusedSkill, topPos);
                topNode.Clicked = data => skillDetailPopup.Show(data.id);
                
                var directChildren = visibleSkills.Where(s => s.parentSkillId == focusedSkill.id).ToList();
                DrawChildrenRow(topPos, directChildren);
            }
        }

        private void DrawChildrenRow(Vector2 topPos, List<SkillNodeData> children)
        {
            if (children == null || children.Count == 0) return;
            
            float totalWidth = (children.Count - 1) * horizontalSpacing;
            float startX = topPos.x - (totalWidth / 2);
            float childY = topPos.y - verticalSpacing;

            for (int i = 0; i < children.Count; i++)
            {
                SkillNodeData child = children[i];
                Vector2 childPos = new Vector2(startX + i * horizontalSpacing, childY);
                DrawConnection(topPos, childPos);
                SkillNodeUI nodeUI = SpawnNodeVisual(child, childPos);

                nodeUI.Clicked = data => OnSkillClicked(data);
            }
        }

        private void OnSkillClicked(SkillNodeData skill)
        {
            var allSkills = DataManager.Instance.CurrentData.skills;
            bool hasChildren = allSkills.Any(s => s.parentSkillId == skill.id && IsVisible(s, allSkills));
            if (hasChildren)
            {
                currentRootId = skill.id;
                DrawSkillTree();
            }
            else
            {
                skillDetailPopup.Show(skill.id);
            }
        }

        public void ZoomOut()
        {
            if (string.IsNullOrEmpty(currentRootId)) return;
            
            var allSkills = DataManager.Instance.CurrentData.skills;
            SkillNodeData current = allSkills.FirstOrDefault(s => s.id == currentRootId);
            
            currentRootId = (current != null && !string.IsNullOrEmpty(current.parentSkillId)) ? current.parentSkillId : null;
            DrawSkillTree();
        }

        private SkillNodeUI SpawnNodeVisual(SkillNodeData skill, Vector2 position)
        {
            SkillNodeUI nodeInstance = Instantiate(skillNodePrefab, treeContainer);
            RectTransform rt  = nodeInstance.GetComponent<RectTransform>();
            rt.anchoredPosition = position;
            
            nodeInstance.Setup(skill);
            spawnedObjects.Add(nodeInstance.gameObject);
            return nodeInstance;
        }
            
          //  Dictionary<string, RectTransform> nodeTransforms = new Dictionary<string, RectTransform>();
            
            
        
        private void DrawConnection(Vector2 posA, Vector2 posB)
        {
            if (linePrefab == null) return;

            RectTransform line = Instantiate(linePrefab, treeContainer);
            line.SetAsFirstSibling();
            spawnedObjects.Add(line.gameObject);
            
            Vector2 dir  = (posB - posA).normalized;
            float distance = Vector2.Distance(posA, posB);
            
            line.anchoredPosition = posA + dir * distance * 0.5f;
            line.sizeDelta = new Vector2(distance, 6f);
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            line.localRotation = Quaternion.Euler(0, 0, angle);
        }

        // Ein Skill ist sichtbar, wenn er und alle seine Vorfahren nicht versteckt sind
private bool IsVisible(SkillNodeData skill, List<SkillNodeData> all)
{
    SkillNodeData current = skill;
    int guard = 0;
    while (current != null && guard++ < 100)
    {
        if (current.isHidden) return false;
        string parentId = current.parentSkillId;
        current = all.Find(s => s.id == parentId);
    }
    return true;
}

    }
}