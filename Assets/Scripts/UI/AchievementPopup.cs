using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using SciFiRogueLite.Achievements;

namespace SciFiRogueLite.UI
{
    /// <summary>
    /// Achievement unlock notification popup.
    /// </summary>
    public class AchievementPopup : MonoBehaviour
    {
        public static AchievementPopup Instance { get; private set; }

        [Header("UI References")]
        public RectTransform popupContainer;
        public Image achievementIcon;
        public Text achievementName;
        public Text achievementDescription;
        public CanvasGroup canvasGroup;

        [Header("Settings")]
        public float displayDuration = 4f;
        public float slideInDuration = 0.5f;
        public float slideOutDuration = 0.3f;
        public float popupSpacing = 10f;
        public int maxVisiblePopups = 3;

        private Queue<AchievementData> pendingPopups = new Queue<AchievementData>();
        private List<RectTransform> activePopups = new List<RectTransform>();
        private bool isDisplaying = false;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
            }

            // Hide initially
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0;
            }
        }

        private void Start()
        {
            // Subscribe to achievement unlocks
            var achievementSystem = Object.FindAnyObjectByType<AchievementSystem>();
            if (achievementSystem != null)
            {
                achievementSystem.OnAchievementUnlocked += ShowPopup;
            }
        }

        private void OnDestroy()
        {
            var achievementSystem = Object.FindAnyObjectByType<AchievementSystem>();
            if (achievementSystem != null)
            {
                achievementSystem.OnAchievementUnlocked -= ShowPopup;
            }
        }

        /// <summary>
        /// Show achievement popup.
        /// </summary>
        public void ShowPopup(AchievementData achievement)
        {
            pendingPopups.Enqueue(achievement);

            if (!isDisplaying)
            {
                StartCoroutine(DisplayPopups());
            }
        }

        private IEnumerator DisplayPopups()
        {
            isDisplaying = true;

            while (pendingPopups.Count > 0 || activePopups.Count > 0)
            {
                // Spawn new popup if we have pending and room
                while (pendingPopups.Count > 0 && activePopups.Count < maxVisiblePopups)
                {
                    var achievement = pendingPopups.Dequeue();
                    SpawnPopup(achievement);
                    yield return new WaitForSeconds(0.2f);
                }

                // Wait for display duration
                yield return new WaitForSeconds(displayDuration);

                // Remove oldest popup
                if (activePopups.Count > 0)
                {
                    var oldestPopup = activePopups[0];
                    activePopups.RemoveAt(0);
                    StartCoroutine(AnimatePopupOut(oldestPopup));
                    yield return new WaitForSeconds(slideOutDuration);
                }
            }

            isDisplaying = false;

            // Hide container when done
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0;
            }
        }

        private void SpawnPopup(AchievementData achievement)
        {
            // Create popup instance
            GameObject popup = new GameObject($"AchievementPopup_{achievement.id}");
            popup.transform.SetParent(popupContainer, false);

            // Add components
            RectTransform rect = popup.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(1, 1);
            rect.anchorMax = new Vector2(1, 1);
            rect.pivot = new Vector2(1, 1);
            rect.anchoredPosition = GetNextPopupPosition();
            rect.sizeDelta = new Vector2(300, 80);

            // Background
            Image bg = popup.AddComponent<Image>();
            bg.color = new Color(0.1f, 0.1f, 0.1f, 0.95f);

            // Layout
            VerticalLayoutGroup layout = popup.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(15, 15, 10, 10);
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = false;
            layout.spacing = 5;

            // Icon
            GameObject iconObj = new GameObject("Icon");
            iconObj.transform.SetParent(popup.transform, false);
            Image icon = iconObj.AddComponent<Image>();
            icon.color = Color.yellow;
            RectTransform iconRect = iconObj.GetComponent<RectTransform>();
            iconRect.sizeDelta = new Vector2(40, 40);

            // Name
            GameObject nameObj = new GameObject("Name");
            nameObj.transform.SetParent(popup.transform, false);
            Text nameText = nameObj.AddComponent<Text>();
            nameText.text = achievement.name;
            nameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            nameText.fontSize = 16;
            nameText.color = Color.white;
            nameText.alignment = TextAnchor.MiddleLeft;

            // Description
            GameObject descObj = new GameObject("Description");
            descObj.transform.SetParent(popup.transform, false);
            Text descText = descObj.AddComponent<Text>();
            descText.text = achievement.description;
            descText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            descText.fontSize = 12;
            descText.color = Color.gray;
            descText.alignment = TextAnchor.MiddleLeft;

            // Animate in
            StartCoroutine(AnimatePopupIn(rect));

            activePopups.Add(rect);

            // Show container
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1;
            }
        }

        private Vector2 GetNextPopupPosition()
        {
            float yOffset = activePopups.Count * (80 + popupSpacing);
            return new Vector2(-20, -20 - yOffset);
        }

        private IEnumerator AnimatePopupIn(RectTransform popup)
        {
            Vector2 startPos = popup.anchoredPosition + new Vector2(300, 0);
            Vector2 endPos = popup.anchoredPosition;
            float elapsed = 0;

            while (elapsed < slideInDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / slideInDuration;
                t = t * t * (3f - 2f * t); // Smoothstep
                popup.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
                yield return null;
            }

            popup.anchoredPosition = endPos;
        }

        private IEnumerator AnimatePopupOut(RectTransform popup)
        {
            Vector2 startPos = popup.anchoredPosition;
            Vector2 endPos = startPos + new Vector2(300, 0);
            float elapsed = 0;

            while (elapsed < slideOutDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / slideOutDuration;
                t = t * t * (3f - 2f * t);
                popup.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
                yield return null;
            }

            Destroy(popup.gameObject);
        }
    }
}
