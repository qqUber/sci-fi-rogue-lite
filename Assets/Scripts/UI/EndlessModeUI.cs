using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SciFiRogueLite.Gameplay;

namespace SciFiRogueLite.UI
{
    /// <summary>
    /// UI for endless mode HUD and score tracking.
    /// Displays current wave, difficulty, and real-time score.
    /// </summary>
    public class EndlessModeUI : MonoBehaviour
    {
        [Header("UI Components")]
        [SerializeField] private GameObject endlessModePanel;
        [SerializeField] private TextMeshProUGUI waveNumberText;
        [SerializeField] private TextMeshProUGUI difficultyText;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI eliteChanceText;
        [SerializeField] private Slider difficultySlider;

        [Header("Visual")]
        [SerializeField] private Color normalWaveColor = Color.white;
        [SerializeField] private Color dangerWaveColor = new Color(1f, 0.4f, 0.4f);
        [SerializeField] private float dangerThreshold = 2.0f; // Difficulty threshold for danger color

        [Header("High Score UI")]
        [SerializeField] private TextMeshProUGUI highScoreText;
        [SerializeField] private TextMeshProUGUI currentRunScoreText;

        private EndlessModeManager endlessManager;
        private ChallengeMode challengeMode;
        private int displayedScore = 0;
        private float scoreAnimationSpeed = 5f;

        private void Start()
        {
            endlessManager = EndlessModeManager.Instance;
            challengeMode = ChallengeMode.Instance;

            if (endlessManager != null)
            {
                endlessManager.OnEndlessModeActivated += OnEndlessModeActivated;
                endlessManager.OnEndlessWaveStarted += OnEndlessWaveStarted;
                endlessManager.OnDifficultyIncreased += OnDifficultyIncreased;
                endlessManager.OnScoreUpdated += OnScoreUpdated;
            }

            // Hide initially
            if (endlessModePanel != null)
            {
                endlessModePanel.SetActive(false);
            }
        }

        private void Update()
        {
            // Animate score counter
            if (displayedScore != endlessManager?.CurrentScore)
            {
                displayedScore = endlessManager?.CurrentScore ?? 0;
                if (scoreText != null)
                {
                    scoreText.text = $"SCORE: {displayedScore:N0}";
                }
                if (currentRunScoreText != null)
                {
                    currentRunScoreText.text = $"Current: {displayedScore:N0}";
                }
            }
        }

        private void OnEndlessModeActivated()
        {
            if (endlessModePanel != null)
            {
                endlessModePanel.SetActive(true);
            }

            displayedScore = 0;
            UpdateUI();
            UpdateHighScoreDisplay();
        }

        private void OnEndlessWaveStarted(int waveNumber)
        {
            UpdateUI();
        }

        private void OnDifficultyIncreased(int waveNumber, float difficulty)
        {
            if (difficultyText != null)
            {
                difficultyText.text = $"DIFFICULTY: {difficulty:F2}x";
                
                // Change color based on difficulty
                difficultyText.color = difficulty >= dangerThreshold ? dangerWaveColor : normalWaveColor;
            }

            if (difficultySlider != null)
            {
                difficultySlider.value = Mathf.Clamp01(difficulty / 10f); // Normalize to 0-1 for up to 10x difficulty
            }
        }

        private void OnScoreUpdated(int score)
        {
            // Score animation handled in Update
        }

        private void UpdateUI()
        {
            if (endlessManager == null) return;

            // Wave number
            if (waveNumberText != null)
            {
                waveNumberText.text = $"WAVE {endlessManager.EndlessWaveNumber}";
            }

            // Difficulty
            if (difficultyText != null)
            {
                float diff = endlessManager.CurrentDifficultyMultiplier;
                difficultyText.text = $"DIFFICULTY: {diff:F2}x";
                difficultyText.color = diff >= dangerThreshold ? dangerWaveColor : normalWaveColor;
            }

            // Elite chance
            if (eliteChanceText != null)
            {
                eliteChanceText.text = $"ELITE: {endlessManager.CurrentEliteChance:P0}";
            }

            // Score
            if (scoreText != null)
            {
                scoreText.text = $"SCORE: {displayedScore:N0}";
            }

            // Difficulty slider
            if (difficultySlider != null)
            {
                float diff = endlessManager.CurrentDifficultyMultiplier;
                difficultySlider.value = Mathf.Clamp01(diff / 10f);
            }
        }

        private void UpdateHighScoreDisplay()
        {
            if (highScoreText != null)
            {
                int highScore = GetHighScore();
                highScoreText.text = $"HIGH SCORE: {highScore:N0}";
            }
        }

