using UnityEngine;

namespace PaoPao.Audio
{
    /// <summary>
    /// Simple audio singleton for SFX and background music.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        public enum SFX { Select, Match, Fail, Win, Lose, Shuffle, Hint, Tick }

        [Header("Music")]
        public AudioClip backgroundMusic;
        public float musicVolume = 0.5f;

        [Header("SFX Clips")]
        public AudioClip sfxSelect;
        public AudioClip sfxMatch;
        public AudioClip sfxFail;
        public AudioClip sfxWin;
        public AudioClip sfxLose;
        public AudioClip sfxShuffle;
        public AudioClip sfxHint;
        public AudioClip sfxTick;

        private AudioSource _musicSource;
        private AudioSource _sfxSource;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.loop   = true;
            _musicSource.volume = musicVolume;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.loop = false;
        }

        public void PlayMusic()
        {
            if (backgroundMusic == null || _musicSource.isPlaying) return;
            _musicSource.clip = backgroundMusic;
            _musicSource.Play();
        }

        public void StopMusic() => _musicSource.Stop();

        public void PlaySFX(SFX sfx)
        {
            AudioClip clip = sfx switch
            {
                SFX.Select  => sfxSelect,
                SFX.Match   => sfxMatch,
                SFX.Fail    => sfxFail,
                SFX.Win     => sfxWin,
                SFX.Lose    => sfxLose,
                SFX.Shuffle => sfxShuffle,
                SFX.Hint    => sfxHint,
                SFX.Tick    => sfxTick,
                _           => null
            };
            if (clip != null) _sfxSource.PlayOneShot(clip);
        }

        public void SetMusicVolume(float v) { musicVolume = v; _musicSource.volume = v; }
        public void SetSFXVolume(float v)   { _sfxSource.volume = v; }
        public void ToggleMusic(bool on)    { if (on) PlayMusic(); else StopMusic(); }
    }
}
