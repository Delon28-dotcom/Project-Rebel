using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CreditScreen : MonoBehaviour
{
    [Header("Scroll Settings")]
    [Tooltip("Panel RectTransform yang berisi semua tulisan credit")]
    public RectTransform creditsRect;
    [Tooltip("Kecepatan scroll teks ke atas")]
    public float scrollSpeed = 120f; // Dipercepat dari 40f ke 120f agar tidak terlalu lambat
    [Tooltip("Batas tinggi koordinat Y untuk mengakhiri scroll secara otomatis")]
    public float targetYPosition = 1200f;

    [Header("Transition Settings")]
    [Tooltip("Nama scene Main Menu untuk kembali setelah selesai")]
    public string mainMenuSceneName = "MainMenu";
    [Tooltip("Jeda beberapa detik sebelum berpindah scene setelah scroll selesai")]
    public float delayAfterFinished = 2.0f;

    private bool isFinished = false;

    private void Start()
    {
        // Posisikan panel credit tepat di bawah layar secara otomatis (sensitif terhadap Pivot RectTransform)
        if (creditsRect != null)
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            float startY = -800f; // Fallback default
            
            if (canvas != null)
            {
                RectTransform canvasRect = canvas.GetComponent<RectTransform>();
                if (canvasRect != null)
                {
                    // Menghitung offset pivot agar tepi atas panel berada 50 unit tepat di bawah layar bawah canvas
                    float pivotOffset = creditsRect.rect.height * (1f - creditsRect.pivot.y);
                    startY = -(canvasRect.rect.height / 2f) - pivotOffset - 50f;
                }
            }
            
            creditsRect.anchoredPosition = new Vector2(creditsRect.anchoredPosition.x, startY);
            Debug.Log($"[CreditScreen] Mengatur posisi awal credits ke Y: {startY} berdasarkan Canvas & Pivot.");
        }
    }

    private void Update()
    {
        if (isFinished) return;

        if (creditsRect != null)
        {
            // Gerakkan teks ke atas secara konsisten terhadap waktu
            creditsRect.anchoredPosition += new Vector2(0f, scrollSpeed * Time.deltaTime);

            // Jika koordinat Y teks melewati batas atas, selesaikan
            if (creditsRect.anchoredPosition.y >= targetYPosition)
            {
                FinishCredits();
            }
        }

        // Izinkan pemain mempercepat/melewati credit dengan menekan Esc atau Enter
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Return))
        {
            FinishCredits();
        }
    }

    public void FinishCredits()
    {
        if (isFinished) return;
        isFinished = true;
        StartCoroutine(ReturnToMenuRoutine());
    }

    private IEnumerator ReturnToMenuRoutine()
    {
        yield return new WaitForSeconds(delayAfterFinished);

        // KUNCI UTAMA: Muat MainMenu menggunakan Single Mode agar seluruh objek persistent di scene Bootstrap
        // (seperti Player, HealthHUD, dll.) dihancurkan secara bersih dan tidak terbawa ke Main Menu!
        SceneManager.LoadScene(mainMenuSceneName, LoadSceneMode.Single);
    }
}
