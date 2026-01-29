using UnityEngine;

public class VFXAutoDestroy : MonoBehaviour
{
    // Efekt oluştuğu an çalışır
    void Start()
    {
        // 2 saniye sonra bu objeyi sahneden sil
        Destroy(gameObject, 2f);
    }
}

