using System.Collections;
using System;
using UnityEngine;

public class SceneFader : MonoBehaviour
{
    public CanvasGroup canvasGroup;

    public IEnumerator Fade(float startAlpha, float endAlpha, float duration)
    {
        float t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, t / duration);
            yield return null;
        }
        canvasGroup.alpha = endAlpha;
    }
}