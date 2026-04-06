using UnityEngine;
using UnityEngine.UI;
using SciFiRogueLite.Player;
using SciFiRogueLite.Tutorial;

namespace SciFiRogueLite.UI
{
    /// <summary>
    /// Settings menu controller for game options.
    /// Per UI-002: Aim assist toggle for accessibility.
    /// Per D-19: Toggleable aim assist in settings.
    /// </summary>
    public class SettingsMenu : MonoBehaviour
    {
        [Header("Aim Assist Settings")]
        [Tooltip("Toggle for aim assist")]
        [SerializeField] private Toggle aimAssistToggle;

        [Header("Tutorial Settings")]
        [Tooltip("Button to reset all tutorials")]
        [SerializeField] private Button resetTutorialsButton;

        [Header("Other Settings")]
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private Dropdown qualityDropdown;

        // PlayerPrefs keys
        private const string AIM_ASSIST_KEY = "aimAssistEnabled";
        private const string VOLUME_KEY = "masterVolume";
        private const string QUALITY_KEY = "qualityLevel";

        private void Start()
        {
            // Load saved settings
            LoadSettings();

        // Setup listeners
        if (aimAssistToggle != null)
        {
            aimAssistToggle.onValueChanged.AddListener(OnAimAssistToggleChanged);
        }

        // Setup tutorial reset button (UI-004)
        if (resetTutorialsButton != null)
        {
            resetTutorialsButton.onClick.AddListener(OnResetTutorialsClicked);
        }

        if (volumeSlider != null)
            {
                volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
            }

            if (qualityDropdown != null)
            {
                qualityDropdown.onValueChanged.AddListener(OnQualityChanged);
            }
        }

        /// <summary>
        /// Load saved settings from PlayerPrefs.
        /// Per T-02-05-03: Clamp saved values to valid range.
        /// </summary>
        private void LoadSettings()
        {
            // Load aim assist setting (default: enabled)
            int aimAssistValue = PlayerPrefs.GetInt(AIM_ASSIST_KEY, 1);
            // T-02-05-03: Clamp to valid range (0 or 1)
            aimAssistValue = Mathf.Clamp(aimAssistValue, 0, 1);
            bool aimAssistEnabled = aimAssistValue == 1;

            if (aimAssistToggle != null)
            {
                aimAssistToggle.isOn = aimAssistEnabled;
            }

            // Apply to AimAssist component
            if (AimAssist.Instance != null)
            {
                AimAssist.Instance.SetAssistEnabled(aimAssistEnabled);
            }

            // Load volume setting
            if (volumeSlider != null)
            {
                float volume = PlayerPrefs.GetFloat(VOLUME_KEY, 1f);
                volumeSlider.value = volume;
            }

            // Load quality setting
            if (qualityDropdown != null)
            {
                int quality = PlayerPrefs.GetInt(QUALITY_KEY, QualitySettings.GetQualityLevel());
                qualityDropdown.value = quality;
            }
        }

        /// <summary>
        /// Handle aim assist toggle change.
        /// Saves to PlayerPrefs and updates AimAssist component.
        /// Per UI-002: Aim assist toggle in settings.
        /// </summary>
        private void OnAimAssistToggleChanged(bool enabled)
        {
            // Save to PlayerPrefs (T-02-05-03: value is 0 or 1)
            PlayerPrefs.SetInt(AIM_ASSIST_KEY, enabled ? 1 : 0);
            PlayerPrefs.Save();

            // Apply to AimAssist component
            if (AimAssist.Instance != null)
            {
                AimAssist.Instance.SetAssistEnabled(enabled);
            }
            else
            {
                Debug.LogWarning("[SettingsMenu] AimAssist instance not found");
            }
        }

        /// <summary>
        /// Handle volume slider change.
        /// </summary>
        private void OnVolumeChanged(float volume)
        {
            PlayerPrefs.SetFloat(VOLUME_KEY, volume);
            PlayerPrefs.Save();

            // Apply to AudioListener
            AudioListener.volume = volume;
        }

        /// <summary>
        /// Handle quality dropdown change.
        /// </summary>
        private void OnQualityChanged(int qualityLevel)
        {
            PlayerPrefs.SetInt(QUALITY_KEY, qualityLevel);
            PlayerPrefs.Save();

            // Apply to QualitySettings
            QualitySettings.SetQualityLevel(qualityLevel);
        }

        /// <summary>
        /// Reset all settings to defaults.
        /// </summary>
        public void ResetToDefaults()
        {
            // Reset aim assist to enabled
            if (aimAssistToggle != null)
            {
                aimAssistToggle.isOn = true;
            }

            // Reset volume to max
            if (volumeSlider != null)
            {
                volumeSlider.value = 1f;
            }

            // Reset quality to medium
            if (qualityDropdown != null)
            {
                qualityDropdown.value = QualitySettings.names.Length / 2;
            }
        }

        /// <summary>
        /// Save all settings explicitly.
        /// </summary>
        public void SaveSettings()
        {
            PlayerPrefs.Save();
        }

    /// <summary>
    /// Get current aim assist enabled state.
    /// </summary>
    public bool IsAimAssistEnabled()
    {
        return aimAssistToggle != null && aimAssistToggle.isOn;
    }

    /// <summary>
    /// Handle reset tutorials button click (UI-004).
    /// Clears all PlayerPrefs tutorial keys via TutorialSystem.
    /// </summary>
    private void OnResetTutorialsClicked()
    {
        if (TutorialSystem.Instance != null)
        {
            TutorialSystem.Instance.ResetAllTutorials();
            Debug.Log("[SettingsMenu] All tutorials have been reset.");
        }
        else
        {
            Debug.LogWarning("[SettingsMenu] TutorialSystem instance not found!");
        }
    }
}
}
