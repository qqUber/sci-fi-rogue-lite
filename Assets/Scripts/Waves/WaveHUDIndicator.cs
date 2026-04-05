using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SciFiRogueLite.Waves
{
    /// <summary>
    /// HUD indicator for current wave status, countdown and progress
    /// </summary>
    public class WaveHUDIndicator : MonoBehaviour
    {
        [Header("UI Elements")]
        public TextMeshProUGUI waveNumberText;
        public TextMeshProUGUI waveNameText;
        public TextMeshProUGUI countdownText;
        public TextMeshProUGUI enemyCountText;
        public Slider waveProgressSlider;
        public GameObject waveStartingPanel;
        public GameObject endlessModeIndicator;

        [Header("Animations")]
        public Animator hudAnimator;
        public float showDuration = 3f;

        [Header("References")]
        public WaveSpawner waveSpawner;
        public EnemyManager enemyManager;

        private void Start()
        {
            if (WaveManager.Instance != null)
            {
                SubscribeEvents();
            }
            else
            {
                Invoke(nameof(SubscribeEvents), 0.1f);
            }

            if (waveSpawner == null)
            {
                waveSpawner = FindObjectOfType<WaveSpawner>();
            }

            if (enemyManager == null)
            {
                enemyManager = FindObjectOfType<EnemyManager>();
            }

            waveStartingPanel.SetActive(false);
            endlessModeIndicator.SetActive(false);
        }

        private void SubscribeEvents()
        {
            WaveManager.Instance.OnWaveStarted += OnWaveStarted;
            WaveManager.Instance.OnWaveCompleted += OnWaveCompleted;
            WaveManager.Instance.OnWaveCountdown += OnWaveCountdown;
            WaveManager.Instance.OnEndlessModeActivated += OnEndlessModeActivated;
        }

        private void OnWaveCountdown(int countdown)
        {
            waveStartingPanel.SetActive(true);
            countdownText.text = countdown.ToString();

            if (hudAnimator != null)
            {
                hudAnimator.SetTrigger("Countdown");
            }
        }

        private void OnWaveStarted(int waveNumber)
        {
            waveStartingPanel.SetActive(false);
            
            waveNumberText.text = $"WAVE {waveNumber}";
            
            if (WaveManager.Instance.IsEndlessMode)
            {
                waveNameText.text = "ENDLESS SURVIVAL";
            }

            if (hudAnimator != null)
            {
                hudAnimator.SetTrigger("WaveStart");
            }

            CancelInvoke(nameof(HideWaveIndicator));
            Invoke(nameof(HideWaveIndicator), showDuration);

            UpdateEnemyCount();
        }

        private void OnWaveCompleted(int waveNumber)
        {
            waveNumberText.text = $"WAVE {waveNumber} COMPLETE!";
            
            if (hudAnimator != null)
            {
                hudAnimator.SetTrigger("WaveComplete");
            }

            CancelInvoke(nameof(HideWaveIndicator));
            Invoke(nameof(HideWaveIndicator), showDuration);
        }

        private void OnEndlessModeActivated()
        {
            endlessModeIndicator.SetActive(true);
            
            if (hudAnimator != null)
            {
                hudAnimator.SetTrigger("EndlessMode");
            }
        }

        private void Update()
        {
            if (WaveManager.Instance == null || enemyManager == null) return;

            UpdateEnemyCount();

            if (waveSpawner != null && waveProgressSlider != null)
            {
                float totalProgress = 0f;
                
                if (WaveManager.Instance.CurrentState == WaveState.Spawning)
                {
                    totalProgress = waveSpawner.GetSpawnProgress() * 0.7f;
                }
                else if (WaveManager.Instance.CurrentState == WaveState.Active)
                {
                    totalProgress = 0.7f + (1f - enemyManager.GetAliveEnemyRatio()) * 0.3f;
                }

                waveProgressSlider.value = Mathf.Lerp(waveProgressSlider.value, totalProgress, Time.deltaTime * 5f);
            }
        }

        private void UpdateEnemyCount()
        {
            if (enemyCountText != null && enemyManager != null)
            {
                enemyCountText.text = $"ENEMIES: {enemyManager.GetAliveEnemyCount()}";
            }
        }

        private void HideWaveIndicator()
        {
            if (hudAnimator != null)
            {
                hudAnimator.SetTrigger("Hide");
            }
        }

        private void OnDestroy()
        {
            if (WaveManager.Instance != null)
            {
                WaveManager.Instance.OnWaveStarted -= OnWaveStarted;
                WaveManager.Instance.OnWaveCompleted -= OnWaveCompleted;
                WaveManager.Instance.OnWaveCountdown -= OnWaveCountdown;
                WaveManager.Instance.OnEndlessModeActivated -= OnEndlessModeActivated;
            }
        }
    }
}
