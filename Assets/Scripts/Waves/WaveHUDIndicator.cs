using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

namespace SciFiRogueLite.Waves
{
    /// <summary>
    /// HUD indicator for wave progress display.
    /// Shows current wave, enemies remaining, progress bar, and countdown timer.
    /// </summary>
    public class WaveHUDIndicator : MonoBehaviour
    {
        [Header("UI References")]
        [Tooltip("Panel containing all wave UI elements")]
        public GameObject wavePanel;

        [Tooltip("Text showing current wave number")]
        public TextMeshProUGUI waveNumberText;

        [Tooltip("Text showing enemies remaining")]
        public TextMeshProUGUI enemiesRemainingText;

        [Tooltip("Progress bar fill")]
        public Image progressBar;

        [Tooltip("Text showing countdown timer")]
        public TextMeshProUGUI countdownText;

        [Tooltip("Emergency event warning text")]
        public TextMeshProUGUI emergencyWarningText;

        [Tooltip("Wave state indicator text")]
        public TextMeshProUGUI stateText;

        [Header("Settings")]
        [Tooltip("Show wave panel on start")]
        public bool showOnStart = true;

        [Tooltip("Update frequency in seconds")]
        public float updateFrequency = 0.1f;

        private WaveManager waveManager;
        private float timer;
        private bool isActive = false;

        private void Start()
        {
            waveManager = WaveManager.Instance;
            
            if (waveManager == null)
            {
                Debug.LogWarning("WaveManager not found - WaveHUDIndicator disabled.");
                enabled = false;
                return;
            }

            // Subscribe to wave events
            waveManager.OnWaveStateChanged += HandleWaveStateChanged;
            waveManager.OnEnemiesRemainingChanged += HandleEnemiesRemainingChanged;
            waveManager.OnWaveCompleted += HandleWaveCompleted;

            // Initial state
            wavePanel.SetActive(showOnStart);
            UpdateDisplay();

            isActive = true;
        }

        private void OnDestroy()
        {
            if (waveManager != null)
            {
                waveManager.OnWaveStateChanged -= HandleWaveStateChanged;
                waveManager.OnEnemiesRemainingChanged -= HandleEnemiesRemainingChanged;
                waveManager.OnWaveCompleted -= HandleWaveCompleted;
            }
        }

        private void Update()
        {
            if (!isActive || waveManager == null) return;

            // Update countdown during grace period
            if (waveManager.State == WaveState.GracePeriod)
            {
                timer -= Time.deltaTime;
                UpdateCountdownDisplay();
            }

            // Update progress bar
            UpdateProgressBar();
        }

        private void HandleWaveStateChanged(int waveNumber, WaveState state)
        {
            UpdateDisplay();
            
            // Handle state-specific UI
            switch (state)
            {
                case WaveState.GracePeriod:
                    timer = waveManager.waveConfig.gracePeriod;
                    stateText.text = "NEXT WAVE IN";
                    stateText.color = Color.yellow;
                    break;
                    
                case WaveState.Active:
                    stateText.text = "WAVE ACTIVE";
                    stateText.color = Color.green;
                    break;
                    
                case WaveState.Completed:
                    stateText.text = "WAVES COMPLETE!";
                    stateText.color = Color.cyan;
                    break;
                    
                case WaveState.Emergency:
                    stateText.text = "EMERGENCY EVENT!";
                    stateText.color = Color.red;
                    ShowEmergencyWarning(true);
                    break;
            }
        }

        private void HandleEnemiesRemainingChanged(int remaining)
        {
            UpdateEnemiesDisplay(remaining);
        }

        private void HandleWaveCompleted(WaveCompletedEventArgs args)
        {
            ShowEmergencyWarning(false);
            
            // Flash completion feedback
            if (waveNumberText != null)
            {
                StartCoroutine(FlashText(waveNumberText, Color.green));
            }
        }

        private void UpdateDisplay()
        {
            if (waveManager == null) return;

            // Wave number
            if (waveNumberText != null)
            {
                waveNumberText.text = $"WAVE {waveManager.CurrentWave}/{waveManager.maxWaves}";
            }

            // Enemies remaining
            UpdateEnemiesDisplay(waveManager.EnemiesRemaining);

            // State
            if (stateText != null)
            {
                stateText.text = waveManager.State.ToString().ToUpper();
            }

            // Emergency warning
            ShowEmergencyWarning(waveManager.IsEmergencyEvent);
        }

        private void UpdateEnemiesDisplay(int remaining)
        {
            if (enemiesRemainingText != null)
            {
                enemiesRemainingText.text = $"Enemies: {remaining}";
            }
        }

        private void UpdateProgressBar()
        {
            if (progressBar == null || waveManager == null) return;

            float progress = waveManager.GetWaveProgress();
            progressBar.fillAmount = progress;
            
            // Color based on progress
            if (progress >= 1f)
            {
                progressBar.color = Color.green;
            }
            else if (progress >= 0.5f)
            {
                progressBar.color = Color.yellow;
            }
            else
            {
                progressBar.color = Color.red;
            }
        }

        private void UpdateCountdownDisplay()
        {
            if (countdownText == null) return;

            if (waveManager.State == WaveState.GracePeriod)
            {
                countdownText.text = Mathf.CeilToInt(timer).ToString();
                countdownText.gameObject.SetActive(true);
            }
            else
            {
                countdownText.gameObject.SetActive(false);
            }
        }

        private void ShowEmergencyWarning(bool show)
        {
            if (emergencyWarningText != null)
            {
                emergencyWarningText.gameObject.SetActive(show);
                
                if (show)
                {
                    // Pulsing effect
                    emergencyWarningText.color = Color.Lerp(Color.red, Color.yellow, Mathf.PingPong(Time.time * 2f, 1f));
                }
            }
        }

        private System.Collections.IEnumerator FlashText(TextMeshProUGUI text, Color flashColor)
        {
            Color original = text.color;
            text.color = flashColor;
            yield return new WaitForSeconds(0.3f);
            text.color = original;
        }

        /// <summary>
        /// Show/hide the wave panel.
        /// </summary>
        public void SetPanelVisible(bool visible)
        {
            wavePanel.SetActive(visible);
        }

        /// <summary>
        /// Force update of all display elements.
        /// </summary>
        public void ForceUpdate()
        {
            UpdateDisplay();
            UpdateProgressBar();
        }
    }
}
