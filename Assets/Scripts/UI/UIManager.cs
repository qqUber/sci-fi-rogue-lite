using UnityEngine;
using System;
using TMPro;

namespace SciFiRogueLite.UI
{
    /// <summary>
    /// Central UI manager singleton for coordinating all UI elements.
    /// Handles interaction prompts, notifications, and UI state.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        private static UIManager _instance;
        
        /// <summary>
        /// Singleton instance for global access.
        /// </summary>
        public static UIManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindAnyObjectByType<UIManager>();
                    if (_instance == null)
                    {
                        var go = new GameObject("UIManager");
                        _instance = go.AddComponent<UIManager>();
                        DontDestroyOnLoad(go);
                    }
                }
                return _instance;
            }
        }

        [Header("UI References")]
        [SerializeField] private GameObject interactionPromptPanel;
        [SerializeField] private TextMeshProUGUI interactionPromptText;

        /// <summary>
        /// Event fired when interaction prompt visibility changes.
        /// </summary>
        public event Action<bool> OnInteractionPromptChanged;

        private string currentPromptText = "";
        private bool isPromptVisible = false;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Show interaction prompt with specified text.
        /// Called by NPCs and interactables when player approaches.
        /// </summary>
        /// <param name="text">The prompt text to display (e.g., "Talk to Merchant")</param>
        public void ShowInteractionPrompt(string text)
        {
            currentPromptText = text;
            isPromptVisible = true;

            if (interactionPromptPanel != null)
            {
                interactionPromptPanel.SetActive(true);
            }

            if (interactionPromptText != null)
            {
                interactionPromptText.text = text;
            }

            OnInteractionPromptChanged?.Invoke(true);
        }

        /// <summary>
        /// Hide interaction prompt.
        /// Called by NPCs and interactables when player leaves range.
        /// </summary>
        public void HideInteractionPrompt()
        {
            currentPromptText = "";
            isPromptVisible = false;

            if (interactionPromptPanel != null)
            {
                interactionPromptPanel.SetActive(false);
            }

            OnInteractionPromptChanged?.Invoke(false);
        }

        /// <summary>
        /// Update interaction prompt text without changing visibility.
        /// </summary>
        public void UpdateInteractionPrompt(string text)
        {
            currentPromptText = text;
            if (interactionPromptText != null && isPromptVisible)
            {
                interactionPromptText.text = text;
            }
        }

        /// <summary>
        /// Check if interaction prompt is currently visible.
        /// </summary>
        public bool IsInteractionPromptVisible() => isPromptVisible;

        /// <summary>
        /// Get current interaction prompt text.
        /// </summary>
        public string GetInteractionPromptText() => currentPromptText;

        /// <summary>
        /// Show a notification message.
        /// Used for quest updates, achievement notifications, etc.
        /// </summary>
        public void ShowNotification(string message, float duration = 3f)
        {
            // Notification system implementation
            // Would integrate with notification UI prefab
            Debug.Log($"[UIManager] Notification: {message}");
        }
    }
}
