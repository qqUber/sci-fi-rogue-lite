using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using SciFiRogueLite.Data;

namespace SciFiRogueLite.Audio
{
    /// <summary>
    /// Audio manager for sound effects, music, and ambience.
    /// Per D-16, D-17: Extended with dynamic variance for weapon sounds.
    /// Per D-18: Per-biome ambient audio with crossfade transitions.
    /// Per D-21: Minimal UI sounds (subtle clicks, confirm, cancel).
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [Header("Audio Sources")]
        public AudioSource musicSource;
        public AudioSource sfxSource;
        public AudioSource ambienceSource;

        [Header("Volume Settings")]
        [Range(0f, 1f)] public float masterVolume = 1f;
        [Range(0f, 1f)] public float musicVolume = 0.7f;
        [Range(0f, 1f)] public float sfxVolume = 0.8f;
        [Range(0f, 1f)] public float ambienceVolume = 0.5f;

        [Header("UI Sound Clips")]
        [Tooltip("Subtle click sound for UI navigation")]
        public AudioClip clickSound;
        
        [Tooltip("Confirmation sound for actions")]
        public AudioClip confirmSound;
        
        [Tooltip("Cancel/back sound")]
        public AudioClip cancelSound;

        [Header("Ambience Settings")]
        [Tooltip("Crossfade duration for biome transitions")]
        public float crossfadeDuration = 1f;
        
        [Header("UI Sound Settings")]
        [Tooltip("UI sound volume multiplier (0.6x master per D-21)")]
        [Range(0f, 1f)] public float uiVolumeMultiplier = 0.6f;
        
        [Tooltip("UI sound cooldown to prevent spam (0.05s per T-02-03-02)")]
        public float uiSoundCooldown = 0.05f;
        
        private AudioClip currentAmbience;
        private bool isCrossfading = false;
        private Dictionary<string, float> lastUISoundTime = new Dictionary<string, float>();

