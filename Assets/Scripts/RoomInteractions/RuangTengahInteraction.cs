using System.Collections;
using UnityEngine;

public class RuangTengahInteraction : MonoBehaviour, IInteractionBlocker, IRoomNameHoverCondition
{
    [Header("Dialog")]
    [SerializeField] private DialogueSystem dialogueSystem;

    [Header("Arrow Back")]
    [SerializeField] private GameObject arrowBack;

    [Header("Artifact Zoom")]
    [SerializeField] private ArtifactZoomController artifactZoomController;

    [Header("Pengaturan Perpindahan Ruangan")]
    [SerializeField] private string previousSceneName = "RuangMakan";

    [Header("Patung")]
    [SerializeField] private GameObject patung;

    [Header("Kain")]
    [SerializeField] private GameObject kain;

    [Header("Kain Audio")]
    [SerializeField] private AudioSource kainAudioSource;
    [SerializeField] private AudioClip bisikanPerempuan;

    [Header("Tepak Sirih")]
    [SerializeField] private GameObject tepakSirih;
    [SerializeField] private GameObject messyTepakSirihZoom;
    [SerializeField] private GameObject dimmerTepakSirih;
    [SerializeField] private GameObject tepakSirihZoom;
    [SerializeField] private GameObject tepakSirihInventory;
    [SerializeField] private GameObject buttonInvestigasiArtefak;
    [SerializeField] private InventoryUIController inventoryUIController;
    [SerializeField] private TepakSirihPuzzle tepakSirihPuzzle;

    [Header("TepakSirihAudioSource")]
    [SerializeField] private AudioSource tepakSirihAudioSource;
    [SerializeField] private AudioClip tepakSirihOpenSound;
    [SerializeField] private AudioClip tepakSirihPickupSound;

    [Header("Pengaturan Event")]
    [SerializeField] private float eventDelay = 1f;

    [Header("Notifikasi Artefak")]
    [SerializeField] private ArtifactNotificationController artifactNotification;

    private bool interactionBusy;
    private bool zoomOpen;

    private bool patungClickedOnce;
    private bool kainClickedOnce;

    private void Awake()
    {
        // Pulihkan status interaksi sebelumnya.
        patungClickedOnce = NiskalaProgress.patungClickedOnce;
        kainClickedOnce = NiskalaProgress.kainClickedOnce;

        // ArrowBack ditampilkan saat pertama masuk ruangan.
        SetArrowBack(true);

        if (NiskalaProgress.tepakSirihCollected)
        {
            SetActiveSafe(tepakSirih, false);
            SetActiveSafe(messyTepakSirihZoom, false);
            SetActiveSafe(dimmerTepakSirih, false);
            SetActiveSafe(tepakSirihZoom, false);
        }
        else
        {
            SetActiveSafe(tepakSirih, true);
            SetActiveSafe(messyTepakSirihZoom, false);
            SetActiveSafe(dimmerTepakSirih, false);
            SetActiveSafe(tepakSirihZoom, false);
        }
    }

    // =========================================
    // PATUNG
    // =========================================

    public void ClickPatung()
    {
        if (IsInteractionBlocked())
            return;

        if (!patungClickedOnce)
        {
            // Simpan status bahwa Patung sudah pernah diklik.
            patungClickedOnce = true;
            NiskalaProgress.patungClickedOnce = true;

            interactionBusy = true;
            BeginInteraction("Patung");

            SetArrowBack(false);

            StartCoroutine(PlayPatungEvent());
        }
    }

    private IEnumerator PlayPatungEvent()
    {
        // Jeda singkat sebelum dialog dimulai.
        yield return new WaitForSeconds(eventDelay);

        yield return StartDialogue(
            "Patung seorang ratu...",
            "Siapa dia?"
        );

        // Event selesai.
        interactionBusy = false;
        EndInteraction();

        // Tampilkan tombol untuk menutup Zoom.
        SetArrowBack(true);

        Debug.Log("Event Patung Ruang Tengah selesai.");
    }

    // =========================================
    // KAIN
    // =========================================

    public void ClickKain()
    {
        if (IsInteractionBlocked())
            return;

        if (!kainClickedOnce)
        {
            // Simpan status bahwa Kain sudah pernah diklik.
            kainClickedOnce = true;
            NiskalaProgress.kainClickedOnce = true;

            interactionBusy = true;
            BeginInteraction("Kain");

            SetArrowBack(false);

            StartCoroutine(PlayKainEvent());
        }
    }

    private IEnumerator PlayKainEvent()
    {
        // Jeda sebelum suara bisikan.
        yield return new WaitForSeconds(eventDelay);

        // Putar suara bisikan perempuan.
        if (kainAudioSource != null)
        {
            kainAudioSource.clip = bisikanPerempuan;
            kainAudioSource.Play();
        }

        // Jeda agar pemain merasakan suasana sebelum dialog.
        yield return new WaitForSeconds(eventDelay);

        yield return StartDialogue(
            "Siapa yang bicara?"
        );

        // Event selesai.
        interactionBusy = false;
        EndInteraction();

        // Tampilkan tombol untuk menutup Zoom.
        SetArrowBack(true);

        Debug.Log("Event Kain Ruang Tengah selesai.");
    }

