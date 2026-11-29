using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class FullLorePlayer : MonoBehaviour
{
    [Header("Video Player")]
    [SerializeField] private VideoPlayer videoPlayer;

    [Header("Video Fade")]
    [SerializeField] private CanvasGroup videoCanvasGroup;
    [SerializeField] private float fadeInDuration = 1.5f;
    [SerializeField] private float fadeOutDuration = 0f;

    [Header("Black Screen Delay")]
    [SerializeField] private float initialBlackDuration = 1f;
    [SerializeField] private float finalBlackDuration = 0f;

    private bool hasReturned;
    private bool isTransitioning;
    private Coroutine transitionCoroutine;

    private void Start()
    {
        if (videoPlayer == null)
        {
            Debug.LogError(
                "VideoPlayer belum dihubungkan."
            );

            return;
        }

        if (videoCanvasGroup == null)
        {
            Debug.LogError(
                "CanvasGroup VideoDisplay belum dihubungkan."
            );

            return;
        }

        // Video tidak boleh diputar berulang.
        videoPlayer.isLooping = false;

        // Video dimulai dalam keadaan tidak terlihat.
        videoCanvasGroup.alpha = 0f;

        // Daftarkan event ketika video selesai.
        videoPlayer.loopPointReached += OnVideoFinished;

        // Daftarkan event jika video gagal diputar.
        videoPlayer.errorReceived += OnVideoError;

        // Daftarkan event ketika video siap.
        videoPlayer.prepareCompleted += OnVideoPrepared;

        // Siapkan video sebelum mulai diputar.
        videoPlayer.Prepare();
    }

    private void OnVideoPrepared(VideoPlayer source)
    {
        Debug.Log(
            "Video FullLore siap diputar."
        );

        // Terapkan pengaturan volume dari MainMenu.
        ApplyVideoVolume(source);

        if (transitionCoroutine != null)
            StopCoroutine(transitionCoroutine);

        transitionCoroutine = StartCoroutine(
            StartVideoSequence()
        );
    }

    private void ApplyVideoVolume(VideoPlayer source)
    {
        // Ambil pengaturan volume dari MainMenu.
        float savedVolume = PlayerPrefs.GetFloat(
            "GameVolume",
            100f
        );

        // Ubah nilai 0-100 menjadi 0-1.
        float videoVolume = savedVolume / 100f;

        // Terapkan volume pada seluruh audio track video.
        for (ushort track = 0;
             track < source.audioTrackCount;
             track++)
        {
            source.SetDirectAudioVolume(
                track,
                videoVolume
            );
        }

        Debug.Log(
            "Volume FullLore diterapkan: " +
            savedVolume + "%"
        );
    }

    private IEnumerator StartVideoSequence()
    {
        // Tunggu layar hitam selama 1 detik.
        yield return new WaitForSecondsRealtime(
            initialBlackDuration
        );

        Debug.Log(
            "Jeda layar hitam selesai. Video mulai diputar."
        );

        // Mulai video.
        videoPlayer.Play();

        // Fade-in video.
        yield return StartCoroutine(
            FadeVideo(
                0f,
                1f,
                fadeInDuration
            )
        );

        Debug.Log(
            "Fade-in Video FullLore selesai."
        );

        transitionCoroutine = null;
    }

    private void OnVideoFinished(VideoPlayer source)
    {
        ReturnToLastRoom();
    }

    private void OnVideoError(
        VideoPlayer source,
        string message
    )
    {
        Debug.LogError(
            "Terjadi kesalahan saat memutar FullLore: " +
            message
        );

        ReturnToLastRoom();
    }

    private void ReturnToLastRoom()
    {
        if (hasReturned)
            return;

        hasReturned = true;

        if (!LoreOrderFlow.pendingFullLoreReturn)
        {
            Debug.LogError(
                "Data ruangan terakhir tidak ditemukan."
            );

            return;
        }

        string targetScene =
            LoreOrderFlow.returnRoomAfterFullLore;

        if (string.IsNullOrWhiteSpace(targetScene))
        {
            Debug.LogError(
                "Nama ruangan terakhir kosong."
            );

            return;
        }

        if (transitionCoroutine != null)
            StopCoroutine(transitionCoroutine);

        transitionCoroutine = StartCoroutine(
            ReturnToLastRoomSequence(targetScene)
        );
    }

    private IEnumerator ReturnToLastRoomSequence(
        string targetScene
    )
    {
        if (!isTransitioning)
        {
            isTransitioning = true;

            Debug.Log(
                "FullLore selesai. Fade-out video dimulai."
            );

            // Fade-out video.
            yield return StartCoroutine(
                FadeVideo(
                    videoCanvasGroup.alpha,
                    0f,
                    fadeOutDuration
                )
            );

            Debug.Log(
                "Fade-out video selesai."
            );

            // Tunggu layar hitam selama 1 detik.
            yield return new WaitForSecondsRealtime(
                finalBlackDuration
            );

            Debug.Log(
                "Jeda layar hitam akhir selesai."
            );
        }

        // Tandai bahwa pemain baru saja kembali dari FullLore.
        NiskalaProgress.pendingFullLoreIntro = true;

        // Bersihkan data perpindahan FullLore.
        LoreOrderFlow.Clear();

        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.LoadScene(
                targetScene
            );
        }
        else
        {
            Debug.LogError(
                "SceneTransitionManager tidak ditemukan."
            );
        }
    }

    private IEnumerator FadeVideo(
        float startAlpha,
        float targetAlpha,
        float duration
    )
    {
        float elapsed = 0f;

        duration = Mathf.Max(0.01f, duration);

        videoCanvasGroup.alpha = startAlpha;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            videoCanvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                Mathf.Clamp01(elapsed / duration)
            );

            yield return null;
        }

        videoCanvasGroup.alpha = targetAlpha;
    }

    private void OnDestroy()
    {
        if (videoPlayer == null)
            return;

        videoPlayer.loopPointReached -= OnVideoFinished;
        videoPlayer.errorReceived -= OnVideoError;
        videoPlayer.prepareCompleted -= OnVideoPrepared;
    }
}