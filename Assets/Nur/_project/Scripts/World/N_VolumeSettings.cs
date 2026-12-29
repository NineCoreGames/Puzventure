using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class N_VolumeSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    void Start()
    {
        musicSlider.value = PlayerPrefs.GetFloat("N_music", 0.8f);
        sfxSlider.value = PlayerPrefs.GetFloat("N_sfx", 0.8f);

        SetMusic(musicSlider.value);
        SetSfx(sfxSlider.value);
    }

    public void SetMusic(float value)
    {
        mixer.SetFloat("N_MusicVolume", ToDecibels(value));
        PlayerPrefs.SetFloat("N_music", value);
    }

    public void SetSfx(float value)
    {
        mixer.SetFloat("N_SfxVolume", ToDecibels(value));
        PlayerPrefs.SetFloat("N_sfx", value);
    }

    float ToDecibels(float value)
    {
        return Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;
    }
}