    // =====================================================
    // TEPAK SIRIH
    // =====================================================

    public void ClickTepakSirih()
    {
        if (IsInteractionBlocked())
            return;

        if (NiskalaProgress.tepakSirihCollected)
        {
            OpenTepakSirihZoom();
            return;
        }

        if (NiskalaProgress.tepakSirihPuzzleCompleted)
        {
            OnTepakSirihPuzzleCompleted();
            return;
        }

        if (messyTepakSirihZoom == null ||
            tepakSirih == null ||
            tepakSirihPuzzle == null)
        {
            Debug.LogError(
                "Referensi Tepak Sirih belum lengkap."
            );
            return;
        }

        tepakSirih.SetActive(false);
        messyTepakSirihZoom.SetActive(true);
        SetActiveSafe(dimmerTepakSirih, true);

        zoomOpen = true;

        // Nonaktifkan drag selama dialog berlangsung.
        tepakSirihPuzzle.SetPuzzleInteractable(false);

        if (!NiskalaProgress.tepakSirihIntroShown)
        {
            NiskalaProgress.tepakSirihIntroShown = true;

            interactionBusy = true;

            BeginInteraction();

            SetArrowBack(false);

            StartCoroutine(PlayTepakSirihIntro());
        }
        else
        {
            // Jika dialog sudah pernah ditampilkan,
            // puzzle langsung dapat dimainkan.
            tepakSirihPuzzle.SetPuzzleInteractable(true);

            SetArrowBack(true);
        }

        Debug.Log("Puzzle Tepak Sirih dibuka.");
    }

    private IEnumerator PlayTepakSirihIntro()
    {
        // Putar suara pembukaan Tepak Sirih.
        if (tepakSirihAudioSource != null && tepakSirihOpenSound != null)
        {
            tepakSirihAudioSource.clip = tepakSirihOpenSound;
            tepakSirihAudioSource.Play();
        }

        yield return StartDialogue(
            "Tepak Sirih?",
            "Seharusnya aku bisa menyusunnya ke dalam kotak ini..."
        );

        // Dialog sudah selesai.
        interactionBusy = false;

        EndInteraction();

        // Sekarang objek puzzle dapat di-drag.
        if (tepakSirihPuzzle != null)
        {
            tepakSirihPuzzle.SetPuzzleInteractable(true);
        }

        // Tampilkan kembali ArrowBack.
        SetArrowBack(true);

        Debug.Log("Dialog pembuka Tepak Sirih selesai.");
    }

    public void OnTepakSirihPuzzleCompleted()
    {
        NiskalaProgress.tepakSirihPuzzleCompleted = true;
        NiskalaProgress.tepakSirihCollected = true;

        // Tampilkan notifikasi artefak berhasil diperoleh.
        if (artifactNotification != null)
        {
            artifactNotification.ShowNotification(
                "Artefak Ditemukan"
            );
        }

        // Putar suara saat Tepak Sirih berhasil diambil.
        if (tepakSirihAudioSource != null && tepakSirihPickupSound != null)
        {
            tepakSirihAudioSource.clip = tepakSirihPickupSound;
            tepakSirihAudioSource.Play();
        }


        if (messyTepakSirihZoom != null)
            messyTepakSirihZoom.SetActive(false);

        // Matikan dimmer ketika puzzle berhasil diselesaikan.
        SetActiveSafe(dimmerTepakSirih, false);

        if (tepakSirih != null)
            tepakSirih.SetActive(false);

        if (tepakSirihZoom != null)
            tepakSirihZoom.SetActive(true);

        if (tepakSirihInventory != null)
            tepakSirihInventory.SetActive(true);

        if (buttonInvestigasiArtefak != null)
            buttonInvestigasiArtefak.SetActive(true);

        if (inventoryUIController != null)
            inventoryUIController.RefreshInventory();

        zoomOpen = true;

        Debug.Log("Tepak Sirih berhasil diperoleh dan masuk inventory.");
    }

    public void ClickTepakSirihInventory()
    {
        if (!NiskalaProgress.tepakSirihCollected)
            return;

        if (IsInteractionBlocked())
            return;

        OpenTepakSirihZoom();
    }

    private void OpenTepakSirihZoom()
    {
        if (tepakSirihZoom != null)
            tepakSirihZoom.SetActive(true);

        if (buttonInvestigasiArtefak != null)
            buttonInvestigasiArtefak.SetActive(true);

        zoomOpen = true;
        SetArrowBack(true);

        Debug.Log("Tepak Sirih dibuka dari inventory.");
    }

    // =========================================
    // ZOOM
    // =========================================

