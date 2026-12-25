using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace Berfin
{
    public class VolumeSettings : MonoBehaviour
    {
        [SerializeField] private AudioMixer mixer;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;

        private void Start()
        {
            musicSlider.value = PlayerPrefs.GetFloat("music", 0.8f);
            sfxSlider.value = PlayerPrefs.GetFloat("sfx", 0.8f);

            SetMusic(musicSlider.value);
            SetSfx(sfxSlider.value);
        }

        public void SetMusic(float value)
        {
            mixer.SetFloat("MusicVolume", ToDecibels(value));
            PlayerPrefs.SetFloat("music", value);
        }

        public void SetSfx(float value)
        {
            mixer.SetFloat("SfxVolume", ToDecibels(value));
            PlayerPrefs.SetFloat("sfx", value);
        }

        private float ToDecibels(float value)
        {
            return Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;
        }
    }
}