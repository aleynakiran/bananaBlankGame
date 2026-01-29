using UnityEngine;
using UnityEngine.UI; // Slider kullanmak için gerekli

public class OptionsMenu : MonoBehaviour
{
    public Slider musicSlider; // Unity'den buraya sürükleyeceğiz
    public Slider soundSlider; // Unity'den buraya sürükleyeceğiz

    void Start()
    {
        // Oyun açıldığında Slider'lar doğru yerde başlasın
        if (AudioManager.instance != null)
        {
            musicSlider.value = AudioManager.instance.musicVolume;
            soundSlider.value = AudioManager.instance.sfxVolume;

            // Slider oynatıldığında ne yapacağını söyle
            musicSlider.onValueChanged.AddListener(SetMusic);
            soundSlider.onValueChanged.AddListener(SetSound);
        }
    }

    public void SetMusic(float value)
    {
        if (AudioManager.instance != null)
            AudioManager.instance.SetMusicVolume(value);
    }

    public void SetSound(float value)
    {
        if (AudioManager.instance != null)
            AudioManager.instance.SetSFXVolume(value);
    }
}

