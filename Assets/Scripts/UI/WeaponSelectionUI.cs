using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using SciFiRogueLite.Data;
using SciFiRogueLite.Progression;

namespace SciFiRogueLite.UI
{
    /// <summary>
    /// Weapon selection UI for loadout screen.
    /// Per T-02-07: Shows unlocked weapons, hides locked ones.
    /// Per D-13: All content unlocked by default for EA launch.
    /// </summary>
    public class WeaponSelectionUI : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("Container for weapon slots")]
        public Transform weaponSlotContainer;

        [Tooltip("Prefab for weapon slot UI")]
        public GameObject weaponSlotPrefab;

        [Header("Settings")]
        [Tooltip("Enable unlock checks (disable for EA launch per D-13)")]
        public bool enableUnlockChecks = false; // Disabled for EA launch

        [Tooltip("Debug toggle to simulate locked items")]
        public bool debugToggle = false;

        [Header("Visual")]
        [Tooltip("Color for unlocked weapons")]
        public Color unlockedColor = Color.white;

        [Tooltip("Color for locked weapons (grayed out)")]
        public Color lockedColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);

        [Tooltip("Icon for locked weapons")]
        public Sprite lockedIcon;

        private List<WeaponData> availableWeapons = new List<WeaponData>();

        private void Start()
        {
            RefreshWeaponList();
        }

        /// <summary>
        /// Refresh the weapon list display.
        /// Per T-02-07: Check unlock status, show/hide weapons.
        /// </summary>
        public void RefreshWeaponList()
        {
            // Clear existing slots
            foreach (Transform child in weaponSlotContainer)
            {
                Destroy(child.gameObject);
            }

            // Get all weapons from database
            // TODO: Load from WeaponDatabase when implemented
            // For now, use WeaponData assets in Resources
            WeaponData[] allWeapons = Resources.LoadAll<WeaponData>("Weapons");

            if (allWeapons == null || allWeapons.Length == 0)
            {
                Debug.LogWarning("[WeaponSelectionUI] No weapons found in Resources/Weapons");
                return;
            }

            foreach (WeaponData weapon in allWeapons)
            {
                bool isUnlocked = CheckWeaponUnlocked(weapon);

                // Per D-13: All content unlocked by default for EA
                // If unlock checks disabled, show all weapons
                if (!enableUnlockChecks || isUnlocked)
                {
                    CreateWeaponSlot(weapon, true);
                }
                else if (debugToggle)
                {
                    // Debug mode: show locked weapons as grayed out
                    CreateWeaponSlot(weapon, false);
                }
                // else: hide locked weapon
            }
        }

        /// <summary>
        /// Check if weapon is unlocked.
        /// Per T-02-07: Use UnlockManager.IsItemUnlocked.
        /// </summary>
        private bool CheckWeaponUnlocked(WeaponData weapon)
        {
            if (weapon == null) return false;

            string weaponID = !string.IsNullOrEmpty(weapon.weaponName) ? weapon.weaponName : weapon.name;

            if (UnlockManager.Instance != null)
            {
                return UnlockManager.Instance.IsItemUnlocked(weaponID, ItemType.Weapon);
            }

            // Default: unlocked (EA launch behavior)
            return true;
        }

        /// <summary>
        /// Create a weapon slot UI element.
        /// </summary>
        private void CreateWeaponSlot(WeaponData weapon, bool isUnlocked)
        {
            if (weaponSlotPrefab == null || weaponSlotContainer == null) return;

            GameObject slot = Instantiate(weaponSlotPrefab, weaponSlotContainer);

            // Set weapon icon
            Image iconImage = slot.GetComponentInChildren<Image>();
            if (iconImage != null)
            {
                if (isUnlocked)
                {
                    iconImage.sprite = weapon.icon;
                    iconImage.color = unlockedColor;
                }
                else
                {
                    iconImage.sprite = lockedIcon != null ? lockedIcon : weapon.icon;
                    iconImage.color = lockedColor;
                }
            }

            // Set weapon name
            TMP_Text nameText = slot.GetComponentInChildren<TMP_Text>();
            if (nameText != null)
            {
                nameText.text = isUnlocked ? weapon.weaponName : "???";
                nameText.color = isUnlocked ? Color.white : lockedColor;
            }

            // Add button interaction
            Button button = slot.GetComponent<Button>();
            if (button != null)
            {
                button.interactable = isUnlocked;
                if (isUnlocked)
                {
                    // Capture weapon reference for closure
                    WeaponData capturedWeapon = weapon;
                    button.onClick.AddListener(() => OnWeaponSelected(capturedWeapon));
                }
            }
        }

        /// <summary>
        /// Handle weapon selection.
        /// </summary>
        private void OnWeaponSelected(WeaponData weapon)
        {
            if (weapon == null) return;

            Debug.Log($"[WeaponSelectionUI] Selected weapon: {weapon.weaponName}");

            // TODO: Wire to PlayerController or inventory system
            // Example: PlayerController.Instance.EquipWeapon(weapon);
        }

        /// <summary>
        /// Toggle unlock checks (for testing).
        /// </summary>
        public void SetUnlockChecksEnabled(bool enabled)
        {
            enableUnlockChecks = enabled;
            RefreshWeaponList();
        }

        /// <summary>
        /// Toggle debug mode (for testing).
        /// </summary>
        public void SetDebugMode(bool enabled)
        {
            debugToggle = enabled;
            RefreshWeaponList();
        }
    }
}
