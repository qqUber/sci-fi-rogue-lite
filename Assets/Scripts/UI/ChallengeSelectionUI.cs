using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using SciFiRogueLite.Challenges;
using SciFiRogueLite.Gameplay;
using SciFiRogueLite.Data;

namespace SciFiRogueLite.UI
{
    /// <summary>
    /// UI for selecting and viewing daily/weekly challenges.
    /// Displays challenge cards with modifiers, objectives, and completion status.
    /// CHAL-01/CHAL-02: Challenge selection UI integration.
    /// </summary>
    public class ChallengeSelectionUI : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject mainPanel;
        [SerializeField] private GameObject dailyChallengePanel;
        [SerializeField] private GameObject weeklyChallengePanel;
        [SerializeField] private GameObject objectivesPanel;

        [Header("Daily Challenge UI")]
        [SerializeField] private TextMeshProUGUI dailyTitleText;
        [SerializeField] private TextMeshProUGUI dailySeedText;
        [SerializeField] private TextMeshProUGUI dailyModifiersText;
        [SerializeField] private TextMeshProUGUI dailyStatusText;
        [SerializeField] private TextMeshProUGUI dailyTimerText;
        [SerializeField] private Button dailyPlayButton;
        [SerializeField] private GameObject dailyCompletedBadge;

        [Header("Weekly Challenge UI")]
        [SerializeField] private TextMeshProUGUI weeklyTitleText;
        [SerializeField] private TextMeshProUGUI weeklySeedText;
        [SerializeField] private TextMeshProUGUI weeklyModifiersText;
        [SerializeField] private TextMeshProUGUI weeklyStatusText;
        [SerializeField] private TextMeshProUGUI weeklyTimerText;
        [SerializeField] private Button weeklyPlayButton;
        [SerializeField] private GameObject weeklyCompletedBadge;

        [Header("Objectives UI")]
        [SerializeField] private Transform objectivesContainer;
        [SerializeField] private GameObject objectiveItemPrefab;
        [SerializeField] private Button viewObjectivesButton;
        [SerializeField] private Button closeObjectivesButton;

        [Header("Navigation")]
        [SerializeField] private Button backButton;

        // Managers
        private DailyChallengeManager dailyManager;
        private WeeklyChallengeManager weeklyManager;
        private ChallengeMode challengeMode;

        // State
        private bool showingDailyObjectives = false;
        private bool showingWeeklyObjectives = false;

        private void Start()
        {
            dailyManager = DailyChallengeManager.Instance;
            weeklyManager = WeeklyChallengeManager.Instance;
            challengeMode = ChallengeMode.Instance;

            SetupButtons();
            SubscribeToEvents();
            UpdateUI();

            // Hide panels initially
            if (mainPanel != null)
            {
                mainPanel.SetActive(false);
            }
            if (objectivesPanel != null)
            {
                objectivesPanel.SetActive(false);
            }
        }

        private void SetupButtons()
        {
            if (dailyPlayButton != null)
            {
                dailyPlayButton.onClick.AddListener(OnDailyPlayClicked);
            }

            if (weeklyPlayButton != null)
            {
                weeklyPlayButton.onClick.AddListener(OnWeeklyPlayClicked);
            }

            if (viewObjectivesButton != null)
            {
                viewObjectivesButton.onClick.AddListener(OnViewObjectivesClicked);
            }

            if (closeObjectivesButton != null)
            {
                closeObjectivesButton.onClick.AddListener(OnCloseObjectivesClicked);
            }

            if (backButton != null)
            {
                backButton.onClick.AddListener(OnBackClicked);
            }
        }

        private void SubscribeToEvents()
        {
            if (dailyManager != null)
            {
                dailyManager.OnDailySeedGenerated += OnDailySeedChanged;
                dailyManager.OnDailyChallengesSelected += OnDailyChallengesSelected;
                dailyManager.OnDailyChallengeCompleted += OnDailyCompleted;
            }

            if (weeklyManager != null)
            {
                weeklyManager.OnWeeklySeedGenerated += OnWeeklySeedChanged;
                weeklyManager.OnWeeklyChallengesSelected += OnWeeklyChallengesSelected;
                weeklyManager.OnWeeklyChallengeCompleted += OnWeeklyCompleted;
            }

            if (challengeMode != null)
            {
                challengeMode.OnLevelObjectiveCompleted += OnObjectiveCompleted;
            }
        }

        private void Update()
        {
            UpdateTimers();
        }

        private void UpdateUI()
        {
            UpdateDailyUI();
            UpdateWeeklyUI();
        }

