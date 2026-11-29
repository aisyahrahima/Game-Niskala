using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class LoreFragmentPlayer : MonoBehaviour
{
    [Header("Video Player")]
    [SerializeField] private VideoPlayer videoPlayer;

    [Header("Fade Transition")]
    [SerializeField] private LoreFragmentFadeController fadeController;

    private bool hasReturned;
    private Coroutine returnCoroutine;
    private Coroutine playbackCoroutine;

    private void Start()
    {
        if (videoPlayer == null)
        {
            Debug.LogError(
                "VideoPlayer belum dihubungkan."
            );
            return;
        }

        if (fadeController == null)
        {
            Debug.LogError(
                "LoreFragmentFadeController belum dihubungkan."
            );
            return;
        }

        // Video tidak boleh diputar berulang.
        videoPlayer.isLooping = false;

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
            "Video LoreFragment siap diputar."
        );

        // Terapkan pengaturan volume dari MainMenu.
        ApplyVideoVolume(source);

        if (playbackCoroutine != null)
            StopCoroutine(playbackCoroutine);

        playbackCoroutine = StartCoroutine(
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
            "Volume LoreFragment diterapkan: " +
            savedVolume + "%"
        );
    }

    private IEnumerator StartVideoSequence()
    {
        // Fade-in background dari hitam.
        yield return StartCoroutine(
            fadeController.FadeInRoutine()
        );

        Debug.Log(
            "Fade-in selesai. Video mulai diputar."
        );

        // Mulai video setelah fade-in selesai.
        videoPlayer.Play();

        playbackCoroutine = null;
    }

    private void OnVideoFinished(VideoPlayer source)
    {
        ReturnToPreviousRoom();
    }

    private void OnVideoError(
        VideoPlayer source,
        string message
    )
    {
        Debug.LogError(
            "Terjadi kesalahan saat memutar video: " + message
        );

        // Kembali ke ruangan asal jika video gagal.
        ReturnToPreviousRoom();
    }

    private void ReturnToPreviousRoom()
    {
        if (hasReturned)
            return;

        hasReturned = true;

        if (!ArtifactLoreFlow.pendingReturn)
        {
            Debug.LogError(
                "Data scene asal tidak ditemukan."
            );
            return;
        }

        returnCoroutine = StartCoroutine(
            ReturnToPreviousRoomSequence()
        );
    }

    private IEnumerator ReturnToPreviousRoomSequence()
    {
        string targetScene =
            ArtifactLoreFlow.returnSceneName;

        Debug.Log(
            "Video selesai. Fade-out dimulai sebelum kembali ke: " +
            targetScene
        );

        // Fade-out background layar lore.
        yield return StartCoroutine(
            fadeController.FadeOutRoutine()
        );

        Debug.Log(
            "Fade-out selesai. Kembali ke: " +
            targetScene
        );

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

    private void OnDestroy()
    {
        if (videoPlayer == null)
            return;

        videoPlayer.loopPointReached -= OnVideoFinished;
        videoPlayer.errorReceived -= OnVideoError;
        videoPlayer.prepareCompleted -= OnVideoPrepared;
    }
}