using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace Puzventure.Rana
{
    public class VolumeSettings : MonoBehaviour
    {
        private const string MusicPrefKey = "music";
        private const string SfxPrefKey = "sfx";
        private const string MusicParam = "MusicVolume";
        private const string SfxParam = "SfxVolume";

        [SerializeField] private AudioMixer mixer;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private bool resetPrefsOnce = false;

        void Awake()
        {
            if (resetPrefsOnce)
            {
                PlayerPrefs.DeleteKey(MusicPrefKey);
                PlayerPrefs.DeleteKey(SfxPrefKey);
                PlayerPrefs.Save();
            }
        }

        void Start()
        {
            float savedMusic = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicPrefKey, 0.8f));
            float savedSfx = Mathf.Clamp01(PlayerPrefs.GetFloat(SfxPrefKey, 0.8f));

            if (musicSlider != null)
            {
                musicSlider.SetValueWithoutNotify(savedMusic);
            }

            if (sfxSlider != null)
            {
                sfxSlider.SetValueWithoutNotify(savedSfx);
            }

            ApplyMusic(savedMusic);
            ApplySfx(savedSfx);
        }

        public void SetMusic(float value)
        {
            float clamped = Mathf.Clamp01(value);
            ApplyMusic(clamped);
            PlayerPrefs.SetFloat(MusicPrefKey, clamped);
            PlayerPrefs.Save();
        }

        public void SetSfx(float value)
        {
            float clamped = Mathf.Clamp01(value);
            ApplySfx(clamped);
            PlayerPrefs.SetFloat(SfxPrefKey, clamped);
            PlayerPrefs.Save();
        }

        private void ApplyMusic(float value)
        {
            if (mixer == null) return;
            mixer.SetFloat(MusicParam, ToDecibels(value));
        }

        private void ApplySfx(float value)
        {
            if (mixer == null) return;
            mixer.SetFloat(SfxParam, ToDecibels(value));
        }

        private float ToDecibels(float value)
        {
            if (value <= 0.0001f) return -80f;
            return Mathf.Log10(value) * 20f;
        }
    }
}