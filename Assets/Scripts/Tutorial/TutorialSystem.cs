using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using SciFiRogueLite.UI;

namespace SciFiRogueLite.Tutorial
{
    /// <summary>
    /// Tutorial orchestration system.
    /// Per D-24: First-time-only (HasSeenTutorial checks PlayerPrefs).
    /// Per D-25: Contextual triggers (TriggerTutorial called by gameplay events).
    /// Per D-26: Dismissible (DismissTutorial hides hint).
    /// Per UI-004: Tutorial system for new players.
    /// </summary>
    public class TutorialSystem : MonoBehaviour
    {
        public static TutorialSystem Instance { get; private set; }

        [Header("Tutorial Content")]
        [Tooltip("All available tutorials")]
        public TutorialData[] tutorials;

        [Header("UI Prefab")]
        [Tooltip("Prefab for hint display")]
        public GameObject hintPrefab;

        [Header("Settings")]
        [Tooltip("Canvas to parent hints to")]
        public Transform hintParent;

        [Tooltip("Debug mode: show tutorials even if seen")]
        public bool debugShowAll;

        private GameObject activeHint;
        private TutorialData activeTutorial;
        private Coroutine autoDismissCoroutine;
        private bool isPaused;

        // Lookup: trigger condition -> tutorial data
        private Dictionary<TutorialTrigger, TutorialData> triggerMap;

        // PlayerPrefs key prefix
        private const string PREFS_PREFIX = "tutorial_";

        private void Awake()
        {
            // Singleton setup
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            BuildTriggerMap();
        }

        /// <summary>
        /// Build lookup map from trigger conditions.
        /// </summary>
        private void BuildTriggerMap()
        {
            triggerMap = new Dictionary<TutorialTrigger, TutorialData>();

            if (tutorials == null) return;

            foreach (var tutorial in tutorials)
            {
                if (tutorial == null) continue;

                // Only add if not already mapped (first one wins)
                if (!triggerMap.ContainsKey(tutorial.triggerCondition))
                {
                    triggerMap[tutorial.triggerCondition] = tutorial;
                }
            }
        }

        /// <summary>
        /// Trigger a tutorial by its ID.
        /// Per D-24: Only shows if not seen before.
        /// </summary>
        /// <param name="tutorialID">Unique tutorial identifier</param>
        /// <returns>True if tutorial was shown</returns>
        public bool TriggerTutorial(string tutorialID)
        {
            if (string.IsNullOrEmpty(tutorialID)) return false;

            // Find tutorial by ID
            TutorialData tutorial = FindTutorialByID(tutorialID);
            if (tutorial == null)
            {
                Debug.LogWarning($"[TutorialSystem] Tutorial '{tutorialID}' not found.");
                return false;
            }

            return ShowTutorialInternal(tutorial);
        }

        /// <summary>
        /// Trigger a tutorial by its trigger condition.
        /// Per D-25: Called by gameplay events.
        /// </summary>
        /// <param name="trigger">Trigger condition type</param>
        /// <returns>True if tutorial was shown</returns>
        public bool TriggerTutorial(TutorialTrigger trigger)
        {
            if (triggerMap == null || !triggerMap.TryGetValue(trigger, out TutorialData tutorial))
            {
                return false;
            }

            return ShowTutorialInternal(tutorial);
        }

        /// <summary>
        /// Internal method to show a tutorial.
        /// </summary>
        private bool ShowTutorialInternal(TutorialData tutorial)
        {
            if (tutorial == null) return false;

            // Check if already seen (D-24: first-time-only)
            if (!debugShowAll && HasSeenTutorial(tutorial.tutorialID))
            {
                return false;
            }

            // Don't show if another hint is active
            if (activeHint != null)
            {
                return false;
            }

            // Create and show hint
            SpawnHint(tutorial);

            // Mark as seen
            MarkTutorialSeen(tutorial.tutorialID);

            // Start auto-dismiss timer if configured
            if (tutorial.displayDuration > 0)
            {
                autoDismissCoroutine = StartCoroutine(AutoDismiss(tutorial.displayDuration));
            }

            // Pause gameplay if configured (D-26)
            if (tutorial.pauseGameplay && !isPaused)
            {
                Time.timeScale = 0f;
                isPaused = true;
            }

            return true;
        }

