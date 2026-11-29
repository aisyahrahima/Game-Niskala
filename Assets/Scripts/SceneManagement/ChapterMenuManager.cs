using System.Collections;
using UnityEngine;

public class ChapterMenuManager : MonoBehaviour
{
    [Header("Chapter Locked Notification")]
    [SerializeField] private GameObject chapterLockedText;
    [SerializeField] private float notificationDuration = 1f;
    [SerializeField] private float fadeOutDuration = 0.3f;

    private Coroutine notificationCoroutine;
    private CanvasGroup notificationCanvasGroup;

    public void SelectChapter1()
    {
        if (MainMenuBGM.Instance != null)
        {
            MainMenuBGM.Instance.StopBGM();
        }

        // Memulai permainan baru dengan progres kosong.
        NiskalaProgress.ResetAll();

        if (SceneTransitionManager.Instance == null)
        {
            Debug.LogError(
                "SceneTransitionManager tidak ditemukan."
            );

            return;
        }

        SceneTransitionManager.Instance.LoadScene("Opening");
    }

    public void SelectLockedChapter()
    {
        if (chapterLockedText == null)
        {
            Debug.LogError(
                "ChapterLockedText belum dihubungkan."
            );

            return;
        }

        // Hentikan pemberitahuan sebelumnya jika masih berjalan.
        if (notificationCoroutine != null)
        {
            StopCoroutine(notificationCoroutine);
        }

        // Ambil CanvasGroup dari ChapterLockedText.
        notificationCanvasGroup =
            chapterLockedText.GetComponent<CanvasGroup>();

        // Tambahkan CanvasGroup jika belum tersedia.
        if (notificationCanvasGroup == null)
        {
            notificationCanvasGroup =
                chapterLockedText.AddComponent<CanvasGroup>();
        }

        // Reset opacity agar gambar tampil penuh.
        notificationCanvasGroup.alpha = 1f;

        // Tampilkan gambar pemberitahuan.
        chapterLockedText.SetActive(true);

        // Jalankan coroutine pemberitahuan.
        notificationCoroutine = StartCoroutine(
            HideNotification()
        );
    }

    private IEnumerator HideNotification()
    {
        // Hitung waktu tampil normal sebelum fade out.
        float displayTime = Mathf.Max(
            0f,
            notificationDuration - fadeOutDuration
        );

        // Tampilkan gambar dengan opacity penuh.
        yield return new WaitForSecondsRealtime(displayTime);

        // Mulai fade out.
        float elapsedTime = 0f;
        float startingAlpha = notificationCanvasGroup.alpha;

        while (elapsedTime < fadeOutDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsedTime / fadeOutDuration
            );

            notificationCanvasGroup.alpha = Mathf.Lerp(
                startingAlpha,
                0f,
                progress
            );

            yield return null;
        }

        // Pastikan opacity mencapai 0.
        notificationCanvasGroup.alpha = 0f;

        // Nonaktifkan gambar setelah total 1 detik.
        chapterLockedText.SetActive(false);

        // Reset opacity untuk pemunculan berikutnya.
        notificationCanvasGroup.alpha = 1f;

        notificationCoroutine = null;
    }

    public void BackToMainMenu()
    {
        if (SceneTransitionManager.Instance == null)
        {
            Debug.LogError(
                "SceneTransitionManager tidak ditemukan."
            );

            return;
        }

        SceneTransitionManager.Instance.LoadScene("MainMenu");
    }
}