using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Audio
{
    /// <summary>
    /// Audio manager for sound effects, music, and ambience.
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