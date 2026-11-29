using System.Collections;
using UnityEngine;

public class LoreFragmentFadeController : MonoBehaviour
{
    [Header("Fade Overlay")]
    [SerializeField] private CanvasGroup fadeCanvasGroup;

    [Header("Fade Duration")]
    [SerializeField] private float fadeInDuration = 1.5f;
    [SerializeField] private float fadeOutDuration = 1.5f;

    private Coroutine fadeCoroutine;

    private void Awake()
    {
        if (fadeCanvasGroup == null)
        {
            Debug.LogError(
                "CanvasGroup FadeOverlay belum dihubungkan!"
            );
            return;
        }

        // Awal scene dimulai dalam keadaan hitam.
        fadeCanvasGroup.alpha = 1f;
    }

    public IEnumerator FadeInRoutine()
    {
        if (fadeCanvasGroup == null)
            yield break;

        yield return StartFade(
            1f,
            0f,
            fadeInDuration
        );
    }

    public IEnumerator FadeOutRoutine()
    {
        if (fadeCanvasGroup == null)
            yield break;

        yield return StartFade(
            fadeCanvasGroup.alpha,
            1f,
            fadeOutDuration
        );
    }

    private IEnumerator StartFade(
        float startAlpha,
        float targetAlpha,
        float duration
    )
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }

        fadeCoroutine = StartCoroutine(
            FadeRoutine(
                startAlpha,
                targetAlpha,
                duration
            )
        );

        yield return fadeCoroutine;
    }

    private IEnumerator FadeRoutine(
        float startAlpha,
        float targetAlpha,
        float duration
    )
    {
        float elapsed = 0f;

        duration = Mathf.Max(0.01f, duration);

        fadeCanvasGroup.alpha = startAlpha;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            fadeCanvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                Mathf.Clamp01(elapsed / duration)
            );

            yield return null;
        }

        fadeCanvasGroup.alpha = targetAlpha;

        fadeCoroutine = null;
    }
}