        public static AudioManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            UpdateVolumes();
        }

        /// <summary>
        /// Play a sound effect once.
        /// </summary>
        public void PlaySound(AudioClip clip, float volumeScale = 1f)
        {
            if (clip != null)
            {
                sfxSource.PlayOneShot(clip, sfxVolume * masterVolume * volumeScale);
            }
        }

        /// <summary>
        /// Play a sound effect with pitch and volume variance.
        /// Per D-16: Pitch variance ±5% (0.95-1.05), volume variance ±10% (0.9-1.1).
        /// Per D-17: Uses temporary AudioSource for variance, applied AFTER master volume calculation.
        /// </summary>
        /// <param name="clip">Audio clip to play</param>
        /// <param name="volumeScale">Volume scale multiplier (default 1.0)</param>
        /// <param name="pitchVariance">Pitch variance amount (default 0.05 for ±5%)</param>
        /// <param name="volumeVariance">Volume variance amount (default 0.1 for ±10%)</param>
        public void PlaySoundWithVariance(AudioClip clip, float volumeScale = 1f, float pitchVariance = 0.05f, float volumeVariance = 0.1f)
        {
            if (clip == null)
            {
                return;
            }

            // Calculate base volume (master * sfx * scale)
            float baseVolume = sfxVolume * masterVolume * volumeScale;
            
            // Apply variance using Random.Range for consistent distribution
            float pitch = 1f + Random.Range(-pitchVariance, pitchVariance);
            float volume = baseVolume * (1f + Random.Range(-volumeVariance, volumeVariance));
            
            // Clamp values to valid ranges
            pitch = Mathf.Clamp(pitch, 0.5f, 2f);
            volume = Mathf.Clamp(volume, 0f, 1f);

            #if UNITY_EDITOR || DEVELOPMENT_BUILD
            Debug.Log($"[AudioManager] PlaySoundWithVariance: pitch={pitch:F3} (variance ±{pitchVariance}), volume={volume:F3} (variance ±{volumeVariance})");
            #endif

            // Create temporary audio source for variance
            GameObject tempGO = new GameObject("TempAudio_" + clip.name);
            tempGO.transform.position = transform.position;
            
            AudioSource tempSource = tempGO.AddComponent<AudioSource>();
            tempSource.clip = clip;
            tempSource.pitch = pitch;
            tempSource.volume = volume;
            tempSource.spatialBlend = sfxSource.spatialBlend;
            tempSource.outputAudioMixerGroup = sfxSource.outputAudioMixerGroup;
            
            tempSource.Play();
            
            // Destroy after clip finishes
            Destroy(tempGO, clip.length / pitch + 0.1f);
        }

        /// <summary>
        /// Play background music.
        /// </summary>
        public void PlayMusic(AudioClip clip)
        {
            if (clip != null && musicSource.clip != clip)
            {
                musicSource.clip = clip;
                musicSource.Play();
            }
        }

        /// <summary>
        /// Play biome ambient audio with crossfade transition.
        /// Per D-18: Uses BiomeData.ambientLoop from Phase 1.
        /// If biome.ambientLoop is null, stops ambience (silence).
        /// Crossfade duration: 1s (0.5s fade out, 0.5s fade in).
        /// </summary>
        /// <param name="biome">Biome data containing ambient audio configuration</param>
        public void PlayAmbience(BiomeData biome)
        {
            if (biome == null || biome.ambientLoop == null)
            {
                // Stop ambience if biome is null or has no ambient loop
                StartCoroutine(StopAmbienceWithFade());
                return;
            }

            // Validate clip length (threat mitigation T-02-03-03)
            if (biome.ambientLoop.length < 1f || biome.ambientLoop.length > 300f)
            {
                Debug.LogWarning($"[AudioManager] Ambience clip {biome.ambientLoop.name} has invalid length ({biome.ambientLoop.length:F1}s). Must be 1-300s.");
                return;
            }

            // Crossfade if different ambience
            if (currentAmbience != biome.ambientLoop)
            {
                StartCoroutine(CrossfadeAmbience(biome.ambientLoop));
            }
        }

        /// <summary>
        /// Crossfade between ambient audio clips.
        /// 0.5s fade out, 0.5s fade in, total 1s transition.
        /// </summary>
        private IEnumerator CrossfadeAmbience(AudioClip newClip)
        {
            if (isCrossfading)
            {
                yield break;
            }

            isCrossfading = true;
            float halfDuration = crossfadeDuration * 0.5f;
            float startVolume = ambienceSource.volume;

            // Fade out current ambience
            if (ambienceSource.isPlaying && currentAmbience != null)
            {
                float elapsed = 0f;
                while (elapsed < halfDuration)
                {
                    elapsed += Time.deltaTime;
                    ambienceSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / halfDuration);
                    yield return null;
                }
            }

            // Switch to new clip
            ambienceSource.clip = newClip;
            ambienceSource.volume = 0f;
            currentAmbience = newClip;
            ambienceSource.Play();

            // Fade in new ambience
            float fadeInElapsed = 0f;
            float targetVolume = ambienceVolume * masterVolume;
            while (fadeInElapsed < halfDuration)
            {
                fadeInElapsed += Time.deltaTime;
                ambienceSource.volume = Mathf.Lerp(0f, targetVolume, fadeInElapsed / halfDuration);
                yield return null;
            }

            ambienceSource.volume = targetVolume;
            isCrossfading = false;
        }

        /// <summary>
        /// Stop ambience with fade out.
        /// </summary>
        private IEnumerator StopAmbienceWithFade()
        {
            if (!ambienceSource.isPlaying)
            {
                currentAmbience = null;
                yield break;
            }

            float startVolume = ambienceSource.volume;
            float elapsed = 0f;
            float fadeDuration = 0.5f;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                ambienceSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / fadeDuration);
                yield return null;
            }

            ambienceSource.Stop();
            ambienceSource.clip = null;
            currentAmbience = null;
        }

        #region UI Sound Methods

        /// <summary>
        /// Play a UI sound effect with lower volume (0.6x master).
        /// Per D-21: Minimal sounds - subtle clicks for navigation, confirm for actions.
        /// Per T-02-03-02: Ignores rapid re-trigger (0.05s cooldown per sound type).
        /// </summary>
        /// <param name="clip">UI sound clip to play</param>
        public void PlayUISound(AudioClip clip)
        {
            if (clip == null)
            {
                return;
            }

            // Threat mitigation T-02-03-02: Cooldown to prevent UI sound spam
            string clipName = clip.name;
            float currentTime = Time.unscaledTime;
            
            if (lastUISoundTime.ContainsKey(clipName))
            {
                if (currentTime - lastUISoundTime[clipName] < uiSoundCooldown)
                {
                    return; // Ignore rapid re-trigger
                }
            }
            
            lastUISoundTime[clipName] = currentTime;
            
            // Play with lower volume (0.6x master per D-21)
            float uiVolume = sfxVolume * masterVolume * uiVolumeMultiplier;
            sfxSource.PlayOneShot(clip, uiVolume);
        }

        /// <summary>
        /// Play UI click sound for navigation events.
        /// Null-safe - does nothing if clickSound is not assigned.
        /// </summary>
        public void PlayUIClick()
        {
            PlayUISound(clickSound);
        }

        /// <summary>
        /// Play UI confirm sound for action confirmations.
        /// Null-safe - does nothing if confirmSound is not assigned.
        /// </summary>
        public void PlayUIConfirm()
        {
            PlayUISound(confirmSound);
        }

        /// <summary>
        /// Play UI cancel sound for back/cancel actions.
        /// Null-safe - does nothing if cancelSound is not assigned.
        /// </summary>
        public void PlayUICancel()
        {
            PlayUISound(cancelSound);
        }

        #endregion

        /// <summary>
        /// Update all volume levels.
        /// </summary>
        public void UpdateVolumes()
        {
            musicSource.volume = musicVolume * masterVolume;
            sfxSource.volume = sfxVolume * masterVolume;
            ambienceSource.volume = ambienceVolume * masterVolume;
        }
    }
}