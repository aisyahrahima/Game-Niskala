
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndingSceneController : MonoBehaviour
{
    [Header("Narasi Ending")]
    [SerializeField] private TMP_Text endingText;

    [TextArea(5, 15)]
    [SerializeField] private string endingNarration;

    [SerializeField] private float characterDelay = 0.04f;

    [Header("Image Selesai")]
    [SerializeField] private GameObject selesaiImage;
    [SerializeField] private CanvasGroup selesaiCanvasGroup;
    [SerializeField] private float selesaiFadeDuration = 1f;

    [Header("Tombol Main Menu")]
    [SerializeField] private Button mainMenuButton;

    private bool narrationFinished;

    private void Awake()
    {
        if (endingText != null)
            endingText.text = "";

        // Persiapan Image Selesai.
        if (selesaiImage != null)
        {
            selesaiImage.SetActive(false);
        }

        if (selesaiCanvasGroup != null)
        {
            selesaiCanvasGroup.alpha = 0f;
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.gameObject.SetActive(false);
            mainMenuButton.onClick.AddListener(BackToMainMenu);
        }
    }

    private void Start()
    {
        if (endingText == null || mainMenuButton == null)
        {
            Debug.LogError(
                "EndingText atau MainMenuButton belum dihubungkan."
            );
            return;
        }

        StartCoroutine(PlayEndingNarration());
    }

    private IEnumerator PlayEndingNarration()
    {
        narrationFinished = false;
        endingText.text = "";

        // Menampilkan narasi Ending dengan efek typewriter.
        foreach (char character in endingNarration)
        {
            endingText.text += character;

            yield return new WaitForSecondsRealtime(
                characterDelay
            );
        }

        Debug.Log("Narasi Ending selesai.");

        // Menampilkan Image Selesai setelah narasi selesai.
        if (selesaiImage != null &&
            selesaiCanvasGroup != null)
        {
            selesaiImage.SetActive(true);
            selesaiCanvasGroup.alpha = 0f;

            // Menjalankan fade-in Image Selesai.
            yield return StartCoroutine(
                FadeSelesaiImage()
            );
        }
        else
        {
            Debug.LogWarning(
                "Referensi Selesai Image atau CanvasGroup belum lengkap."
            );
        }

        // Tombol MainMenu baru aktif setelah fade-in selesai.
        mainMenuButton.gameObject.SetActive(true);

        narrationFinished = true;

        Debug.Log("Image Selesai ditampilkan. MainMenuButton aktif.");
    }

    private IEnumerator FadeSelesaiImage()
    {
        float duration = Mathf.Max(
            0.01f,
            selesaiFadeDuration
        );

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / duration
            );

            selesaiCanvasGroup.alpha = Mathf.Lerp(
                0f,
                1f,
                progress
            );

            yield return null;
        }

        selesaiCanvasGroup.alpha = 1f;
    }

    private void BackToMainMenu()
    {
        if (!narrationFinished)
            return;

        // Reset ambience misterius untuk sesi permainan berikutnya.
        if (AmbienceManager.Instance != null)
        {
            AmbienceManager.Instance.ResetAmbience();
        }

        // Hentikan ambience hujan.
        if (StorageRainAmbience.Instance != null)
        {
            StorageRainAmbience.Instance.StopRain();
        }

        // Hentikan seluruh audio pengejaran Mayang.
        if (MayangChaseManager.Instance != null)
        {
            MayangChaseManager.Instance.StopAllChaseAudio();
        }

        // Hentikan BGM Ending.
        if (EndingMelancholicBGM.Instance != null)
        {
            EndingMelancholicBGM.Instance.StopBGM();
        }

        // Pastikan game tidak dalam keadaan pause.
        Time.timeScale = 1f;
        AudioListener.pause = false;

        // Reset seluruh progres permainan.
        NiskalaProgress.ResetAll();

        // Bersihkan alur investigasi artefak.
        ArtifactLoreFlow.Clear();
        LoreOrderFlow.Clear();

        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.LoadScene("MainMenu");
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
        if (mainMenuButton != null)
            mainMenuButton.onClick.RemoveListener(BackToMainMenu);
    }
}
