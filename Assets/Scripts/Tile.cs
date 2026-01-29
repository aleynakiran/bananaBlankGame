using UnityEngine;

public class Tile : MonoBehaviour
{
    public int x;
    public int y;
    public int colorIndex;

    private SpriteRenderer spriteRenderer;

    // --- HAREKET İÇİN GEREKLİ DEĞİŞKENLER ---
    private Vector2 targetPosition; // Gitmesi gereken yer
    private bool isMoving = false;  // Şu an hareket ediyor mu?
    public float moveSpeed = 15f;   // Kayma hızı (Ne kadar yüksekse o kadar hızlı)

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Init(int _x, int _y, int _colorIndex, Sprite _sprite)
    {
        x = _x;
        y = _y;
        colorIndex = _colorIndex;
        if (spriteRenderer != null) spriteRenderer.sprite = _sprite;

        // İlk yaratıldığında olduğu yerde dursun (Sonra BoardManager onu hareket ettirecek)
        targetPosition = transform.position;
    }

    public void UpdateSprite(Sprite newSprite)
    {
        if (spriteRenderer != null) spriteRenderer.sprite = newSprite;
    }

    // --- BU FONKSİYON TAŞI KAYDIRACAK ---
    public void MoveTo(Vector2 newPos)
    {
        targetPosition = newPos;
        isMoving = true;
    }

    void Update()
    {
        // Eğer hareket emri verildiyse
        if (isMoving)
        {
            // Mevcut pozisyondan hedefe doğru adım adım git (Smooth kayma)
            transform.position = Vector2.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

            // Hedefe çok yaklaştıysa tam yerine oturt ve dur
            if (Vector2.Distance(transform.position, targetPosition) < 0.01f)
            {
                transform.position = targetPosition;
                isMoving = false;
            }
        }
    }
}
