using UnityEngine;
using UnityEngine.UI;

public class FadeIn : MonoBehaviour
{
    [SerializeField] private RawImage targetImage;
    [SerializeField] private float fadeDuration = 0.6f;

    public void Play()
    {
        if (targetImage == null) return;

        StopAllCoroutines();
        StartCoroutine(FadeInRoutine());
    }

    private System.Collections.IEnumerator FadeInRoutine()
    {
        Color color = targetImage.color;
        float startAlpha = color.a;
        float time = 0f;
    
        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            float t = Mathf.Clamp01(time / fadeDuration);
            color.a = Mathf.Lerp(startAlpha, 1f, t);
            targetImage.color = color;
            yield return null;
        }

        color.a = 1f;
        targetImage.color = color;
    }
}
