using System.Collections;
using UnityEngine;
using TMPro;

public class ArtifactNotificationController : MonoBehaviour
{
    [Header("UI Notifikasi")]
    [SerializeField] private GameObject notificationObject;
    [SerializeField] private CanvasGroup notificationCanvasGroup;
    [SerializeField] private TMP_Text notificationText;

    [Header("Durasi Notifikasi")]
    [SerializeField] private float totalDuration = 2f;
    [SerializeField] private float fadeDuration = 0.3f;

    private Coroutine notificationCoroutine;

    private void Awake()
    {
        if (notificationObject != null)
            notificationObject.SetActive(false);

        if (notificationCanvasGroup != null)
            notificationCanvasGroup.alpha = 0f;
    }

    public void ShowNotification(string message)
    {
        if (notificationObject == null ||
            notificationCanvasGroup == null ||
            notificationText == null)
        {
            Debug.LogError(
                "Referensi ArtifactNotificationController belum lengkap."
            );

            return;
        }

        // Hentikan notifikasi sebelumnya jika masih berjalan.
        if (notificationCoroutine != null)
        {
            StopCoroutine(notificationCoroutine);
        }

        notificationText.text = message;

        notificationCanvasGroup.alpha = 0f;
        notificationObject.SetActive(true);

        notificationCoroutine = StartCoroutine(
            NotificationSequence()
        );
    }

    private IEnumerator NotificationSequence()
    {
        float fadeTime = Mathf.Clamp(
            fadeDuration,
            0f,
            totalDuration / 2f
        );

        float visibleDuration =
            totalDuration - (fadeTime * 2f);

        // Fade In.
        yield return StartCoroutine(
            Fade(0f, 1f, fadeTime)
        );

        // Tampil penuh.
        yield return new WaitForSeconds(
            visibleDuration
        );

        // Fade Out.
        yield return StartCoroutine(
            Fade(1f, 0f, fadeTime)
        );

        // Sembunyikan notifikasi setelah selesai.
        notificationObject.SetActive(false);

        notificationCanvasGroup.alpha = 0f;

        notificationCoroutine = null;
    }

    private IEnumerator Fade(
        float startAlpha,
        float targetAlpha,
        float duration
    )
    {
        if (duration <= 0f)
        {
            notificationCanvasGroup.alpha = targetAlpha;
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / duration
            );

            notificationCanvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                progress
            );

            yield return null;
        }

        notificationCanvasGroup.alpha = targetAlpha;
    }
}