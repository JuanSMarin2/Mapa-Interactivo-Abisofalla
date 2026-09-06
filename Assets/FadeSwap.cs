using UnityEngine;
using UnityEngine.UI;

public class FadeSwap : MonoBehaviour
{
    [SerializeField] private Image targetImage;
    [SerializeField] private float fadeDuration = 0.6f;

    private bool isVisible = true;

    public void ToggleFade()
    {
        if (targetImage == null) return;

        StopAllCoroutines();
        float targetAlpha = isVisible ? 0f : 1f;
        isVisible = !isVisible;
        StartCoroutine(FadeTo(targetAlpha));
    }

    private System.Collections.IEnumerator FadeTo(float targetAlpha)
    {
        Color color = targetImage.color;
        float startAlpha = color.a;
        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            float t = Mathf.Clamp01(time / fadeDuration);
            color.a = Mathf.Lerp(startAlpha, targetAlpha, t);
            targetImage.color = color;
            yield return null;
        }

        color.a = targetAlpha;
        targetImage.color = color;
    }
}
