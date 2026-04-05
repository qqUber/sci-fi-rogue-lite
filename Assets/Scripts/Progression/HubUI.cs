using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using SciFiRogueLite.Progression;

namespace SciFiRogueLite.UI
{
    /// <summary>
    /// Hub screen UI for skill tree, scrap display, and run start.
    /// Visual style: High contrast, pixel-friendly, minimal chrome.
    /// </summary>
    public class HubUI : MonoBehaviour
    {
        [Header("Panels")]
        public GameObject skillTreePanel;
        public GameObject mainMenuPanel;
        public GameObject loadoutPanel;

        [Header("Currency Display")]
        public TextMeshProUGUI scrapDisplay;
        public TextMeshProUGUI runCountDisplay;

        [Header("Skill Tree UI")]
        public Transform branchContainer;
        public GameObject nodePrefab;
        public Button confirmButton;

        [Header("Navigation")]
        public Button startRunButton;
        public Button continueButton;
        public Button newGameButton;

        private void Start()
        {
            RefreshDisplay();
            
            // Check for checkpoint
            if (SaveManager.Instance.HasCheckpoint())
            {
                continueButton?.gameObject.SetActive(true);
            }
            else
            {
                continueButton?.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// Refresh all displays with current progression data.
        /// </summary>
        public void RefreshDisplay()
        {
            if (ProgressionManager.Instance != null)
            {
                // Scrap
                if (scrapDisplay != null)
                {
                    scrapDisplay.text = $"SCRAP: {ProgressionManager.Instance.totalScrap}";
                }

                // Run count
                if (runCountDisplay != null)
                {
                    runCountDisplay.text = $"RUN #{ProgressionManager.Instance.totalRuns + 1}";
                }
            }

            // Update skill tree display
            RefreshSkillTree();
        }

        /// <summary>
        /// Build skill tree visualization.
        /// </summary>
        private void RefreshSkillTree()
        {
            if (ProgressionManager.Instance.skillTree == null || branchContainer == null) return;

            // Clear existing
            foreach (Transform child in branchContainer)
            {
                Destroy(child.gameObject);
            }

            // Create branch displays
            var skillTree = ProgressionManager.Instance.skillTree;
            foreach (var branch in skillTree.branches)
            {
                CreateBranchDisplay(branch);
            }
        }

        /// <summary>
        /// Create visual representation of a skill branch.
        /// </summary>
        private void CreateBranchDisplay(SkillTreeData.SkillBranch branch)
        {
            if (nodePrefab == null || branchContainer == null) return;

            // Create branch header
            GameObject branchObj = Instantiate(nodePrefab, branchContainer);
            var branchText = branchObj.GetComponentInChildren<TextMeshProUGUI>();
            if (branchText != null)
            {
                branchText.text = branch.displayName;
                branchText.color = branch.branchColor;
            }

            // Create nodes for this branch
            foreach (var node in branch.nodes)
            {
                GameObject nodeObj = Instantiate(nodePrefab, branchContainer);
                var nodeText = nodeObj.GetComponentInChildren<TextMeshProUGUI>();
                if (nodeText != null)
                {
                    bool unlocked = node.unlocked;
                    string prefix = unlocked ? "[✓] " : "[ ] ";
                    nodeText.text = $"{prefix}{node.displayName} ({node.cost})";
                    nodeText.color = unlocked ? Color.green : Color.gray;
                }
            }
        }

        /// <summary>
        /// Start a new run from the hub.
        /// </summary>
        public void StartRunButton()
        {
            ProgressionManager.Instance?.StartNewRun();
            SceneManager.LoadScene("Room");
        }

        /// <summary>
        /// Continue from checkpoint.
        /// </summary>
        public void ContinueButton()
        {
            var checkpoint = SaveManager.Instance?.LoadCheckpoint();
            if (checkpoint != null)
            {
                ProgressionManager.Instance?.ResumeFromCheckpoint(checkpoint);
                SceneManager.LoadScene("Room");
            }
        }

        /// <summary>
        /// Open skill tree panel.
        /// </summary>
        public void OpenSkillTree()
        {
            skillTreePanel?.SetActive(true);
            mainMenuPanel?.SetActive(false);
        }

        /// <summary>
        /// Close skill tree panel.
        /// </summary>
        public void CloseSkillTree()
        {
            skillTreePanel?.SetActive(false);
            mainMenuPanel?.SetActive(true);
        }

        /// <summary>
        /// Handle node click in skill tree.
        /// </summary>
        public void OnNodeClick(string nodeId)
        {
            var skillTree = ProgressionManager.Instance?.skillTree;
            if (skillTree == null) return;

            // Check if can unlock
            if (skillTree.CanUnlockNode(nodeId))
            {
                var node = GetNode(nodeId);
                if (node != null && CurrencySystem.Instance.SpendScrap(node.cost))
                {
                    skillTree.UnlockNode(nodeId);
                    SaveManager.Instance?.SaveMeta();
                    RefreshDisplay();
                }
            }
        }

        private SkillTreeData.SkillNode GetNode(string nodeId)
        {
            var skillTree = ProgressionManager.Instance?.skillTree;
            if (skillTree == null) return null;

            foreach (var branch in skillTree.branches)
            {
                foreach (var node in branch.nodes)
                {
                    if (node.nodeId == nodeId) return node;
                }
            }
            return null;
        }

        /// <summary>
        /// Start new game (reset all progress).
        /// </summary>
        public void NewGameButton()
        {
            SaveManager.Instance?.DeleteAllSaves();
            CurrencySystem.Instance?.ResetScrap();
            RefreshDisplay();
        }

        /// <summary>
        /// Called when returning to hub after a run.
        /// </summary>
        public void OnReturnToHub()
        {
            // Transfer run scrap to meta
            if (ProgressionManager.Instance.currentRun != null)
            {
                int earned = ProgressionManager.Instance.currentRun.scrapCollected;
                ProgressionManager.Instance.totalScrap += earned;
                SaveManager.Instance?.SaveMeta();
            }

            // Clear checkpoint after run ends
            SaveManager.Instance?.ClearCheckpoint();
            
            RefreshDisplay();
        }
    }
}