using UnityEngine;
using System.Collections;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Orthographic camera follow with dead zone (D-04).
    /// Keeps player in view while allowing some movement before camera catches up.
    /// Per D-04: CameraFollow extension for shake support.
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        /// <summary>
        /// Singleton instance for HitFeedback integration.
        /// </summary>
        public static CameraFollow Instance { get; private set; }

        [Header("Target")]
        [Tooltip("Player transform to follow")]
        public Transform target;

        [Header("Dead Zone")]
        [Tooltip("Horizontal dead zone size")]
        public float deadZoneX = 0.5f;

        [Tooltip("Vertical dead zone size")]
        public float deadZoneY = 0.5f;

        [Header("Follow Settings")]
        [Tooltip("How fast camera follows (higher = faster)")]
        public float followSpeed = 5f;

        [Header("Orthographic")]
        [Tooltip("Camera orthographic size")]
        public float orthographicSize = 5f;

        [Header("Bounds")]
        [Tooltip("Optional: clamp camera to bounds")]
        public bool useBounds;

        [Tooltip("Minimum world position")]
        public Vector2 minBounds;

        [Tooltip("Maximum world position")]
        public Vector2 maxBounds;

        [Header("Debug")]
        public bool showDebugGizmos;

    private Vector3 currentVelocity;
        private Camera cam;
        private CameraShake cameraShake;

        private void Awake()
        {
            // Singleton setup
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            cam = GetComponent<Camera>();
            if (cam == null)
            {
                Debug.LogError("CameraFollow requires a Camera component!");
                return;
            }

            cam.orthographic = true;
            cam.orthographicSize = orthographicSize;

            // Per D-04: Auto-add CameraShake if missing
            cameraShake = GetComponent<CameraShake>();
            if (cameraShake == null)
            {
                cameraShake = gameObject.AddComponent<CameraShake>();
            }
        }

        private void Start()
        {
            // Snap to target on start
            if (target != null)
            {
                Vector3 targetPos = target.position;
                targetPos.z = transform.position.z;
                transform.position = targetPos;
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 targetPos = target.position;
            targetPos.z = transform.position.z;

            // Check if target is outside dead zone
            Vector2 offset = new Vector2(
                targetPos.x - transform.position.x,
                targetPos.y - transform.position.y
            );

            if (Mathf.Abs(offset.x) > deadZoneX || Mathf.Abs(offset.y) > deadZoneY)
            {
                // Target outside dead zone - follow
                Vector3 newPos = Vector3.SmoothDamp(
                    transform.position,
                    targetPos,
                    ref currentVelocity,
                    1f / followSpeed
                );

                // Apply bounds if enabled
                if (useBounds)
                {
                    newPos.x = Mathf.Clamp(newPos.x, minBounds.x + orthographicSize * cam.aspect, 
                        maxBounds.x - orthographicSize * cam.aspect);
                    newPos.y = Mathf.Clamp(newPos.y, minBounds.y + orthographicSize, 
                        maxBounds.y - orthographicSize);
                }

        transform.position = newPos;
        }

        // Apply camera shake offset after follow positioning
        if (cameraShake != null && cameraShake.IsShaking)
        {
            Vector2 shakeOffset = cameraShake.GetShakeOffset();
            Vector3 shakePos = transform.position;
            shakePos.x += shakeOffset.x;
            shakePos.y += shakeOffset.y;
            transform.position = shakePos;
        }

        if (showDebugGizmos)
        {
            DrawDebugGizmos();
        }
    }

        /// <summary>
        /// Set new target at runtime.
        /// </summary>
        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        /// <summary>
        /// Set camera bounds.
        /// </summary>
        public void SetBounds(Vector2 min, Vector2 max)
        {
            minBounds = min;
            maxBounds = max;
            useBounds = true;
        }

        /// <summary>
        /// Change orthographic size (zoom in/out).
        /// </summary>
        public void SetZoom(float size)
        {
            orthographicSize = Mathf.Max(1f, size);
            cam.orthographicSize = orthographicSize;
        }

    /// <summary>
    /// Smooth zoom change.
    /// </summary>
    public void ZoomTo(float targetSize, float duration)
    {
        StartCoroutine(ZoomCoroutine(targetSize, duration));
    }

    /// <summary>
    /// Trigger camera shake with specified intensity and duration.
    /// Per D-01: Regular hits use 0.1-0.2 intensity, boss attacks use 0.3-0.5.
    /// Per D-02: Regular duration 0.1-0.2s, boss duration 0.3-0.5s.
    /// </summary>
    public void TriggerShake(float intensity, float duration)
    {
        if (cameraShake != null)
        {
            cameraShake.Shake(intensity, duration);
        }
    }

        private IEnumerator ZoomCoroutine(float targetSize, float duration)
        {
            float startSize = orthographicSize;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // Smooth step interpolation
                t = t * t * (3f - 2f * t);
                
                cam.orthographicSize = Mathf.Lerp(startSize, targetSize, t);
                yield return null;
            }

            orthographicSize = targetSize;
        }

        private void DrawDebugGizmos()
        {
            #if UNITY_EDITOR
            // Draw dead zone
            Vector3[] corners = new Vector3[4];
            float halfX = deadZoneX;
            float halfY = deadZoneY;

            corners[0] = transform.position + new Vector3(-halfX, -halfY, 0);
            corners[1] = transform.position + new Vector3(halfX, -halfY, 0);
            corners[2] = transform.position + new Vector3(halfX, halfY, 0);
            corners[3] = transform.position + new Vector3(-halfX, halfY, 0);

            UnityEditor.Handles.color = new Color(0, 1, 0, 0.3f);
            UnityEditor.Handles.DrawAAConvexPolygon(corners);
            #endif
        }
    }
}