using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using SciFiRogueLite.Combat;
using SciFiRogueLite.Data;

namespace SciFiRogueLite.UI
{
    /// <summary>
    /// UI component to display active synergy combos.
    /// Per D-11: Named combos displayed to player.
    /// Shows combo name prominently to encourage synergy seeking.
    /// </summary>
    public class SynergyIndicator : MonoBehaviour
    {
        [Header("UI References")]
        [Tooltip("Text component for synergy name display")]
        public TextMeshProUGUI synergyNameText;

        [Tooltip("Icon image for synergy visual")]
        public Image synergyIcon;

        [Tooltip("Background image for color theming")]
        public Image synergyBackground;

        [Tooltip("Animator for show/hide animations")]
        public Animator indicatorAnimator;

        [Header("Display Settings")]
        [Tooltip("How long to show the indicator before fading")]
        public float displayDuration = 3f;

        [Tooltip("Duration of fade out animation")]
        public float fadeOutDuration = 0.5f;

        [Tooltip("Screen offset for indicator position")]
        public Vector2 displayOffset = new Vector2(0, 100);

        [Header("Colors")]
        [Tooltip("Color for Frozen Explosion combo")]
        public Color frozenExplosionColor = new Color(0.7f, 0.95f, 1f);

        [Tooltip("Color for Void Pierce combo")]
        public Color voidPierceColor = new Color(0.7f, 0.2f, 0.9f);

        [Tooltip("Color for Toxic Burn combo")]
        public Color toxicBurnColor = new Color(1f, 0.6f, 0.2f);

        [Header("Animation Triggers")]
        [Tooltip("Animator trigger for showing indicator")]
        public string showTrigger = "Show";

        [Tooltip("Animator trigger for hiding indicator")]
        public string hideTrigger = "Hide";

        private CanvasGroup canvasGroup;
        private Coroutine hideCoroutine;
        private SynergyResult currentSynergy;

        private void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }

        /// <summary>
        /// Display a synergy result on the UI.
        /// Called when player activates a weapon combo.
        /// </summary>
        /// <param name="synergy">The synergy result to display</param>
        public void ShowSynergy(SynergyResult synergy)
        {
            if (!synergy.hasSynergy) return;

            currentSynergy = synergy;

            // Update UI text
            if (synergyNameText != null)
            {
                synergyNameText.text = synergy.synergyName.ToUpper();
            }

            // Update background color
            if (synergyBackground != null)
            {
                synergyBackground.color = synergy.synergyColor;
            }

            // Update icon if available
            if (synergyIcon != null)
            {
                // Future: Set icon based on synergy type
                synergyIcon.color = synergy.synergyColor;
            }

            // Play show animation
            if (indicatorAnimator != null)
            {
                indicatorAnimator.SetTrigger(showTrigger);
            }

            // Set visible
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
                canvasGroup.interactable = true;
                canvasGroup.blocksRaycasts = true;
            }

            // Cancel previous hide coroutine if exists
            if (hideCoroutine != null)
            {
                StopCoroutine(hideCoroutine);
            }

            // Start auto-hide timer
            hideCoroutine = StartCoroutine(HideAfterDelay());
        }

        /// <summary>
        /// Hide the indicator after display duration.
        /// </summary>
        private IEnumerator HideAfterDelay()
        {
            yield return new WaitForSeconds(displayDuration);

            // Fade out
            if (canvasGroup != null)
            {
                float elapsed = 0f;
                float startAlpha = canvasGroup.alpha;

                while (elapsed < fadeOutDuration)
                {
                    elapsed += Time.deltaTime;
                    canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, elapsed / fadeOutDuration);
                    yield return null;
                }

                canvasGroup.alpha = 0f;
            }

            // Play hide animation
            if (indicatorAnimator != null)
            {
                indicatorAnimator.SetTrigger(hideTrigger);
            }

            // Disable interaction
            if (canvasGroup != null)
            {
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;
            }
        }

        /// <summary>
        /// Immediately hide the indicator.
        /// </summary>
        public void Hide()
        {
            // Cancel hide coroutine
            if (hideCoroutine != null)
            {
                StopCoroutine(hideCoroutine);
                hideCoroutine = null;
            }

            // Play hide animation
            if (indicatorAnimator != null)
            {
                indicatorAnimator.SetTrigger(hideTrigger);
            }

            // Hide immediately
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;
            }

            currentSynergy = null;
        }

        /// <summary>
        /// Get the currently displayed synergy.
        /// </summary>
        public SynergyResult GetCurrentSynergy()
        {
            return currentSynergy;
        }

        /// <summary>
        /// Check if indicator is currently visible.
        /// </summary>
        public bool IsVisible()
        {
            return canvasGroup != null && canvasGroup.alpha > 0f;
        }

        /// <summary>
        /// Update the indicator with a new synergy (refresh display).
        /// </summary>
        public void UpdateSynergy(SynergyResult synergy)
        {
            if (synergy.hasSynergy && IsVisible())
            {
                // Refresh with new synergy data
                ShowSynergy(synergy);
            }
        }
    }
}
