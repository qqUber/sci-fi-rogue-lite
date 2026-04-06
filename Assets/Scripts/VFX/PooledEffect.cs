using UnityEngine;

namespace SciFiRogueLite.VFX
{
    /// <summary>
    /// Component attached to pooled VFX objects.
    /// Tracks effect type and lifecycle state.
    /// </summary>
    public class PooledEffect : MonoBehaviour
    {
        [Tooltip("Type of effect for pool categorization")]
        public EffectType effectType;

        [Tooltip("ParticleSystem component (if applicable)")]
        public ParticleSystem particleSystem;

        [Tooltip("Is this effect currently active?")]
        public bool isActive;

        private void Awake()
        {
            // Auto-find particle system if not assigned
            if (particleSystem == null)
            {
                particleSystem = GetComponent<ParticleSystem>();
            }
        }

        /// <summary>
        /// Play the effect.
        /// </summary>
        public void Play()
        {
            isActive = true;
            
            if (particleSystem != null)
            {
                particleSystem.Play();
            }
        }

        /// <summary>
        /// Stop the effect.
        /// </summary>
        public void Stop()
        {
            if (particleSystem != null)
            {
                particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
            
            isActive = false;
        }

        /// <summary>
        /// Reset effect state.
        /// Per T-02-01-04: Reset transform, disable ParticleSystem on return.
        /// </summary>
        public void Reset()
        {
            Stop();
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one;
            gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Effect type enum for pool categorization.
    /// </summary>
    public enum EffectType
    {
        Hit,
        Explosion,
        Status
    }
}
