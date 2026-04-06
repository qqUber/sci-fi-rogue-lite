using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

namespace SciFiRogueLite.Tutorial
{
    /// <summary>
    /// Individual hint UI display component.
    /// Per D-26: Non-blocking (no pause unless TutorialData.pauseGameplay = true).
    /// Per D-26: Dismissible (dismiss button calls TutorialSystem.DismissTutorial).
    /// </summary>
    public class TutorialHint : MonoBehaviour
    {
        [Header("UI References")]
        [Tooltip("Text component for hint text")]
        [SerializeField] private TMP_Text hintText;

        [Tooltip("Image component for optional icon")]
        [SerializeField] private Image iconImage;

        [Tooltip("Button to dismiss hint")]
        [SerializeField] private Button dismissButton;

        [Tooltip("CanvasGroup for fade animation")]
        [SerializeField] private CanvasGroup canvasGroup;

        [Header("Animation Settings")]
        [Tooltip("Fade in duration in seconds")]
        [SerializeField] private float fadeInDuration = 0.3f;

        [Tooltip("Fade out duration in seconds")]
        [SerializeField] private float fadeOutDuration = 0.2f;

        [Header("Positioning")]
        [Tooltip("Anchor position for the hint")]
        [SerializeField] private HintPosition hintPosition = HintPosition.Center;

        private RectTransform rectTransform;
        private Coroutine fadeCoroutine;

        /// <summary>
        /// Possible hint positions on screen.
        /// </summary>
        public enum HintPosition
        {
            Center,
            Top,
            Bottom,
            TopLeft,
            TopRight,
            BottomLeft,
            BottomRight
        }

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();

            // Ensure CanvasGroup exists
            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
            }

            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }

            // Setup dismiss button
            if (dismissButton != null)
            {
                dismissButton.onClick.AddListener(OnDismissClicked);
            }

            // Start invisible
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
            }
        }

        /// <summary>
        /// Show the hint with the given tutorial data.
        /// Per D-26: Non-blocking by default.
        /// </summary>
        public void ShowHint(TutorialData data)
        {
            if (data == null)
            {
                Debug.LogError("[TutorialHint] Cannot show hint with null data!");
                return;
            }

            // Set text
            if (hintText != null)
            {
                hintText.text = data.hintText;
            }

            // Set icon (optional)
            if (iconImage != null)
            {
                if (data.hintIcon != null)
                {
                    iconImage.sprite = data.hintIcon;
                    iconImage.gameObject.SetActive(true);
                }
                else
                {
                    iconImage.gameObject.SetActive(false);
                }
            }

            // Apply position
            ApplyPosition(hintPosition);

            // Fade in
            StartCoroutine(FadeIn());
        }

        /// <summary>
        /// Hide the hint.
        /// </summary>
        public void HideHint()
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
            }
        }

        /// <summary>
        /// Fade out coroutine (called by TutorialSystem).
        /// </summary>
        public IEnumerator FadeOut()
        {
            if (canvasGroup == null) yield break;

            float elapsed = 0f;
            float startAlpha = canvasGroup.alpha;

            while (elapsed < fadeOutDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, elapsed / fadeOutDuration);
                yield return null;
            }

            canvasGroup.alpha = 0f;
        }

        /// <summary>
        /// Fade in coroutine.
        /// </summary>
        private IEnumerator FadeIn()
        {
            if (canvasGroup == null) yield break;

            // Cancel any existing fade
            if (fadeCoroutine != null)
            {
                StopCoroutine(fadeCoroutine);
            }

            float elapsed = 0f;
            float startAlpha = canvasGroup.alpha;

            while (elapsed < fadeInDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                canvasGroup.alpha = Mathf.Lerp(startAlpha, 1f, elapsed / fadeInDuration);
                yield return null;
            }

            canvasGroup.alpha = 1f;
        }

        /// <summary>
        /// Apply position based on hint position setting.
        /// </summary>
        private void ApplyPosition(HintPosition position)
        {
            if (rectTransform == null) return;

            // Get parent size for safe area calculations
            RectTransform parentRect = rectTransform.parent as RectTransform;
            if (parentRect == null) return;

            Vector2 safeAreaOffset = new Vector2(50f, 50f); // Padding from edges

            switch (position)
            {
                case HintPosition.Center:
                    rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                    rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                    rectTransform.anchoredPosition = Vector2.zero;
                    break;

                case HintPosition.Top:
                    rectTransform.anchorMin = new Vector2(0.5f, 1f);
                    rectTransform.anchorMax = new Vector2(0.5f, 1f);
                    rectTransform.anchoredPosition = new Vector2(0, -safeAreaOffset.y);
                    break;

                case HintPosition.Bottom:
                    rectTransform.anchorMin = new Vector2(0.5f, 0f);
                    rectTransform.anchorMax = new Vector2(0.5f, 0f);
                    rectTransform.anchoredPosition = new Vector2(0, safeAreaOffset.y);
                    break;

                case HintPosition.TopLeft:
                    rectTransform.anchorMin = new Vector2(0f, 1f);
                    rectTransform.anchorMax = new Vector2(0f, 1f);
                    rectTransform.anchoredPosition = new Vector2(safeAreaOffset.x, -safeAreaOffset.y);
                    break;

                case HintPosition.TopRight:
                    rectTransform.anchorMin = new Vector2(1f, 1f);
                    rectTransform.anchorMax = new Vector2(1f, 1f);
                    rectTransform.anchoredPosition = new Vector2(-safeAreaOffset.x, -safeAreaOffset.y);
                    break;

                case HintPosition.BottomLeft:
                    rectTransform.anchorMin = new Vector2(0f, 0f);
                    rectTransform.anchorMax = new Vector2(0f, 0f);
                    rectTransform.anchoredPosition = new Vector2(safeAreaOffset.x, safeAreaOffset.y);
                    break;

                case HintPosition.BottomRight:
                    rectTransform.anchorMin = new Vector2(1f, 0f);
                    rectTransform.anchorMax = new Vector2(1f, 0f);
                    rectTransform.anchoredPosition = new Vector2(-safeAreaOffset.x, safeAreaOffset.y);
                    break;
            }

            // Reset size
            rectTransform.sizeDelta = new Vector2(400f, 200f);
        }

        /// <summary>
        /// Handle dismiss button click.
        /// </summary>
        private void OnDismissClicked()
        {
            // Notify TutorialSystem
            if (TutorialSystem.Instance != null)
            {
                TutorialSystem.Instance.DismissTutorial();
            }
            else
            {
                // Fallback: just hide
                StartCoroutine(FadeOut());
            }
        }

        /// <summary>
        /// Set the hint position at runtime.
        /// </summary>
        public void SetPosition(HintPosition position)
        {
            hintPosition = position;
            ApplyPosition(position);
        }

        /// <summary>
        /// Set custom text (for dynamic hints).
        /// </summary>
        public void SetText(string text)
        {
            if (hintText != null)
            {
                hintText.text = text;
            }
        }
    }
}
