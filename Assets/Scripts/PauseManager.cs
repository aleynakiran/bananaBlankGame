using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("Durdurma Panelini Buraya Sürükle")]
    public GameObject pausePanel;

    // Oyunu Durdur (Köşedeki II tuşu için)
    public void PauseGame()
    {
        pausePanel.SetActive(true); // Paneli aç
        Time.timeScale = 0f;        // ZAMANİ DURDUR (Her şey donar)
    }

    // Devam Et (Resume tuşu için)
    public void ResumeGame()
    {
        pausePanel.SetActive(false); // Paneli kapat
        Time.timeScale = 1f;         // ZAMANI AKIT
    }

    // Yeniden Başlat (Restart tuşu için)
    public void RestartGame()
    {
        Time.timeScale = 1f; // Önce zamanı düzelt yoksa oyun donuk başlar
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Ana Menüye Dön (Main Menu tuşu için)
    public void GoToMenu()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene("MenuScene"); // Menü sahnemizin adı
    }
}
