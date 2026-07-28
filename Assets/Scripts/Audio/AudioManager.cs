using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using ShadowEscape.Core;

namespace ShadowEscape.Audio
{
    public class AudioManager : Singleton<AudioManager>
    {
        public AudioMixer mainMixer;
        
        [Header("Audio Sources")]
        public AudioSource bgmSource;
        public AudioSource sfxSource;

        [Header("Audio Clips")]
        public AudioClip mainMenuTheme;
        public AudioClip levelTheme;
        public AudioClip bossTheme;

        public void PlayBGM(AudioClip clip)
        {
            if (bgmSource.clip == clip) return;

            bgmSource.Stop();
            bgmSource.clip = clip;
            bgmSource.Play();
        }

        public void PlaySFX(AudioClip clip)
        {
            sfxSource.PlayOneShot(clip);
        }

        public void PlaySFXAtPosition(AudioClip clip, Vector3 position)
        {
            AudioSource.PlayClipAtPoint(clip, position);
        }

        public void SetMasterVolume(float volume)
        {
            mainMixer.SetFloat("MasterVolume", Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<GameStateChangedEvent>(OnGameStateChanged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<GameStateChangedEvent>(OnGameStateChanged);
        }

        private void OnGameStateChanged(GameStateChangedEvent evt)
        {
            switch (evt.NewState)
            {
                case GameState.MainMenu:
                    PlayBGM(mainMenuTheme);
                    break;
                case GameState.Playing:
                    PlayBGM(levelTheme);
                    break;
            }
        }
    }
}
