using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Ses Dosyaları")]
    public AudioClip popSound;
    public AudioClip clickSound;
    public AudioClip backgroundMusic;

    [Header("Varsayılan Ayarlar")]
    [Range(0, 1)] public float musicVolume = 0.5f;
    [Range(0, 1)] public float sfxVolume = 1f;

    private AudioSource musicSource; // Müzik çalan hoparlör
    private AudioSource sfxSource;   // Efekt çalan hoparlör

    void Awake()
    {
        // Singleton yapısı: Sahne değişse de bu obje yok olmasın
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // ÖNEMLİ: Sahne değişince yok olmasın
        }
        else
        {
            Destroy(gameObject); // Zaten varsa ikincisini yok et
            return;
        }

        // İki hoparlörü kodla oluşturuyoruz
        musicSource = gameObject.AddComponent<AudioSource>();
        sfxSource = gameObject.AddComponent<AudioSource>();

        musicSource.loop = true; // Müzik döngüsü açık
    }

    void Start()
    {
        // Başlangıç ses seviyelerini ayarla
        musicSource.volume = musicVolume;
        sfxSource.volume = sfxVolume;

        if (backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
        }
    }

    public void PlayPop()
    {
        if (popSound != null)
        {
            sfxSource.pitch = Random.Range(0.8f, 1.2f); // Baloncuk efekti için rastgele ton
            sfxSource.PlayOneShot(popSound);
        }
    }

    public void PlayClick()
    {
        if (clickSound != null) sfxSource.PlayOneShot(clickSound);
    }

    // --- SLIDER'LARIN KULLANACAĞI FONKSİYONLAR ---
    
    // Müziğin sesini ayarlar
    public void SetMusicVolume(float vol)
    {
        musicVolume = vol;
        musicSource.volume = musicVolume;
    }

    // Efektlerin (Patlama/Tık) sesini ayarlar
    public void SetSFXVolume(float vol)
    {
        sfxVolume = vol;
        sfxSource.volume = sfxVolume;
    }
}