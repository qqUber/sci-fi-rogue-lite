using UnityEngine;
using SciFiRogueLite.VFX;

namespace SciFiRogueLite.VFX.Editor
{
    /// <summary>
    /// Runtime prefab creation for VFX effects (for use in builds).
    /// In editor, prefabs should be created via Assets/Create menu.
    /// </summary>
    public static class VFXPrefabFactory
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void EnsureVFXPrefabs()
        {
            // This method ensures VFX prefabs are available
            // In editor, prefabs should be created manually
            // In builds, runtime prefabs can be generated here
        }

        public static GameObject CreateHitEffectPrefab()
        {
            var obj = new GameObject("HitEffect");
            
            // Add ParticleSystem
            var ps = obj.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 1f;
            main.startLifetime = 0.5f;
            main.startSpeed = 5f;
            main.startSize = 0.2f;
            main.startColor = Color.white;

            // Add PooledEffect component
            var pooledEffect = obj.AddComponent<PooledEffect>();
            pooledEffect.effectType = EffectType.Hit;
            pooledEffect.particleSystem = ps;

            return obj;
        }

        public static GameObject CreateExplosionEffectPrefab()
        {
            var obj = new GameObject("ExplosionEffect");
            
            // Add ParticleSystem
            var ps = obj.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 2f;
            main.startLifetime = 1f;
            main.startSpeed = 10f;
            main.startSize = 0.5f;
            main.startColor = new Color(1f, 0.5f, 0.2f); // Orange-red

            // Add PooledEffect component
            var pooledEffect = obj.AddComponent<PooledEffect>();
            pooledEffect.effectType = EffectType.Explosion;
            pooledEffect.particleSystem = ps;

            return obj;
        }

        public static GameObject CreateStatusEffectPrefab()
        {
            var obj = new GameObject("StatusEffect");
            
            // Add ParticleSystem
            var ps = obj.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = true; // Persistent effect
            main.duration = 5f;
            main.startLifetime = 2f;
            main.startSpeed = 1f;
            main.startSize = 0.3f;
            main.startColor = new Color(0.5f, 1f, 0.5f, 0.5f); // Green, semi-transparent

            // Add PooledEffect component
            var pooledEffect = obj.AddComponent<PooledEffect>();
            pooledEffect.effectType = EffectType.Status;
            pooledEffect.particleSystem = ps;

            return obj;
        }
    }
}