        /// <summary>
        /// Get the high score for current challenge combination.
        /// Includes checksum validation to prevent tampering.
        /// </summary>
        public int GetHighScore()
        {
            string challengeId = challengeMode?.GetChallengeCombinationId() ?? "none";
            string key = $"EndlessHighScore_{challengeId}";
            string checksumKey = $"EndlessHighScoreChecksum_{challengeId}";
            
            int storedScore = PlayerPrefs.GetInt(key, 0);
            int storedChecksum = PlayerPrefs.GetInt(checksumKey, 0);
            
            // Validate checksum
            if (storedScore > 0 && !ValidateChecksum(storedScore, storedChecksum))
            {
                Debug.LogWarning($"EndlessModeUI: Checksum mismatch for high score, resetting");
                PlayerPrefs.DeleteKey(key);
                PlayerPrefs.DeleteKey(checksumKey);
                return 0;
            }
            
            return storedScore;
        }

        /// <summary>
        /// Generate a simple checksum for score validation.
        /// </summary>
        private int GenerateChecksum(int score)
        {
            // Simple XOR-based checksum with secret multiplier
            const int secret = 0xDEADBEEF;
            return (score ^ secret) ^ (score >> 16);
        }

        /// <summary>
        /// Validate score against stored checksum.
        /// </summary>
        private bool ValidateChecksum(int score, int storedChecksum)
        {
            return GenerateChecksum(score) == storedChecksum;
        }

        /// <summary>
        /// Save current score as high score if it's higher.
        /// Includes checksum for tamper detection.
        /// </summary>
        public void TrySaveHighScore()
        {
            if (endlessManager == null) return;

            int currentScore = endlessManager.CurrentScore;
            int highScore = GetHighScore();

            if (currentScore > highScore)
            {
                string challengeId = challengeMode?.GetChallengeCombinationId() ?? "none";
                string key = $"EndlessHighScore_{challengeId}";
                string checksumKey = $"EndlessHighScoreChecksum_{challengeId}";
                
                int checksum = GenerateChecksum(currentScore);
                PlayerPrefs.SetInt(key, currentScore);
                PlayerPrefs.SetInt(checksumKey, checksum);
                PlayerPrefs.Save();

                Debug.Log($"EndlessModeUI: New high score saved: {currentScore} for challenges '{challengeId}'");
                UpdateHighScoreDisplay();
            }
        }

        /// <summary>
        /// Show/hide endless mode UI.
        /// </summary>
        public void SetVisible(bool visible)
        {
            if (endlessModePanel != null)
            {
                endlessModePanel.SetActive(visible);
            }
        }

        /// <summary>
        /// Get the best score for a specific challenge combination.
        /// Includes checksum validation.
        /// </summary>
        public static int GetChallengeHighScore(string challengeCombinationId)
        {
            string key = $"EndlessHighScore_{challengeCombinationId}";
            string checksumKey = $"EndlessHighScoreChecksum_{challengeCombinationId}";
            
            int storedScore = PlayerPrefs.GetInt(key, 0);
            int storedChecksum = PlayerPrefs.GetInt(checksumKey, 0);
            
            // Validate checksum
            if (storedScore > 0)
            {
                int calculatedChecksum = (storedScore ^ 0xDEADBEEF) ^ (storedScore >> 16);
                if (calculatedChecksum != storedChecksum)
                {
                    // Invalid - clear corrupted data
                    PlayerPrefs.DeleteKey(key);
                    PlayerPrefs.DeleteKey(checksumKey);
                    return 0;
                }
            }
            
            return storedScore;
        }

        /// <summary>
        /// Get all high scores (for leaderboard display).
        /// </summary>
        public static Dictionary<string, int> GetAllHighScores()
        {
            var scores = new Dictionary<string, int>();
            foreach (string key in PlayerPrefs.GetAllKeys())
            {
                if (key.StartsWith("EndlessHighScore_"))
                {
                    string challengeId = key.Replace("EndlessHighScore_", "");
                    scores[challengeId] = PlayerPrefs.GetInt(key);
                }
            }
            return scores;
        }

        private void OnDestroy()
        {
            if (endlessManager != null)
            {
                endlessManager.OnEndlessModeActivated -= OnEndlessModeActivated;
                endlessManager.OnEndlessWaveStarted -= OnEndlessWaveStarted;
                endlessManager.OnDifficultyIncreased -= OnDifficultyIncreased;
                endlessManager.OnScoreUpdated -= OnScoreUpdated;
            }
        }
    }
}
