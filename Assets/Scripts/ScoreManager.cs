using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public TextMeshProUGUI scoreText; // Ekrandaki yazı
    
    // --- DÜZELTME BURADA ---
    // Hata veren kısım burasıydı. "private" yerine "public" yaptık.
    // Artık TimerManager bu puanı okuyup Game Over ekranına yazabilecek.
    public int score = 0; 

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UpdateScoreText();
    }

    public void IncreaseScore(int amount)
    {
        score += amount;
        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        // Eğer text kutusu atanmadıysa hata vermesin diye kontrol ekleyelim
        if (scoreText != null)
        {
            scoreText.text = "SCORE: " + score;
        }
    }
}
