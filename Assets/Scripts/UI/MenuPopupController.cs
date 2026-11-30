using UnityEngine;
using UnityEngine.Video;
using UnityEngine.InputSystem;

public class MenuPopupController : MonoBehaviour
{
    [Header("Panel Menu")]
    [SerializeField] private GameObject menuPopup;
    [SerializeField] private GameObject settingsPopup;
    [SerializeField] private GameObject exitConfirmPopup;

    [Header("Video Player")]
    [SerializeField] private VideoPlayer gledekOverlay;
    [SerializeField] private VideoPlayer hujanOverlay;

    private bool previousPauseState = false;

    private bool gledekWasPlaying = false;
    private bool hujanWasPlaying = false;

    private void Awake()
    {
        // Semua popup tertutup saat permainan dimulai.
        CloseAllPopups();

        // Pastikan gameplay berjalan saat scene dimulai.
        UpdatePauseState();
    }

    private void Update()
    {
        // Jangan izinkan ESC membuka MenuPopup
        // ketika Tertangkap_Screen sedang aktif.
        if (TertangkapOverlayPersistence.Instance != null &&
            TertangkapOverlayPersistence.Instance.IsTertangkapScreenActive)
        {
            return;
        }

        if (Keyboard.current == null ||
            !Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            return;
        }

        // Esc hanya membuka MenuPopup jika
        // seluruh popup sedang tertutup.
        bool isPopupOpen =
            (menuPopup != null && menuPopup.activeSelf) ||
            (settingsPopup != null && settingsPopup.activeSelf) ||
            (exitConfirmPopup != null && exitConfirmPopup.activeSelf);

        if (!isPopupOpen)
        {
            OpenMenu();
        }
    }

    public void OpenMenu()
    {
        // Jangan izinkan MenuPopup dibuka
        // ketika Tertangkap_Screen sedang aktif.
        if (TertangkapOverlayPersistence.Instance != null &&
            TertangkapOverlayPersistence.Instance.IsTertangkapScreenActive)
        {
            return;
        }

        CloseAllPopups();

        if (menuPopup != null)
            menuPopup.SetActive(true);

        UpdatePauseState();
    }

    public void ContinueGame()
    {
        CloseAllPopups();

        UpdatePauseState();
    }

    public void OpenSettings()
    {
        if (menuPopup != null)
            menuPopup.SetActive(false);

        if (settingsPopup != null)
            settingsPopup.SetActive(true);

        UpdatePauseState();
    }

    public void BackToMenu()
    {
        if (settingsPopup != null)
            settingsPopup.SetActive(false);

        if (exitConfirmPopup != null)
            exitConfirmPopup.SetActive(false);

        if (menuPopup != null)
            menuPopup.SetActive(true);

        UpdatePauseState();
    }

    public void OpenExitConfirmation()
    {
        if (menuPopup != null)
            menuPopup.SetActive(false);

        if (exitConfirmPopup != null)
            exitConfirmPopup.SetActive(true);

        UpdatePauseState();
    }

    public void CancelExit()
    {
        if (exitConfirmPopup != null)
            exitConfirmPopup.SetActive(false);

        if (menuPopup != null)
            menuPopup.SetActive(true);

        UpdatePauseState();
    }

    public void ConfirmExit()
    {
        Debug.Log(
            "Pemain memilih kembali ke MainMenu tanpa menyimpan progress."
        );

        // Pastikan gameplay dan audio tidak lagi dalam kondisi pause.
        Time.timeScale = 1f;
        AudioListener.pause = false;

        // Hentikan video.
        StopVideos();

        // Hentikan ambience misterius.
        if (AmbienceManager.Instance != null)
        {
            AmbienceManager.Instance.StopAmbience();
        }

        // Hentikan ambience hujan.
        if (StorageRainAmbience.Instance != null)
        {
            StorageRainAmbience.Instance.StopRain();
        }

        // Reset seluruh status dan audio pengejaran Mayang.
        if (MayangChaseManager.Instance != null)
        {
            MayangChaseManager.Instance.ResetChaseState();
        }

        // Hentikan BGM Ending jika sedang aktif.
        if (EndingMelancholicBGM.Instance != null)
        {
            EndingMelancholicBGM.Instance.StopBGM();
        }

        // Hapus seluruh progres sesi permainan.
        NiskalaProgress.ResetAll();

        // Bersihkan alur investigasi artefak.
        ArtifactLoreFlow.Clear();
        LoreOrderFlow.Clear();

        // Kembali ke MainMenu.
        if (SceneTransitionManager.Instance == null)
        {
            Debug.LogError(
                "SceneTransitionManager tidak ditemukan."
            );
            return;
        }

        SceneTransitionManager.Instance.LoadScene("MainMenu");
    }

    private void CloseAllPopups()
    {
        if (menuPopup != null)
            menuPopup.SetActive(false);

        if (settingsPopup != null)
            settingsPopup.SetActive(false);

        if (exitConfirmPopup != null)
            exitConfirmPopup.SetActive(false);
    }

    private void UpdatePauseState()
    {
        // Periksa apakah minimal satu popup sedang aktif.
        bool isPopupOpen =
            (menuPopup != null && menuPopup.activeSelf) ||
            (settingsPopup != null && settingsPopup.activeSelf) ||
            (exitConfirmPopup != null && exitConfirmPopup.activeSelf);

        // Hentikan atau jalankan kembali gameplay.
        Time.timeScale = isPopupOpen ? 0f : 1f;

        // Hentikan atau jalankan kembali seluruh audio.
        AudioListener.pause = isPopupOpen;

        // Pause atau resume video hanya ketika
        // status pause benar-benar berubah.
        if (isPopupOpen != previousPauseState)
        {
            if (isPopupOpen)
            {
                PauseVideos();
            }
            else
            {
                ResumeVideos();
            }

            previousPauseState = isPopupOpen;
        }

        Debug.Log(
            isPopupOpen
                ? "GAMEPLAY, AUDIO, DAN VIDEO PAUSED"
                : "GAMEPLAY, AUDIO, DAN VIDEO RESUMED"
        );
    }

    private void PauseVideos()
    {
        // Pause GledekOverlay.
        if (gledekOverlay != null)
        {
            gledekWasPlaying = gledekOverlay.isPlaying;

            if (gledekWasPlaying)
            {
                gledekOverlay.Pause();
            }
        }

        // Pause HujanOverlay.
        if (hujanOverlay != null)
        {
            hujanWasPlaying = hujanOverlay.isPlaying;

            if (hujanWasPlaying)
            {
                hujanOverlay.Pause();
            }
        }
    }

    private void ResumeVideos()
    {
        // Resume GledekOverlay jika sebelumnya sedang berjalan.
        if (gledekOverlay != null && gledekWasPlaying)
        {
            gledekOverlay.Play();
        }

        // Resume HujanOverlay jika sebelumnya sedang berjalan.
        if (hujanOverlay != null && hujanWasPlaying)
        {
            hujanOverlay.Play();
        }

        // Reset status.
        gledekWasPlaying = false;
        hujanWasPlaying = false;
    }

    private void StopVideos()
    {
        if (gledekOverlay != null)
        {
            gledekOverlay.Stop();
        }

        if (hujanOverlay != null)
        {
            hujanOverlay.Stop();
        }

        gledekWasPlaying = false;
        hujanWasPlaying = false;
    }
}