        /// <summary>
        /// Check if a tutorial has been seen.
        /// Per D-24: Stored in PlayerPrefs.
        /// </summary>
        public bool HasSeenTutorial(string tutorialID)
        {
            if (string.IsNullOrEmpty(tutorialID)) return true; // Safe default

            string key = GetPlayerPrefsKey(tutorialID);
            return PlayerPrefs.GetInt(key, 0) == 1;
        }

        /// <summary>
        /// Mark a tutorial as seen.
        /// </summary>
        public void MarkTutorialSeen(string tutorialID)
        {
            if (string.IsNullOrEmpty(tutorialID)) return;

            string key = GetPlayerPrefsKey(tutorialID);
            PlayerPrefs.SetInt(key, 1);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Dismiss the currently active tutorial.
        /// Per D-26: Called by dismiss button or auto-dismiss.
        /// </summary>
        public void DismissTutorial()
        {
            if (activeHint == null) return;

            // Cancel auto-dismiss if running
            if (autoDismissCoroutine != null)
            {
                StopCoroutine(autoDismissCoroutine);
                autoDismissCoroutine = null;
            }

            // Fade out and destroy
            StartCoroutine(FadeOutAndDestroy(activeHint));

            activeHint = null;
            activeTutorial = null;

            // Resume gameplay if paused
            if (isPaused)
            {
                Time.timeScale = 1f;
                isPaused = false;
            }
        }

        /// <summary>
        /// Reset all tutorials so they can be seen again.
        /// Called from settings menu.
        /// </summary>
        public void ResetAllTutorials()
        {
            if (tutorials == null) return;

            foreach (var tutorial in tutorials)
            {
                if (tutorial == null) continue;

                string key = GetPlayerPrefsKey(tutorial.tutorialID);
                PlayerPrefs.DeleteKey(key);
            }

            PlayerPrefs.Save();
            Debug.Log("[TutorialSystem] All tutorials reset.");
        }

        /// <summary>
        /// Get all tutorials (for debug/inspector).
        /// </summary>
        public TutorialData[] GetAllTutorials()
        {
            return tutorials;
        }

        /// <summary>
        /// Find a tutorial by its ID.
        /// </summary>
        private TutorialData FindTutorialByID(string tutorialID)
        {
            if (tutorials == null) return null;

            foreach (var tutorial in tutorials)
            {
                if (tutorial != null && tutorial.tutorialID == tutorialID)
                {
                    return tutorial;
                }
            }

            return null;
        }

        /// <summary>
        /// Spawn and configure a hint.
        /// </summary>
        private void SpawnHint(TutorialData tutorial)
        {
            if (hintPrefab == null)
            {
                Debug.LogError("[TutorialSystem] No hint prefab assigned!");
                return;
            }

            // Determine parent
            Transform parent = hintParent;
            if (parent == null)
            {
                Canvas canvas = Object.FindAnyObjectByType<Canvas>();
                if (canvas != null)
                {
                    parent = canvas.transform;
                }
                else
                {
                    parent = transform;
                }
            }

            // Instantiate hint
            activeHint = Instantiate(hintPrefab, parent);
            activeHint.name = $"TutorialHint_{tutorial.tutorialID}";
            activeTutorial = tutorial;

            // Configure hint component
            TutorialHint hint = activeHint.GetComponent<TutorialHint>();
            if (hint != null)
            {
                hint.ShowHint(tutorial);
            }
            else
            {
                Debug.LogError("[TutorialSystem] Hint prefab missing TutorialHint component!");
            }
        }

        /// <summary>
        /// Auto-dismiss coroutine.
        /// </summary>
        private IEnumerator AutoDismiss(float duration)
        {
            yield return new WaitForSecondsRealtime(duration);
            DismissTutorial();
        }

        /// <summary>
        /// Fade out and destroy coroutine.
        /// </summary>
        private IEnumerator FadeOutAndDestroy(GameObject hint)
        {
            TutorialHint hintComponent = hint.GetComponent<TutorialHint>();
            if (hintComponent != null)
            {
                yield return hintComponent.FadeOut();
            }

            Destroy(hint);
        }

        /// <summary>
        /// Get the PlayerPrefs key for a tutorial.
        /// </summary>
        private string GetPlayerPrefsKey(string tutorialID)
        {
            return PREFS_PREFIX + tutorialID;
        }

        private void OnDestroy()
        {
            // Resume time if destroyed while paused
            if (isPaused)
            {
                Time.timeScale = 1f;
            }
        }
    }
}
