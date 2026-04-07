using UnityEngine;

namespace SciFiRogueLite.Story
{
    /// <summary>
    /// Quest marker component attached to world objects.
    /// Provides visual indication of quest objectives.
    /// Optimized for Steam Deck visibility.
    /// </summary>
    public class QuestMarker : MonoBehaviour
    {
        [Header("Visual Settings")]
        [Tooltip("Marker sprite renderer")]
        public SpriteRenderer markerSprite;

        [Tooltip("Color for incomplete objective")]
        public Color IncompleteColor = Color.yellow;

        [Tooltip("Color for completed objective")]
        public Color CompleteColor = Color.green;

        [Tooltip("Bob animation amplitude")]
        public float BobAmplitude = 0.2f;

        [Tooltip("Bob animation speed")]
        public float BobSpeed = 2f;

        [Header("Objective Reference")]
        [Tooltip("The quest this marker belongs to")]
        public Quest AssociatedQuest;

        [Tooltip("The objective this marker represents")]
        public QuestObjective AssociatedObjective;

        private Vector3 _basePosition;
        private bool _isComplete = false;

        private void Start()
        {
            _basePosition = transform.position;

            if (markerSprite != null)
            {
                markerSprite.color = IncompleteColor;
            }

            // Subscribe to objective updates
            if (AssociatedQuest != null)
            {
                AssociatedQuest.OnObjectiveUpdated += HandleObjectiveUpdated;
            }
        }

        private void Update()
        {
            if (!_isComplete)
            {
                // Bobbing animation for active objectives
                float bobOffset = Mathf.Sin(Time.time * BobSpeed) * BobAmplitude;
                transform.position = _basePosition + Vector3.up * bobOffset;
            }
        }

        private void HandleObjectiveUpdated(QuestObjective objective)
        {
            if (objective == AssociatedObjective && objective.IsComplete)
            {
                MarkComplete();
            }
        }

        /// <summary>
        /// Mark this objective as complete.
        /// Changes visual appearance and stops animation.
        /// </summary>
        public void MarkComplete()
        {
            _isComplete = true;

            if (markerSprite != null)
            {
                markerSprite.color = CompleteColor;
            }

            // Return to base position
            transform.position = _basePosition;

            // Optional: fade out after delay
            // StartCoroutine(FadeOutAndDestroy());
        }

        /// <summary>
        /// Setup marker with quest and objective references.
        /// </summary>
        public void Initialize(Quest quest, QuestObjective objective)
        {
            AssociatedQuest = quest;
            AssociatedObjective = objective;
        }

        private void OnDestroy()
        {
            if (AssociatedQuest != null)
            {
                AssociatedQuest.OnObjectiveUpdated -= HandleObjectiveUpdated;
            }
        }
    }
}
