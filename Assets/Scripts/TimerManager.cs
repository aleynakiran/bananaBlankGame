using UnityEngine;
using TMPro;

public class TimerManager : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    public float kalanSure = 60f;
    bool oyunDevamEdiyor = true;

    [Header("Game Over Paneli Ayarları")]
    public GameObject gameOverPanel;      // Panelin kendisi
    public TextMeshProUGUI finalScoreText; // Paneldeki skor yazısı

    void Update()
    {
        if (oyunDevamEdiyor)
        {
            if (kalanSure > 0)
            {
                kalanSure -= Time.deltaTime;
                SüreyiEkranaYaz(kalanSure);
            }
            else
            {
                kalanSure = 0;
                oyunDevamEdiyor = false;
                OyunBitti();
            }
        }
    }

    void SüreyiEkranaYaz(float sure)
    {
        sure += 1;
        float dakika = Mathf.FloorToInt(sure / 60);
        float saniye = Mathf.FloorToInt(sure % 60);
        timerText.text = string.Format("{0:00}:{1:00}", dakika, saniye);
    }

    void OyunBitti()
    {
        timerText.text = "GAME OVER!";
        timerText.color = Color.red;

        // 1. BoardManager'ı Kilitle (Tıklamayı Kapat)
        // (Sarı uyarıyı yok etmek için güncel yöntemi kullandım)
        BoardManager board = Object.FindFirstObjectByType<BoardManager>();
        if (board != null)
        {
            board.isGameActive = false;
        }

        // 2. Game Over Panelini Aç
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);

            // 3. Son Skoru Yazdır
            if (ScoreManager.instance != null && finalScoreText != null)
            {
                finalScoreText.text = "SCORE: " + ScoreManager.instance.score;
            }
        }
    }
}
