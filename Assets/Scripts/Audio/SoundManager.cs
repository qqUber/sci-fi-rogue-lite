using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Audio
{
    /// <summary>
    /// Simple sound manager for basic game audio.
    /// Generates procedural audio clips at runtime - no external assets needed.
    /// </summary>
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance { get; private set; }

        [Header("Volume")]
        [Range(0f, 1f)]
        public float masterVolume = 0.7f;

        [Range(0f, 1f)]
        public float sfxVolume = 0.8f;

        [Header("Audio Sources")]
        [SerializeField] private int maxAudioSources = 10;

        private List<AudioSource> audioSourcePool = new List<AudioSource>();
        private Dictionary<string, AudioClip> audioClips = new Dictionary<string, AudioClip>();

        // Procedurally generated clip frequencies
        private const int SAMPLE_RATE = 44100;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            // Create audio source pool
            for (int i = 0; i < maxAudioSources; i++)
            {
                AudioSource source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 0f; // 2D sound
                audioSourcePool.Add(source);
            }

            // Generate all sound clips
            GenerateSoundClips();

            Debug.Log("[SoundManager] Initialized with procedural audio");
        }

        private void GenerateSoundClips()
        {
            // Weapon sounds
            audioClips["shoot"] = GenerateTone(800, 0.1f, 0.3f, true);
            audioClips["hit"] = GenerateTone(200, 0.15f, 0.5f, false);
            audioClips["explosion"] = GenerateNoise(0.3f, 0.6f);

            // Player sounds
            audioClips["hurt"] = GenerateTone(150, 0.2f, 0.4f, false);
            audioClips["death"] = GenerateDescendingTone(400, 100, 0.5f);
            audioClips["dash"] = GenerateSweepTone(300, 600, 0.15f);

            // Enemy sounds
            audioClips["enemy_hit"] = GenerateTone(300, 0.1f, 0.3f, false);
            audioClips["enemy_death"] = GenerateDescendingTone(500, 100, 0.25f);

            // UI sounds
            audioClips["pickup"] = GenerateAscendingTone(300, 600, 0.15f);
            audioClips["wave_start"] = GenerateTone(500, 0.3f, 0.25f, true);
            audioClips["wave_complete"] = GenerateAscendingTone(400, 800, 0.4f);
        }

        /// <summary>
        /// Play a sound by name.
        /// </summary>
        public void PlaySound(string soundName, float volumeScale = 1f)
        {
            if (!audioClips.TryGetValue(soundName, out AudioClip clip))
            {
                Debug.LogWarning($"[SoundManager] Sound not found: {soundName}");
                return;
            }

            AudioSource source = GetAvailableSource();
            if (source != null)
            {
                source.volume = masterVolume * sfxVolume * volumeScale;
                source.PlayOneShot(clip);
            }
        }

        /// <summary>
        /// Play sound at specific position (for 3D audio if needed).
        /// </summary>
        public void PlaySoundAt(string soundName, Vector3 position, float volumeScale = 1f)
        {
            PlaySound(soundName, volumeScale);
        }

        private AudioSource GetAvailableSource()
        {
            foreach (AudioSource source in audioSourcePool)
            {
                if (!source.isPlaying)
                {
                    return source;
                }
            }
            // All sources busy, return first one (will interrupt)
            return audioSourcePool.Count > 0 ? audioSourcePool[0] : null;
        }

        #region Procedural Audio Generation

        private AudioClip GenerateTone(float frequency, float duration, float amplitude, bool squareWave = false)
        {
            int samples = (int)(SAMPLE_RATE * duration);
            AudioClip clip = AudioClip.Create("tone_" + frequency, samples, 1, SAMPLE_RATE, false);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / SAMPLE_RATE;
                float envelope = Mathf.Exp(-t * 10f); // Decay envelope

                if (squareWave)
                {
                    data[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) > 0 ? amplitude * envelope : -amplitude * envelope;
                }
                else
                {
                    data[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * amplitude * envelope;
                }
            }

            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip GenerateNoise(float duration, float amplitude)
        {
            int samples = (int)(SAMPLE_RATE * duration);
            AudioClip clip = AudioClip.Create("noise", samples, 1, SAMPLE_RATE, false);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / SAMPLE_RATE;
                float envelope = Mathf.Exp(-t * 5f);
                data[i] = (Random.value * 2f - 1f) * amplitude * envelope;
            }

            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip GenerateDescendingTone(float startFreq, float endFreq, float duration)
        {
            int samples = (int)(SAMPLE_RATE * duration);
            AudioClip clip = AudioClip.Create("desc_tone", samples, 1, SAMPLE_RATE, false);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / SAMPLE_RATE;
                float freq = Mathf.Lerp(startFreq, endFreq, t / duration);
                float envelope = Mathf.Exp(-t * 4f);
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.5f * envelope;
            }

            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip GenerateAscendingTone(float startFreq, float endFreq, float duration)
        {
            int samples = (int)(SAMPLE_RATE * duration);
            AudioClip clip = AudioClip.Create("asc_tone", samples, 1, SAMPLE_RATE, false);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / SAMPLE_RATE;
                float freq = Mathf.Lerp(startFreq, endFreq, t / duration);
                float envelope = 1f - (t / duration) * 0.5f; // Slower decay
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.4f * envelope;
            }

            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip GenerateSweepTone(float startFreq, float endFreq, float duration)
        {
            int samples = (int)(SAMPLE_RATE * duration);
            AudioClip clip = AudioClip.Create("sweep", samples, 1, SAMPLE_RATE, false);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / SAMPLE_RATE;
                float freq = Mathf.Lerp(startFreq, endFreq, t / duration);
                float envelope = Mathf.Sin(t / duration * Mathf.PI); // Bell curve envelope
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.35f * envelope;
            }

            clip.SetData(data, 0);
            return clip;
        }

        #endregion

        #region Static Convenience Methods

        public static void PlayShoot() => Instance?.PlaySound("shoot");
        public static void PlayHit() => Instance?.PlaySound("hit");
        public static void PlayHurt() => Instance?.PlaySound("hurt");
        public static void PlayDeath() => Instance?.PlaySound("death");
        public static void PlayDash() => Instance?.PlaySound("dash");
        public static void PlayEnemyHit() => Instance?.PlaySound("enemy_hit");
        public static void PlayEnemyDeath() => Instance?.PlaySound("enemy_death");
        public static void PlayPickup() => Instance?.PlaySound("pickup");
        public static void PlayWaveStart() => Instance?.PlaySound("wave_start");
        public static void PlayWaveComplete() => Instance?.PlaySound("wave_complete");

        #endregion
    }
}
