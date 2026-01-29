using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    public static CameraShake instance;

    private Vector3 originalPos; 
    private bool isShaking = false; // Çakışmayı önlemek için kontrol

    void Awake()
    {
        instance = this;
    }

    // Start fonksiyonunu SİLDİK. Pozisyonu burada almayacağız.

    public void Shake(float duration, float magnitude)
    {
        // Eğer şu an zaten sallanmıyorsa işlemi başlat
        if (!isShaking)
        {
            // İŞTE ÇÖZÜM BURADA:
            // Sarsıntı başlamadan hemen önce, kameranın GÜNCEL (doğru) yerini kaydet.
            originalPos = transform.localPosition;
            
            StartCoroutine(ShakeRoutine(duration, magnitude));
        }
    }

    IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        isShaking = true; // Kilit: Şu an sallanıyoruz, başka emir alma.
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            transform.localPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPos; // Doğru yere geri dön
        isShaking = false; // Kilit açıldı
    }
}
