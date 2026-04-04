using UnityEngine;
using TMPro;
using System.Collections;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Visual feedback for combat - floating damage numbers,
    /// hit effects, and knockback indicators (COMB-05).
    /// </summary>
    public class CombatFeedbackFX : MonoBehaviour
    {
        [Header("Damage Numbers")]
        [Tooltip("Prefab for floating damage text")]
        public GameObject damageNumberPrefab;

        [Tooltip("Height above target for damage text")]
        public float damageTextHeight = 1.5f;

        [Tooltip("Duration damage text stays on screen")]
        public float damageTextDuration = 1f;

        [Tooltip("Movement speed of damage text (upward float)")]
        public float damageTextSpeed = 2f;

        [Header("Colors")]
        [Tooltip("Normal damage color")]
        public Color normalColor = Color.yellow;

        [Tooltip("Critical damage color")]
        public Color critColor = new Color(1f, 0.5f, 0f); // Orange

        [Tooltip("Heal color")]
        public Color healColor = Color.green;

        [Header("Hit Effects")]
        [Tooltip("Screen shake magnitude on big hits")]
        public float screenShakeAmount = 0.2f;

        [Tooltip("Screen shake duration")]
        public float screenShakeDuration = 0.1f;

        [Header("Debug")]
        public bool showDebugLogs;

        private static CombatFeedbackFX instance;
        private Camera mainCamera;

        public static CombatFeedbackFX Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject go = new GameObject("CombatFeedbackFX");
                    instance = go.AddComponent<CombatFeedbackFX>();
                }
                return instance;
            }
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            instance = this;
            mainCamera = Camera.main;

            // Create default prefab if none assigned
            if (damageNumberPrefab == null)
            {
                CreateDefaultDamagePrefab();
            }
        }

        private void CreateDefaultDamagePrefab()
        {
            // Create a simple TextMeshPro prefab for damage numbers
            GameObject prefab = new GameObject("DamageNumber");
            
            TextMeshPro tmp = prefab.AddComponent<TextMeshPro>();
            tmp.fontSize = 36;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = normalColor;
            
            // Add floating behavior
            prefab.AddComponent<DamageNumberFloat>();
            
            damageNumberPrefab = prefab;
        }

        /// <summary>
        /// Show floating damage number at position.
        /// </summary>
        /// <param name="damage">Amount of damage</param>
        /// <param name="position">World position to show above</param>
        /// <param name="type">Type of damage for color</param>
        public void ShowDamage(float damage, Vector2 position, DamageType type = DamageType.Normal)
        {
            if (damageNumberPrefab == null) return;

            // Determine color
            Color color;
            bool isCrit = false;
            
            switch (type)
            {
                case DamageType.Critical:
                    color = critColor;
                    isCrit = true;
                    break;
                case DamageType.Heal:
                    color = healColor;
                    break;
                default:
                    color = normalColor;
                    // Random crit chance (10%)
                    isCrit = Random.value < 0.1f;
                    if (isCrit) color = critColor;
                    break;
            }

            // Instantiate damage number
            GameObject dmgObj = Instantiate(damageNumberPrefab, 
                position + Vector2.up * damageTextHeight, 
                Quaternion.identity);

            // Set text and color
            TextMeshPro tmp = dmgObj.GetComponent<TextMeshPro>();
            if (tmp != null)
            {
                tmp.text = Mathf.RoundToInt(damage).ToString();
                tmp.color = color;
                
                if (isCrit)
                {
                    tmp.fontSize = 48;
                    tmp.fontStyle = FontStyles.Bold;
                }
            }

            // Add float behavior
            DamageNumberFloat floater = dmgObj.GetComponent<DamageNumberFloat>();
            if (floater != null)
            {
                floater.Initialize(damageTextDuration, damageTextSpeed, 
                    type == DamageType.Heal ? -damageTextSpeed : damageTextSpeed);
            }

            // Screen shake on big hits
            if (isCrit || damage > 20f)
            {
                StartCoroutine(ScreenShake());
            }

            if (showDebugLogs)
            {
                Debug.Log($"[CombatFX] Show damage: {damage} ({type}) at {position}");
            }
        }

        /// <summary>
        /// Quick screen shake effect.
        /// </summary>
        private IEnumerator ScreenShake()
        {
            if (mainCamera == null) yield break;

            Vector2 originalPos = mainCamera.transform.position;
            float elapsed = 0f;

            while (elapsed < screenShakeDuration)
            {
                Vector2 offset = Random.insideUnitCircle * screenShakeAmount * 
                    (1f - elapsed / screenShakeDuration);
                
                mainCamera.transform.position = (Vector3)(originalPos + offset);
                
                elapsed += Time.deltaTime;
                yield return null;
            }

            mainCamera.transform.position = originalPos;
        }
    }

    /// <summary>
    /// Simple floating behavior for damage numbers.
    /// </summary>
    public class DamageNumberFloat : MonoBehaviour
    {
        private float duration;
        private float speed;
        private float elapsed;
        private bool isHeal;

        public void Initialize(float dur, float spd, float verticalSpeed)
        {
            duration = dur;
            speed = verticalSpeed;
            elapsed = 0f;
            isHeal = verticalSpeed < 0;

            Destroy(gameObject, duration);
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            
            // Float upward
            transform.Translate(Vector3.up * speed * Time.deltaTime, Space.World);
            
            // Fade out in last 30%
            float fadeStart = duration * 0.7f;
            if (elapsed > fadeStart)
            {
                float alpha = 1f - (elapsed - fadeStart) / (duration - fadeStart);
                TextMeshPro tmp = GetComponent<TextMeshPro>();
                if (tmp != null)
                {
                    Color c = tmp.color;
                    c.a = alpha;
                    tmp.color = c;
                }
            }
        }
    }
}