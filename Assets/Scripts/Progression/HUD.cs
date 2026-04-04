using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SciFiRogueLite.Progression;

namespace SciFiRogueLite.UI
{
    /// <summary>
    /// In-run HUD displaying health, weapon, scrap counter, and room number.
    /// Style: High contrast, minimal chrome, readable at distance.
    /// </summary>
    public class HUD : MonoBehaviour
    {
        [Header("Health")]
        public Image healthBarFill;
        public TextMeshProUGUI healthText;
        public float smoothSpeed = 5f;

        [Header("Weapon")]
        public Image weaponIcon;
        public TextMeshProUGUI weaponName;
        public TextMeshProUGUI ammoDisplay;

        [Header("Currency")]
        public TextMeshProUGUI scrapCounter;
        public Image scrapIcon;

        [Header("Room Info")]
        public TextMeshProUGUI roomCounter;
        public TextMeshProUGUI zoneIndicator;

        [Header("Skill Indicators")]
        public Transform activeEffectsContainer;

        private float targetHealthFill = 1f;

        private void Start()
        {
            // Initialize from progression
            if (ProgressionManager.Instance?.currentRun != null)
            {
                UpdateHealth(
                    ProgressionManager.Instance.currentRun.currentHealth,
                    ProgressionManager.Instance.currentRun.maxHealth
                );
                UpdateScrap(CurrencySystem.Instance?.scrap ?? 0);
                UpdateRoom(ProgressionManager.Instance.currentRoom);
            }
        }

        private void Update()
        {
            // Smooth health bar transition
            if (healthBarFill != null)
            {
                healthBarFill.fillAmount = Mathf.Lerp(
                    healthBarFill.fillAmount,
                    targetHealthFill,
                    Time.deltaTime * smoothSpeed
                );
            }
        }

        /// <summary>
        /// Update health bar display.
        /// </summary>
        /// <param name="current">Current health value</param>
        /// <param name="max">Maximum health value</param>
        public void UpdateHealth(float current, float max)
        {
            if (healthBarFill != null)
            {
                targetHealthFill = current / max;
            }
            
            if (healthText != null)
            {
                healthText.text = $"{Mathf.CeilToInt(current)}/{Mathf.CeilToInt(max)}";
            }
        }

        /// <summary>
        /// Update scrap counter display.
        /// </summary>
        public void UpdateScrap(int amount)
        {
            if (scrapCounter != null)
            {
                scrapCounter.text = amount.ToString();
            }
        }

        /// <summary>
        /// Update room counter display.
        /// </summary>
        public void UpdateRoom(int roomNum)
        {
            if (roomCounter != null)
            {
                roomCounter.text = $"ROOM {roomNum}";
            }
        }

        /// <summary>
        /// Update zone indicator.
        /// </summary>
        public void UpdateZone(int zoneNum)
        {
            if (zoneIndicator != null)
            {
                zoneIndicator.text = $"ZONE {zoneNum}";
            }
        }

        /// <summary>
        /// Update weapon display.
        /// </summary>
        public void UpdateWeapon(Sprite icon, string weaponNameText, string ammo = null)
        {
            if (weaponIcon != null && icon != null)
            {
                weaponIcon.sprite = icon;
            }
            
            if (this.weaponName != null && weaponNameText != null)
            {
                this.weaponName.text = weaponNameText;
            }
            
            if (ammoDisplay != null && ammo != null)
            {
                ammoDisplay.text = ammo;
            }
        }

        /// <summary>
        /// Show damage feedback (screen flash, shake).
        /// </summary>
        public void ShowDamageTaken()
        {
            // Can implement camera shake or red flash here
            // Placeholder for visual feedback system integration
        }

        /// <summary>
        /// Show healing feedback.
        /// </summary>
        public void ShowHealing()
        {
            // Placeholder for healing effect
        }

        /// <summary>
        /// Hide HUD (e.g., during pause menu).
        /// </summary>
        public void Hide()
        {
            gameObject.SetActive(false);
        }

        /// <summary>
        /// Show HUD.
        /// </summary>
        public void Show()
        {
            gameObject.SetActive(true);
        }
    }
}