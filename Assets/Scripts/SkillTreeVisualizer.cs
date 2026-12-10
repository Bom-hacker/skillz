using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

namespace DefaultNamespace
{
    public class SkillTreeVisualizer : MonoBehaviour
    {
        [Header("References")] 
        public RectTransform treeContainer;     // Bereich auf SkillTreeMainScreen, in dem der Baum liegt
        public SkillNodeUI skillNodePrefab;     // Prefab für einen einzelnen Skill
        public RectTransform linePrefab;        // Ein einfaches dünnes UI Image als Verbindungslinie

        [Header("Layout Abstände")] 
        public float horizontalSpacing = 260f;
        public float verticalSpacing = 240f;
        public float startTopY = 500f;          // Start-Höhe der obersten Root-Nodes im Container

        public SkillDetailPopup skillDetailPopup;

        private readonly List<GameObject> spawnedObjects = new List<GameObject>();

        private void Start()
        {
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
            if (allSkills == null || allSkills.Count == 0)
                return;

            // Nur sichtbare Skills berücksichtigen (berücksichtigt isHidden der Vorfahren)
            var visibleSkills = allSkills.Where(s => IsVisible(s, allSkills)).ToList();

            // 2. Alle Root-Nodes finden (Skills ohne parentSkillId oder deren Parent nicht existiert)
            var roots = visibleSkills.Where(s => 
                string.IsNullOrEmpty(s.parentSkillId) || 
                !visibleSkills.Any(p => p.id == s.parentSkillId)
            ).ToList();

            // 3. Gesamtbreite aller Root-Bäume berechnen, damit auch mehrere Bäume nicht kollidieren
            float totalRootWidth = 0f;
            foreach (var root in roots)
            {
                totalRootWidth += GetSubtreeWidth(root, visibleSkills);
            }

            // 4. Jeden Root-Baum mittig von links nach rechts aufbauen
            float currentX = -(totalRootWidth / 2f);
            foreach (var root in roots)
            {
                float rootWidth = GetSubtreeWidth(root, visibleSkills);
                float rootCenterX = currentX + (rootWidth / 2f);

                LayoutNode(root, rootCenterX, startTopY, visibleSkills);

                currentX += rootWidth;
            }
        }

        /// <summary>
        /// Berechnet rekursiv die benötigte Gesamtbreite eines Teilbaums anhand von parentSkillId.
        /// </summary>
        private float GetSubtreeWidth(SkillNodeData node, List<SkillNodeData> visibleSkills)
        {
            var children = visibleSkills.Where(s => s.parentSkillId == node.id).ToList();
            if (children.Count == 0)
                return horizontalSpacing;

            float totalWidth = 0f;
            foreach (var child in children)
            {
                totalWidth += GetSubtreeWidth(child, visibleSkills);
            }

            return Mathf.Max(horizontalSpacing, totalWidth);
        }

        /// <summary>
        /// Platziert einen Knoten bei (x, y), zieht Linien zu seinen Kindern und verteilt diese darunter.
        /// </summary>
        private void LayoutNode(SkillNodeData node, float x, float y, List<SkillNodeData> visibleSkills)
        {
            // Node-Visual instanziieren und positionieren
            SpawnNodeVisual(node, new Vector2(x, y));

            var children = visibleSkills.Where(s => s.parentSkillId == node.id).ToList();
            if (children.Count == 0)
                return;

            float totalWidth = GetSubtreeWidth(node, visibleSkills);
            float currentX = x - (totalWidth / 2f);
            float childY = y - verticalSpacing;

            foreach (var child in children)
            {
                float childSubtreeWidth = GetSubtreeWidth(child, visibleSkills);
                float childCenterX = currentX + (childSubtreeWidth / 2f);

                // Verbindungslinie von Eltern-Node zu Kind-Node zeichnen
                DrawConnection(new Vector2(x, y), new Vector2(childCenterX, childY));

                // Rekursiv die Kinder dieses Kindes platzieren
                LayoutNode(child, childCenterX, childY, visibleSkills);

                currentX += childSubtreeWidth;
            }
        }

        private void SpawnNodeVisual(SkillNodeData skill, Vector2 position)
        {
            SkillNodeUI nodeInstance = Instantiate(skillNodePrefab, treeContainer);
            RectTransform rt = nodeInstance.GetComponent<RectTransform>();
            rt.anchoredPosition = position;

            // Optional: Berechnete Position auch ins Datenmodell zurückschreiben
            skill.posX = position.x;
            skill.posY = position.y;

            nodeInstance.Setup(skill);
            nodeInstance.Clicked = data => skillDetailPopup.Show(data.id);
            spawnedObjects.Add(nodeInstance.gameObject);
        }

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