    private bool OpenZoom(
        GameObject originalObject,
        GameObject zoomObject)
    {
        if (originalObject == null || zoomObject == null)
        {
            Debug.LogError(
                "Objek asli atau objek Zoom belum dihubungkan."
            );

            return false;
        }

        // Sembunyikan objek asli.
        originalObject.SetActive(false);

        // Tampilkan objek Zoom.
        zoomObject.SetActive(true);

        zoomOpen = true;

        // ArrowBack disembunyikan selama event berlangsung.
        SetArrowBack(false);

        Debug.Log("Zoom dibuka: " + zoomObject.name);

        return true;
    }

    private void CloseAllZoom()
    {
        if (messyTepakSirihZoom != null &&
            messyTepakSirihZoom.activeSelf)
        {
            messyTepakSirihZoom.SetActive(false);

            // Matikan dimmer ketika Zoom Tepak Sirih ditutup.
            SetActiveSafe(dimmerTepakSirih, false);

            if (!NiskalaProgress.tepakSirihCollected)
                SetActiveSafe(tepakSirih, true);
        }

        if (tepakSirihZoom != null &&
            tepakSirihZoom.activeSelf)
        {
            tepakSirihZoom.SetActive(false);

            // Sembunyikan tombol investigasi
            // ketika tampilan Tepak Sirih ditutup.
            SetActiveSafe(buttonInvestigasiArtefak, false);
        }

        zoomOpen = false;

        // ArrowBack kembali ditampilkan.
        SetArrowBack(true);

        Debug.Log("Zoom Ruang Tengah ditutup.");
    }

    // =========================================
    // ARROW BACK
    // =========================================

    public void ClickArrowBack()
    {
        // Tidak dapat menekan ArrowBack saat event berlangsung.
        if (interactionBusy)
            return;

        // Tutup Zoom artefak inventory terlebih dahulu.
        if (artifactZoomController != null &&
            artifactZoomController.TryCloseArtifactZoom())
        {
            // Pastikan status Zoom Ruang Tengah ikut diperbarui.
            zoomOpen = false;

            // ArrowBack tetap ditampilkan untuk kembali ke ruangan sebelumnya.
            SetArrowBack(true);

            return;
        }

        // Jika Zoom objek ruangan masih terbuka, tutup Zoom terlebih dahulu.
        if (zoomOpen)
        {
            CloseAllZoom();
            return;
        }

        // Jika tidak ada Zoom yang terbuka, kembali ke Ruang Makan.
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.LoadScene(
                previousSceneName
            );
        }
        else
        {
            Debug.LogError(
                "SceneTransitionManager tidak ditemukan."
            );
        }
    }

    // =========================================
    // DIALOG
    // =========================================

    private IEnumerator StartDialogue(params string[] lines)
    {
        if (dialogueSystem == null)
        {
            Debug.LogError(
                "DialogueSystem belum dihubungkan."
            );

            yield break;
        }

        bool started = dialogueSystem.StartDialogue(
            "Arka",
            lines
        );

        if (started)
            yield return WaitForDialogue();
    }

    private IEnumerator WaitForDialogue()
    {
        while (dialogueSystem != null &&
               dialogueSystem.IsDialogueActive)
        {
            yield return null;
        }
    }

    // =========================================
    // INTERACTION LOCK
    // =========================================

    private void BeginInteraction()
    {
        GameEvents.RaiseInteractionStarted();

        Debug.Log(
            "RuangTengahInteraction: Interaksi dimulai."
        );
    }

    private void BeginInteraction(string interactionName)
    {
        GameEvents.RaiseInteractionStarted(interactionName);

        Debug.Log(
            "RuangTengahInteraction: Interaksi dimulai - " +
            interactionName
        );
    }

    private void EndInteraction()
    {
        GameEvents.RaiseInteractionFinished();

        Debug.Log(
            "RuangTengahInteraction: Interaksi selesai."
        );
    }

    public bool IsInteractionBlocked()
    {
        // Blokir interaksi saat Zoom artefak terbuka.
        if (artifactZoomController != null &&
            artifactZoomController.IsArtifactZoomOpen)
        {
            return true;
        }

        // Blokir saat event sedang berlangsung.
        if (interactionBusy)
            return true;

        // Blokir saat Zoom objek ruangan terbuka.
        if (zoomOpen)
            return true;

        // Blokir saat dialog masih berlangsung.
        if (dialogueSystem != null &&
            dialogueSystem.IsDialogueActive)
            return true;

        return false;
    }

    public bool CanShowRoomName()
    {
        return !IsInteractionBlocked();
    }

    // =========================================
    // BANTUAN
    // =========================================

    private void SetArrowBack(bool visible)
    {
        if (arrowBack != null)
            arrowBack.SetActive(visible);
    }

    private void SetActiveSafe(GameObject target, bool state)
    {
        if (target != null)
            target.SetActive(state);
    }
}
