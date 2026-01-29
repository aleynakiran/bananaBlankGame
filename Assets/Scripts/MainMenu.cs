using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Panelleri Buraya Sürükle")]
    public GameObject mainBoard;    // Ana Menü Kutusu
    public GameObject optionsBoard; // Ayarlar Kutusu

    // OYNA BUTONU (Sahne adını kontrol et!)
    public void PlayGame()
    {
        SceneManager.LoadScene("SampleScene"); 
    }

    // AYARLARI AÇ
    public void OpenOptions()
    {
        mainBoard.SetActive(false);
        optionsBoard.SetActive(true);
    }

    // AYARLARI KAPAT
    public void CloseOptions()
    {
        optionsBoard.SetActive(false);
        mainBoard.SetActive(true);
    }

    // ÇIKIŞ BUTONU
    public void QuitGame()
    {
        Debug.Log("Oyundan Cikildi!");
        Application.Quit();
    }
}