        private void UpdateDailyUI()
        {
            if (dailyManager == null) return;

            // Title
            if (dailyTitleText != null)
            {
                dailyTitleText.text = "DAILY CHALLENGE";
            }

            // Seed
            if (dailySeedText != null)
            {
                dailySeedText.text = $"Seed: {dailyManager.CurrentDailySeed}";
            }

            // Modifiers
            if (dailyModifiersText != null)
            {
                dailyModifiersText.text = dailyManager.GetDailyChallengeDisplayText();
            }

            // Status
            if (dailyStatusText != null)
            {
                if (dailyManager.DailyChallengeCompleted)
                {
                    dailyStatusText.text = "COMPLETED";
                    dailyStatusText.color = Color.green;
                }
                else if (dailyManager.IsDailyChallengeActive)
                {
                    dailyStatusText.text = "IN PROGRESS";
                    dailyStatusText.color = Color.yellow;
                }
                else
                {
                    dailyStatusText.text = "AVAILABLE";
                    dailyStatusText.color = Color.white;
                }
            }

            // Completed badge
            if (dailyCompletedBadge != null)
            {
                dailyCompletedBadge.SetActive(dailyManager.DailyChallengeCompleted);
            }

            // Play button
            if (dailyPlayButton != null)
            {
                dailyPlayButton.interactable = dailyManager.IsDailyChallengeAvailable();
            }
        }

        private void UpdateWeeklyUI()
        {
            if (weeklyManager == null) return;

            // Title
            if (weeklyTitleText != null)
            {
                weeklyTitleText.text = "WEEKLY CHALLENGE";
            }

            // Seed
            if (weeklySeedText != null)
            {
                weeklySeedText.text = $"Seed: {weeklyManager.CurrentWeeklySeed}";
            }

            // Modifiers
            if (weeklyModifiersText != null)
            {
                weeklyModifiersText.text = weeklyManager.GetWeeklyChallengeDisplayText();
            }

            // Status
            if (weeklyStatusText != null)
            {
                if (weeklyManager.WeeklyChallengeCompleted)
                {
                    weeklyStatusText.text = "COMPLETED";
                    weeklyStatusText.color = Color.green;
                }
                else if (weeklyManager.IsWeeklyChallengeActive)
                {
                    weeklyStatusText.text = "IN PROGRESS";
                    weeklyStatusText.color = Color.yellow;
                }
                else
                {
                    weeklyStatusText.text = "AVAILABLE";
                    weeklyStatusText.color = Color.white;
                }
            }

            // Completed badge
            if (weeklyCompletedBadge != null)
            {
                weeklyCompletedBadge.SetActive(weeklyManager.WeeklyChallengeCompleted);
            }

            // Play button
            if (weeklyPlayButton != null)
            {
                weeklyPlayButton.interactable = weeklyManager.IsWeeklyChallengeAvailable();
            }
        }

        private void UpdateTimers()
        {
            if (dailyManager != null && dailyTimerText != null)
            {
                dailyTimerText.text = $"Resets in: {dailyManager.GetTimeUntilResetFormatted()}";
            }

            if (weeklyManager != null && weeklyTimerText != null)
            {
                weeklyTimerText.text = $"Resets in: {weeklyManager.GetTimeUntilResetFormatted()}";
            }
        }

        #region Button Handlers

        private void OnDailyPlayClicked()
        {
            if (dailyManager == null) return;

            dailyManager.StartDailyChallenge();
            Hide();

            Debug.Log("[ChallengeSelectionUI] Started daily challenge");
        }

        private void OnWeeklyPlayClicked()
        {
            if (weeklyManager == null) return;

            weeklyManager.StartWeeklyChallenge();
            Hide();

            Debug.Log("[ChallengeSelectionUI] Started weekly challenge");
        }

        private void OnViewObjectivesClicked()
        {
            ShowObjectivesPanel();
        }

        private void OnCloseObjectivesClicked()
        {
            HideObjectivesPanel();
        }

        private void OnBackClicked()
        {
            Hide();
        }

        #endregion

        #region Objectives Panel

        private void ShowObjectivesPanel()
        {
            if (objectivesPanel == null) return;

            objectivesPanel.SetActive(true);
            PopulateObjectivesList();
        }

        private void HideObjectivesPanel()
        {
            if (objectivesPanel != null)
            {
                objectivesPanel.SetActive(false);
            }
        }

        private void PopulateObjectivesList()
        {
            if (objectivesContainer == null || challengeMode == null) return;

            // Clear existing items
            foreach (Transform child in objectivesContainer)
            {
                Destroy(child.gameObject);
            }

            // Get current level objectives
            List<LevelObjective> objectives = challengeMode.GetCurrentLevelObjectives();

            if (objectives.Count == 0)
            {
                // No objectives available
                if (objectiveItemPrefab != null)
                {
                    GameObject item = Instantiate(objectiveItemPrefab, objectivesContainer);
                    TextMeshProUGUI text = item.GetComponentInChildren<TextMeshProUGUI>();
                    if (text != null)
                    {
                        text.text = "No objectives available";
                        text.color = Color.gray;
                    }
                }
                return;
            }

            // Populate objectives
            foreach (var objective in objectives)
            {
                if (objectiveItemPrefab != null)
                {
                    GameObject item = Instantiate(objectiveItemPrefab, objectivesContainer);
                    SetupObjectiveItem(item, objective);
                }
            }
        }

