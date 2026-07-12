using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class MenuPanel : MonoBehaviour
{
    [Header("Panel Settings")]
    [Tooltip("Apakah game dijeda (pause) ketika menu ini terbuka?")]
    public bool pauseGameWhenOpen = true;

    [Tooltip("Durasi transisi memudar (fade) menu")]
    public float fadeDuration = 0.2f;

    [Header("Canvas Group Settings")]
    [Tooltip("Tarik komponen Canvas Group ke sini")]
    public CanvasGroup canvasGroup;

    private Coroutine fadeCoroutine;

    protected virtual void Awake()
    {
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }
    }

    public void Open(float duration)
    {
        gameObject.SetActive(true);
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }
        fadeCoroutine = StartCoroutine(Fade(1f, duration, true));
    }

    public void Close(float duration)
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }
        fadeCoroutine = StartCoroutine(Fade(0f, duration, false));
    }

    private IEnumerator Fade(float targetAlpha, float duration, bool isOpening)
    {
        // 1. Blokir/izinkan raycast klik mouse sesuai status buka/tutup
        canvasGroup.blocksRaycasts = isOpening;
        canvasGroup.interactable = isOpening;

        float startAlpha = canvasGroup.alpha;
        float elapsed = 0f;

        // 2. Transisi linear interpolasi (alpha fade)
        while (elapsed < duration)
        {
            // Menggunakan unscaledDeltaTime agar transisi tetap berjalan mulus meskipun game dalam posisi Pause (Time.timeScale = 0)
            elapsed += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
        
        // 3. Matikan GameObject saat benar-benar tidak aktif untuk menghemat daya rendering
        if (!isOpening)
        {
            gameObject.SetActive(false);
        }
    }
}
