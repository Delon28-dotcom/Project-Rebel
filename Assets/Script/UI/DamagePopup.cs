using UnityEngine;
using UnityEngine.UI;

public class DamagePopup : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Text textElement;

    [Header("Settings")]
    [SerializeField] private float floatSpeed = 1.5f;
    [SerializeField] private float lifetime = 1.0f;
    
    [Header("Colors")]
    [SerializeField] private Color damageColor = Color.red;
    [SerializeField] private Color healColor = Color.green;

    private float fadeTimer;
    private Color originalColor;

    public void Setup(int amount)
    {
        if (textElement == null) return;

        if (amount < 0)
        {
            // Menampilkan angka negatif (contoh: -5)
            textElement.text = amount.ToString(); 
            textElement.color = damageColor;
        }
        else
        {
            // Menampilkan angka positif dengan tanda tambah (contoh: +10)
            textElement.text = "+" + amount.ToString();
            textElement.color = healColor;
        }

        originalColor = textElement.color;
        fadeTimer = lifetime;
    }

    private void Update()
    {
        // 1. Gerakan melayang ke atas secara linear
        transform.position += new Vector3(0f, floatSpeed * Time.deltaTime, 0f);

        fadeTimer -= Time.deltaTime;
        
        if (fadeTimer <= 0)
        {
            // Hancurkan game object popup jika durasi lifetime habis
            Destroy(gameObject);
        }
        else
        {
            // 2. Efek memudar (fade out) dengan mengurangi alpha
            if (textElement != null)
            {
                Color tempColor = originalColor;
                tempColor.a = fadeTimer / lifetime;
                textElement.color = tempColor;
            }
        }
    }
}