        private void SetupObjectiveItem(GameObject item, LevelObjective objective)
        {
            TextMeshProUGUI[] texts = item.GetComponentsInChildren<TextMeshProUGUI>();

            if (texts.Length >= 1)
            {
                // Objective description
                texts[0].text = objective.description;
                texts[0].color = objective.isCompleted ? Color.green : Color.white;
            }

            if (texts.Length >= 2)
            {
                // Progress text
                string progressText = GetObjectiveProgressText(objective);
                texts[1].text = progressText;
                texts[1].color = objective.isCompleted ? Color.green : Color.yellow;
            }

            // Add checkmark if completed
            if (objective.isCompleted)
            {
                Image[] images = item.GetComponentsInChildren<Image>();
                foreach (var img in images)
                {
                    if (img.gameObject.name.Contains("Checkmark"))
                    {
                        img.gameObject.SetActive(true);
                    }
                }
            }
        }

        private string GetObjectiveProgressText(LevelObjective objective)
        {
            if (objective.isCompleted)
            {
                return "✓ Complete";
            }

            switch (objective.objectiveType)
            {
                case ChallengeObjectiveType.Time:
                    return $"{objective.currentProgress:F1}s / {objective.objectiveTarget:F1}s";

                case ChallengeObjectiveType.Enemies:
                    return $"{(int)objective.currentProgress} / {(int)objective.objectiveTarget} enemies";

                case ChallengeObjectiveType.Health:
                    return $"{(int)objective.currentProgress} / {(int)objective.objectiveTarget} HP";

                case ChallengeObjectiveType.Items:
                    return $"{(int)objective.currentProgress} / {(int)objective.objectiveTarget} items";

                case ChallengeObjectiveType.NoDamage:
                    return objective.currentProgress >= 1f ? "No damage taken" : "In progress";

                case ChallengeObjectiveType.SpeedKill:
                    return $"{(int)objective.currentProgress} / {(int)objective.objectiveTarget} kills";

                case ChallengeObjectiveType.PerfectClear:
                    return objective.currentProgress >= 1f ? "Perfect!" : "In progress";

                default:
                    return $"{objective.currentProgress:F1} / {objective.objectiveTarget:F1}";
            }
        }

        #endregion

        #region Event Handlers

        private void OnDailySeedChanged(int seed)
        {
            UpdateDailyUI();
        }

        private void OnDailyChallengesSelected(List<ChallengeConfig> challenges)
        {
            UpdateDailyUI();
        }

        private void OnDailyCompleted()
        {
            UpdateDailyUI();
        }

        private void OnWeeklySeedChanged(int seed)
        {
            UpdateWeeklyUI();
        }

        private void OnWeeklyChallengesSelected(List<ChallengeConfig> challenges)
        {
            UpdateWeeklyUI();
        }

        private void OnWeeklyCompleted()
        {
            UpdateWeeklyUI();
        }

        private void OnObjectiveCompleted(LevelObjective objective)
        {
            if (objectivesPanel != null && objectivesPanel.activeSelf)
            {
                PopulateObjectivesList();
            }
        }

        #endregion

        #region Public API

        public void Show()
        {
            if (mainPanel != null)
            {
                mainPanel.SetActive(true);
            }
            UpdateUI();
        }

        public void Hide()
        {
            if (mainPanel != null)
            {
                mainPanel.SetActive(false);
            }
            HideObjectivesPanel();
        }

        public void Toggle()
        {
            if (mainPanel != null && mainPanel.activeSelf)
            {
                Hide();
            }
            else
            {
                Show();
            }
        }

        #endregion

        private void OnDestroy()
        {
            // Unsubscribe from events
            if (dailyManager != null)
            {
                dailyManager.OnDailySeedGenerated -= OnDailySeedChanged;
                dailyManager.OnDailyChallengesSelected -= OnDailyChallengesSelected;
                dailyManager.OnDailyChallengeCompleted -= OnDailyCompleted;
            }

            if (weeklyManager != null)
            {
                weeklyManager.OnWeeklySeedGenerated -= OnWeeklySeedChanged;
                weeklyManager.OnWeeklyChallengesSelected -= OnWeeklyChallengesSelected;
                weeklyManager.OnWeeklyChallengeCompleted -= OnWeeklyCompleted;
            }

            if (challengeMode != null)
            {
                challengeMode.OnLevelObjectiveCompleted -= OnObjectiveCompleted;
            }
        }
    }
}
