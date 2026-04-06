using UnityEngine;

namespace SciFiRogueLite.Tutorial
{
    /// <summary>
    /// Trigger conditions for tutorials.
    /// Per D-25: Contextual triggers (hints appear when encountering new mechanics).
    /// </summary>
    public enum TutorialTrigger
    {
        Manual,                 // Manually triggered by developer
        FirstWeaponPickup,      // Triggered on first weapon pickup
        FirstEnemyEncounter,    // Triggered on first enemy encounter
        FirstBossEncounter,     // Triggered on first boss encounter
        FirstSynergyActivation  // Triggered on first synergy activation
    }

    /// <summary>
    /// Tutorial content ScriptableObject.
    /// Per D-24: First-time-only (tutorialID used for PlayerPrefs check).
    /// Per D-25: Contextual triggers (triggerCondition determines when to show).
    /// Per D-26: Dismissible (displayDuration can be 0 for manual dismiss only).
    /// </summary>
    [CreateAssetMenu(fileName = "TutorialData", menuName = "SciFiRogueLite/Tutorial/Tutorial Data")]
    public class TutorialData : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Unique identifier for PlayerPrefs storage")]
        public string tutorialID;

        [Tooltip("Display name for editor reference")]
        public string displayName;

        [Header("Content")]
        [Tooltip("Hint text to display to player")]
        [TextArea(3, 6)]
        public string hintText;

        [Tooltip("Optional icon to display with hint")]
        public Sprite hintIcon;

        [Header("Trigger")]
        [Tooltip("When this tutorial should trigger")]
        public TutorialTrigger triggerCondition;

        [Header("Display")]
        [Tooltip("How long to display (0 = manual dismiss only)")]
        [Range(0f, 30f)]
        public float displayDuration = 5f;

        [Tooltip("Whether gameplay should pause during hint")]
        public bool pauseGameplay = false;

        /// <summary>
        /// Validate tutorial data on save.
        /// </summary>
        private void OnValidate()
        {
            // Auto-generate tutorialID from display name if empty
            if (string.IsNullOrEmpty(tutorialID) && !string.IsNullOrEmpty(displayName))
            {
                tutorialID = displayName.ToLower().Replace(" ", "_");
            }

            // Ensure tutorialID is valid
            if (string.IsNullOrEmpty(tutorialID))
            {
                Debug.LogWarning($"[TutorialData] Tutorial '{name}' has no tutorialID assigned.");
            }
        }

        /// <summary>
        /// Get the PlayerPrefs key for this tutorial.
        /// </summary>
        public string GetPlayerPrefsKey()
        {
            return $"tutorial_{tutorialID}";
        }
    }
}
