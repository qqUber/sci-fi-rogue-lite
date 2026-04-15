using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SciFiRogueLite.Combat;

namespace SciFiRogueLite.UI
{
    public class GameHUD : MonoBehaviour
    {
        [Header("Health")]
        [SerializeField] private Slider healthSlider;
        [SerializeField] private TMP_Text healthText;
        [SerializeField] private Image healthFill;
        [SerializeField] private Gradient healthGradient;
        
        [Header("Wave Info")]
        [SerializeField] private TMP_Text waveText;
        [SerializeField] private TMP_Text enemiesRemainingText;
        
        [Header("Damage Feedback")]
        [SerializeField] private Image damageOverlay;
        [SerializeField] private float damageFlashDuration = 0.2f;
        
        private CharacterHealth playerHealth;
        private Color damageOverlayColor;
        
        private void Start()
        {
            FindPlayer();
            
            if (healthSlider != null)
            {
                healthSlider.maxValue = 100f;
                healthSlider.value = 100f;
            }
            
            if (damageOverlay != null)
            {
                damageOverlayColor = damageOverlay.color;
                damageOverlayColor.a = 0f;
                damageOverlay.color = damageOverlayColor;
            }
            
            UpdateWaveInfo(1, 0);
        }
        
        private void FindPlayer()
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerHealth = player.GetComponent<CharacterHealth>();
                if (playerHealth != null)
                {
                    playerHealth.OnHealthChanged += UpdateHealthUI;
                    playerHealth.OnDamageTaken += OnDamageTaken;
                    UpdateHealthUI(playerHealth.Health, playerHealth.MaxHealth);
                }
            }
        }
        
        private void UpdateHealthUI(float current, float max)
        {
            if (healthSlider != null)
            {
                healthSlider.value = current / max;
            }
            
            if (healthText != null)
            {
                healthText.text = $"{Mathf.Ceil(current)} / {max}";
            }
            
            if (healthFill != null && healthGradient != null)
            {
                healthFill.color = healthGradient.Evaluate(current / max);
            }
        }
        
        private void OnDamageTaken(float damage)
        {
            if (damageOverlay != null)
            {
                StartCoroutine(DamageFlash());
            }
        }
        
        private System.Collections.IEnumerator DamageFlash()
        {
            float elapsed = 0f;
            while (elapsed < damageFlashDuration)
            {
                float alpha = Mathf.Lerp(0.5f, 0f, elapsed / damageFlashDuration);
                damageOverlayColor.a = alpha;
                damageOverlay.color = damageOverlayColor;
                elapsed += Time.deltaTime;
                yield return null;
            }
            damageOverlayColor.a = 0f;
            damageOverlay.color = damageOverlayColor;
        }
        
        public void UpdateWaveInfo(int wave, int enemiesRemaining)
        {
            if (waveText != null)
            {
                waveText.text = $"Wave {wave}";
            }
            
            if (enemiesRemainingText != null)
            {
                enemiesRemainingText.text = $"Enemies: {enemiesRemaining}";
            }
        }
    }
}
