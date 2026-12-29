using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class A_VolumeSettings : MonoBehaviour
{
    // mixer ve bitis ekranindaki iki slider
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    void Start()
    {
        // gecen seferki degerler - ilk seferde 0.8
        // anahtarlar "Azra_": birlesik oyunda arkadaslarin ayarlariyla karismasin
        musicSlider.value = PlayerPrefs.GetFloat("Azra_music", 0.8f);
        sfxSlider.value = PlayerPrefs.GetFloat("Azra_sfx", 0.8f);
        SetMusic(musicSlider.value);
        SetSfx(sfxSlider.value);
    }

    // slider'lar bunlari yeni degerleriyle cagirir
    public void SetMusic(float value)
    {
        mixer.SetFloat("MusicVolume", ToDecibels(value));
        PlayerPrefs.SetFloat("Azra_music", value);
    }

    public void SetSfx(float value)
    {
        mixer.SetFloat("SfxVolume", ToDecibels(value));
        PlayerPrefs.SetFloat("Azra_sfx", value);
    }

    // slider'daki 0..1 -> mixer icin desibel
    float ToDecibels(float value)
    {
        return Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;
    }
}