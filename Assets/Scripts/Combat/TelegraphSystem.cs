using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Telegraph pool for managing telegraph instances (Steam Deck performance optimization).
    /// Pre-warms pool of 10 telegraph objects to avoid runtime allocation.
    /// </summary>
    public class TelegraphPool : MonoBehaviour
    {
        [Header("Pool Settings")]
        [Tooltip("Maximum concurrent telegraphs on screen (Steam Deck budget)")]
        public int maxPoolSize = 10;

        [Tooltip("Telegraph indicator prefab")]
        public GameObject telegraphPrefab;

        private Queue<TelegraphIndicator> pool = new Queue<TelegraphIndicator>();
        private List<TelegraphIndicator> activeTelegraphs = new List<TelegraphIndicator>();

        private static TelegraphPool instance;

        public static TelegraphPool Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject go = new GameObject("TelegraphPool");
                    instance = go.AddComponent<TelegraphPool>();
                    instance.Initialize();
                }
                return instance;
            }
        }

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                Initialize();
            }
            else if (instance != this)
            {
                Destroy(gameObject);
            }
        }

        private void Initialize()
        {
            // Pre-warm pool with telegraph objects
            if (telegraphPrefab != null)
            {
                for (int i = 0; i < maxPoolSize; i++)
                {
                    GameObject telegraphObj = Instantiate(telegraphPrefab, transform);
                    telegraphObj.SetActive(false);
                    TelegraphIndicator indicator = telegraphObj.GetComponent<TelegraphIndicator>();
                    if (indicator != null)
                    {
                        pool.Enqueue(indicator);
                    }
                }
            }
        }

        /// <summary>
        /// Gets a telegraph from the pool.
        /// </summary>
        public TelegraphIndicator GetFromPool()
        {
            if (pool.Count > 0)
            {
                TelegraphIndicator indicator = pool.Dequeue();
                indicator.gameObject.SetActive(true);
                activeTelegraphs.Add(indicator);
                return indicator;
            }

            // Pool exhausted - reuse oldest active telegraph
            if (activeTelegraphs.Count > 0)
            {
                TelegraphIndicator oldest = activeTelegraphs[0];
                oldest.HideTelegraph();
                return oldest;
            }

            return null;
        }

        /// <summary>
        /// Returns a telegraph to the pool.
        /// </summary>
        public void ReturnToPool(TelegraphIndicator indicator)
        {
            if (indicator == null) return;

            indicator.gameObject.SetActive(false);
            activeTelegraphs.Remove(indicator);
            pool.Enqueue(indicator);
        }
    }

    /// <summary>
    /// Visual attack indicator for enemy telegraphs (D-05).
    /// Shows targeting lines and warning effects before attacks (0.5-1.0s).
    /// Performance: Object pooled, max 10 concurrent on Steam Deck.
    /// </summary>
    public class TelegraphIndicator : MonoBehaviour
    {
        [Header("Visuals")]
        [Tooltip("Color of the attack indicator")]
        public Color indicatorColor = Color.red;

        [Tooltip("Duration to show the telegraph in seconds")]
        public float showDuration = 0.75f;

        [Tooltip("Fade animation curve")]
        public AnimationCurve fadeCurve;

        [Tooltip("Targeting line renderer")]
        public LineRenderer targetingLine;

        [Header("Effects")]
        [Tooltip("Windup particle system")]
        public ParticleSystem windupParticles;

        [Tooltip("Warning sound effect")]
        public AudioClip warningSound;

        private Vector3 startPosition;
        private Vector3 targetPosition;
        private float currentDuration;
        private bool isActive = false;
        private AudioSource audioSource;
        private SpriteRenderer spriteRenderer;
        private float originalAlpha;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            spriteRenderer = GetComponent<SpriteRenderer>();

            if (spriteRenderer != null)
            {
                originalAlpha = spriteRenderer.color.a;
            }

            // Create default fade curve if not assigned
            if (fadeCurve == null || fadeCurve.length == 0)
            {
                fadeCurve = new AnimationCurve();
                fadeCurve.AddKey(0f, 1f);
                fadeCurve.AddKey(1f, 0f);
            }
        }

        /// <summary>
        /// Shows the telegraph at the specified target position (D-05).
        /// </summary>
        /// <param name="target">Target position (player position)</param>
        /// <param name="duration">Duration to show telegraph (0.5-1.5s)</param>
        public void ShowTelegraph(Vector3 target, float duration)
        {
            startPosition = transform.position;
            targetPosition = target;
            showDuration = duration;
            currentDuration = 0f;
            isActive = true;

            // Position targeting line
            if (targetingLine != null)
            {
                targetingLine.enabled = true;
                targetingLine.SetPosition(0, startPosition);
                targetingLine.SetPosition(1, targetPosition);
            }

            // Play warning sound
            if (warningSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(warningSound);
            }

            // Start windup particles
            if (windupParticles != null)
            {
                windupParticles.Play();
            }

            StartCoroutine(AnimateTelegraph());
        }

        /// <summary>
        /// Hides the telegraph immediately (attack executed or cancelled).
        /// </summary>
        public void HideTelegraph()
        {
            isActive = false;
            StopAllCoroutines();

            // Disable targeting line
            if (targetingLine != null)
            {
                targetingLine.enabled = false;
            }

            // Stop particles
            if (windupParticles != null)
            {
                windupParticles.Stop();
            }

            // Return to pool
            TelegraphPool.Instance?.ReturnToPool(this);
        }

        /// <summary>
        /// Sets the indicator color.
        /// </summary>
        public void SetColor(Color color)
        {
            indicatorColor = color;

            // Update sprite renderer color
            if (spriteRenderer != null)
            {
                Color newColor = color;
                newColor.a = spriteRenderer.color.a;
                spriteRenderer.color = newColor;
            }

            // Update line renderer color
            if (targetingLine != null)
            {
                targetingLine.startColor = color;
                targetingLine.endColor = color;
            }

            // Update particle color
            if (windupParticles != null)
            {
                var main = windupParticles.main;
                main.startColor = color;
            }
        }

        private IEnumerator AnimateTelegraph()
        {
            while (isActive && currentDuration < showDuration)
            {
                currentDuration += Time.deltaTime;
                float t = currentDuration / showDuration;

                // Animate alpha using fade curve
                float alpha = fadeCurve.Evaluate(t);

                if (spriteRenderer != null)
                {
                    Color color = indicatorColor;
                    color.a = alpha * originalAlpha;
                    spriteRenderer.color = color;
                }

                if (targetingLine != null)
                {
                    Color lineColor = indicatorColor;
                    lineColor.a = alpha;
                    targetingLine.startColor = lineColor;
                    targetingLine.endColor = lineColor;
                }

                yield return null;
            }

            // Telegraph complete - hide
            HideTelegraph();
        }

        /// <summary>
        /// Updates the target position (for tracking moving targets).
        /// </summary>
        public void UpdateTargetPosition(Vector3 newTarget)
        {
            targetPosition = newTarget;

            if (targetingLine != null && targetingLine.enabled)
            {
                targetingLine.SetPosition(1, targetPosition);
            }
        }
    }
}
