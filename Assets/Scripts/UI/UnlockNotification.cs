using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

namespace SciFiRogueLite.UI
{
    /// <summary>
    /// Unlock notification UI component.
    /// Per T-02-07: Non-blocking notification on first weapon pickup.
    /// Shows "New Unlock: [itemName]" with fade in/out animation.
    /// </summary>
    public class UnlockNotification : MonoBehaviour
    {
        [Header("UI References")]
        [Tooltip("Text component for notification message")]
        public TMP_Text notificationText;

        [Tooltip("Image component for item icon")]
        public Image iconImage;

        [Tooltip("CanvasGroup for fade animation")]
        public CanvasGroup canvasGroup;

        [Header("Settings")]
        [Tooltip("Duration to display notification (seconds)")]
        public float displayDuration = 3f;

        [Tooltip("Fade in duration (seconds)")]
        public float fadeInDuration = 0.3f;

        [Tooltip("Fade out duration (seconds)")]
        public float fadeOutDuration = 0.3f;

        [Header("Anchoring")]
        [Tooltip("Anchor position (top-center by default)")]
        public Vector2 anchoredPosition = new Vector2(0, -100);

        private Coroutine currentNotification;
        private RectTransform rectTransform;

        private void Awake()
        {
            // Get or add CanvasGroup
            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
                if (canvasGroup == null)
                {
                    canvasGroup = gameObject.AddComponent<CanvasGroup>();
                }
            }

            // Get RectTransform for positioning
            rectTransform = GetComponent<RectTransform>();

            // Set initial position
            if (rectTransform != null)
            {
                rectTransform.anchoredPosition = anchoredPosition;
            }

            // Hide by default
            canvasGroup.alpha = 0f;
            gameObject.SetActive(false);
        }

        /// <summary>
        /// Show unlock notification.
        /// Per T-02-07: "New Unlock: [itemName]", non-blocking, fades in/out.
        /// </summary>
        public void ShowNotification(string itemName, Sprite icon)
        {
            if (string.IsNullOrEmpty(itemName))
            {
                Debug.LogWarning("[UnlockNotification] Empty item name provided");
                return;
            }

            // Cancel previous notification if still active
            if (currentNotification != null)
            {
                StopCoroutine(currentNotification);
            }

            // Start new notification
            currentNotification = StartCoroutine(ShowNotificationCoroutine(itemName, icon));
        }

        /// <summary>
        /// Coroutine for notification display sequence.
        /// </summary>
        private IEnumerator ShowNotificationCoroutine(string itemName, Sprite icon)
        {
            // Set text
            if (notificationText != null)
            {
                notificationText.text = $"New Unlock: {itemName}";
            }

            // Set icon
            if (iconImage != null && icon != null)
            {
                iconImage.sprite = icon;
                iconImage.enabled = true;
            }
            else if (iconImage != null)
            {
                iconImage.enabled = false;
            }

            // Activate and fade in
            gameObject.SetActive(true);
            yield return StartCoroutine(FadeCoroutine(0f, 1f, fadeInDuration));

            // Display for duration
            yield return new WaitForSeconds(displayDuration);

            // Fade out
            yield return StartCoroutine(FadeCoroutine(1f, 0f, fadeOutDuration));

            // Deactivate
            gameObject.SetActive(false);
            currentNotification = null;
        }

        /// <summary>
        /// Fade animation coroutine.
        /// </summary>
        private IEnumerator FadeCoroutine(float startAlpha, float endAlpha, float duration)
        {
            if (canvasGroup == null) yield break;

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime; // Use unscaled time for UI
                float t = Mathf.Clamp01(elapsed / duration);
                canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, t);
                yield return null;
            }

            canvasGroup.alpha = endAlpha;
        }

        /// <summary>
        /// Show notification without icon.
        /// </summary>
        public void ShowNotification(string itemName)
        {
            ShowNotification(itemName, null);
        }

        /// <summary>
        /// Cancel current notification.
        /// </summary>
        public void CancelNotification()
        {
            if (currentNotification != null)
            {
                StopCoroutine(currentNotification);
                currentNotification = null;
            }

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
            }

            gameObject.SetActive(false);
        }
    }
}
