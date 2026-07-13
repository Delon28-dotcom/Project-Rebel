using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro; // Tambahkan namespace TextMeshPro

public class BossDefeatedUI : MonoBehaviour
{
    public static BossDefeatedUI Instance { get; private set; }

    [Header("UI Elements Reference")]
    public CanvasGroup canvasGroup;
    public RectTransform textRectTransform;
    public RectTransform underlineRectTransform;
    public TextMeshProUGUI mainText; // Diubah ke TextMeshProUGUI agar cocok dengan UI Text Unity 6

    [Header("Settings")]
    public float fadeInDuration = 1.2f;
    public float showDuration = 3.0f;
    public float fadeOutDuration = 1.5f;
    public string defaultDefeatedText = "BOSS DEFEATED";

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip victorySFX; // Musik gong/trompet dramatis ala Dark Souls

    private Coroutine currentCoroutine;

    private void Awake()
    {
        // Singleton Pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Pastikan UI tersembunyi sepenuhnya saat game baru dimulai
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    public void ShowBossDefeatedScreen(string customText = "")
    {
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }

        currentCoroutine = StartCoroutine(ShowSequence(customText));
    }

    private IEnumerator ShowSequence(string customText)
    {
        // Failsafe jika komponen belum terhubung
        if (canvasGroup == null || textRectTransform == null)
        {
            Debug.LogWarning("[BossDefeatedUI] Komponen referensi UI belum lengkap dipasang di Inspector!");
            yield break;
        }

        // Setel teks
        if (mainText != null)
        {
            mainText.text = string.IsNullOrEmpty(customText) ? defaultDefeatedText : customText;
        }

        // Reset visual state ke awal (tersembunyi & mengecil)
        canvasGroup.alpha = 0f;
        textRectTransform.localScale = new Vector3(0.85f, 0.85f, 1f);
        if (underlineRectTransform != null)
        {
            underlineRectTransform.localScale = new Vector3(0f, 1f, 1f);
        }

        // Putar suara kemenangan
        if (audioSource != null && victorySFX != null)
        {
            audioSource.PlayOneShot(victorySFX);
        }

        // 1. FADE IN & ZOOM IN (Masuk secara dramatis)
        float timer = 0f;
        while (timer < fadeInDuration)
        {
            timer += Time.deltaTime;
            float ratio = timer / fadeInDuration;
            
            // Alpha fading
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, ratio);
            
            // Zoom text perlahan (0.85 -> 1.0)
            float textScale = Mathf.Lerp(0.85f, 1.0f, ratio);
            textRectTransform.localScale = new Vector3(textScale, textScale, 1f);

            // Garis bawah melebar secara horizontal (0 -> 1)
            if (underlineRectTransform != null)
            {
                float lineScale = Mathf.Lerp(0f, 1f, ratio);
                underlineRectTransform.localScale = new Vector3(lineScale, 1f, 1f);
            }

            yield return null;
        }
        canvasGroup.alpha = 1f;
        textRectTransform.localScale = Vector3.one;
        if (underlineRectTransform != null)
        {
            underlineRectTransform.localScale = Vector3.one;
        }

        // 2. STAY ON SCREEN (Tetap tampil di layar dengan zoom super mikro)
        float showTimer = 0f;
        while (showTimer < showDuration)
        {
            showTimer += Time.deltaTime;
            float ratio = showTimer / showDuration;

            // Efek zoom sangat lambat (1.0 -> 1.05) agar teks tidak terasa kaku di layar
            float textScale = Mathf.Lerp(1.0f, 1.05f, ratio);
            textRectTransform.localScale = new Vector3(textScale, textScale, 1f);

            yield return null;
        }

        // 3. FADE OUT (Menghilang perlahan)
        timer = 0f;
        while (timer < fadeOutDuration)
        {
            timer += Time.deltaTime;
            float ratio = timer / fadeOutDuration;

            canvasGroup.alpha = Mathf.Lerp(1f, 0f, ratio);

            yield return null;
        }
        canvasGroup.alpha = 0f;
    }
}
