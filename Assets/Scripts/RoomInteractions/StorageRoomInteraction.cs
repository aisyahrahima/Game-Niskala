
using System.Collections;
using UnityEngine;

public class StorageRoomInteraction : MonoBehaviour, IInteractionBlocker, IRoomNameHoverCondition
{
    [Header("Gentong Audio")]
    [SerializeField] private AudioSource gentongThunderSource;
    [SerializeField] private AudioSource gentongWhisperSource;
    [SerializeField] private AudioSource gentongJumpscareSource;
    [SerializeField] private AudioSource gentongMoveSource;

    [Header("Bakul Audio")]
    [SerializeField] private AudioSource bakulPickupSource;

     [Header("Bakul Audio")]
    [SerializeField] private AudioSource catatanSource;

    [Header("Catatan")]
    [SerializeField] private GameObject catatan;
    [SerializeField] private GameObject catatanZoom;
    [SerializeField] private GameObject catatanDimmer;
    [SerializeField] private GameObject arrowBack;

    [Header("Dialog")]
    [SerializeField] private DialogueSystem dialogueSystem;

    [Header("Gentong")]
    [SerializeField] private GameObject gentong;
    [SerializeField] private GameObject jumpscare;
    [SerializeField] private GameObject bakul;

    [Header("Animasi Jumpscare")]
    [SerializeField] private CanvasGroup jumpscareCanvasGroup;
    [SerializeField] private float jumpscareFadeInDuration = 0.2f;
    [SerializeField] private float jumpscareHoldDuration = 1.1f;
    [SerializeField] private float jumpscareFadeOutDuration = 0.4f;

    [Header("Animasi Gentong")]
    [SerializeField] private RectTransform gentongRectTransform;
    [SerializeField] private CanvasGroup gentongCanvasGroup;
    [SerializeField] private Vector2 gentongShiftedPosition;
    [SerializeField] private float gentongFadeDuration = 0.5f;

    [Header("Kilatan Jendela Cahaya")]
    [SerializeField] private GameObject jendelaCahaya;
    [SerializeField] private CanvasGroup jendelaCahayaCanvasGroup;

    [SerializeField] private int jumlahKilatan = 3;
    [SerializeField] private float durasiKilatan = 0.12f;
    [SerializeField] private float jedaAntarKilatan = 0.12f;

    [Header("Bakul")]
    [SerializeField] private GameObject bakulZoom;
    [SerializeField] private GameObject bakulInventory;
    [SerializeField] private GameObject buttonInvestigasiArtefak;

    [Header("Inventory UI")]
    [SerializeField] private InventoryUIController inventoryUIController;

    [Header("Artifact Zoom")]
    [SerializeField] private ArtifactZoomController artifactZoomController;

    [Header("Notifikasi Artefak")]
    [SerializeField] private ArtifactNotificationController artifactNotification;

    private bool eventRunning;
    private string currentEvent = "";
    private int gentongClickCount;
    private int catatanDialogueIndex;
    private bool bakulUnlocked;
    private bool isWaitingForRoomDialogue;
    private bool interactionEventActive;

    private void Start()
    {
        // Pulihkan jumlah klik Gentong.
        gentongClickCount = NiskalaProgress.gentongClickCount;

        // Pulihkan status Bakul.
        bakulUnlocked = NiskalaProgress.bakulUnlocked;

        // Pulihkan posisi Gentong jika sudah pernah bergeser.
        if (NiskalaProgress.gentongShifted)
        {
            if (gentongRectTransform != null)
            {
                gentongRectTransform.anchoredPosition =
                    gentongShiftedPosition;
            }

            if (gentongCanvasGroup != null)
                gentongCanvasGroup.alpha = 1f;
        }

        // Bakul sudah terlihat sejak awal,
        // kecuali jika sudah diambil pemain.
        if (bakul != null)
        {
            bakul.SetActive(!NiskalaProgress.bakulCollected);
        }

        Debug.Log(
            "Progres Ruang Penyimpanan berhasil dipulihkan."
        );
    }

    private void BeginStorageInteraction(string interactionName)
    {
        if (interactionEventActive)
            return;

        interactionEventActive = true;

        GameEvents.RaiseInteractionStarted(interactionName);

        Debug.Log(
            "StorageRoomInteraction: Interaksi dimulai - " +
            interactionName
        );
    }

    private void EndStorageInteraction()
    {
        if (!interactionEventActive)
            return;

        interactionEventActive = false;

        GameEvents.RaiseInteractionFinished();

        Debug.Log(
            "StorageRoomInteraction: Interaksi selesai."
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

        // Jangan izinkan interaksi saat event berlangsung.
        if (eventRunning)
            return true;

        // Jangan izinkan interaksi saat dialog berlangsung.
        if (dialogueSystem != null &&
            dialogueSystem.IsDialogueActive)
        {
            return true;
        }

        // Jangan izinkan interaksi saat Zoom Catatan terbuka.
        if (catatanZoom != null && catatanZoom.activeSelf)
            return true;

        // Jangan izinkan interaksi saat Zoom Bakul terbuka.
        if (bakulZoom != null && bakulZoom.activeSelf)
            return true;

        return false;
    }

    public bool CanShowRoomName()
    {
        return !IsInteractionBlocked();
    }

    private readonly string[] catatanDialogue =
    {
        "Hmm...",
        "Seharusnya ada maksud dari dokumen ini..."
    };

    private void OnEnable()
    {
        GameEvents.DialogueFinished += OnDialogueFinished;
    }

    private void OnDisable()
    {
        // 1. Hentikan semua coroutine milik script ini.
        StopAllCoroutines();

        // 2. Akhiri event interaksi jika masih aktif.
        EndStorageInteraction();

        // 3. Reset status event yang sedang berjalan.
        eventRunning = false;
        isWaitingForRoomDialogue = false;
        currentEvent = "";

        // 4. Sembunyikan jumpscare dan reset transparansinya.
        if (jumpscare != null)
            jumpscare.SetActive(false);

        if (jumpscareCanvasGroup != null)
            jumpscareCanvasGroup.alpha = 0f;

        // 5. Sembunyikan efek kilatan jendela.
        if (jendelaCahaya != null)
            jendelaCahaya.SetActive(false);

        if (jendelaCahayaCanvasGroup != null)
            jendelaCahayaCanvasGroup.alpha = 0f;

        // 6. Tutup zoom sementara dan tombol investigasi.
        if (catatanZoom != null)
            catatanZoom.SetActive(false);

        if (catatanDimmer != null)
            catatanDimmer.SetActive(false);

        if (bakulZoom != null)
            bakulZoom.SetActive(false);

        if (buttonInvestigasiArtefak != null)
            buttonInvestigasiArtefak.SetActive(false);

        // 7. Pulihkan tampilan Catatan jika sebelumnya sedang dizoom.
        if (catatan != null)
            catatan.SetActive(true);

        // 8. Tampilkan kembali tombol kembali.
        if (arrowBack != null)
            arrowBack.SetActive(true);

        // 9. Lepaskan langganan event dialog.
        GameEvents.DialogueFinished -= OnDialogueFinished;

        Debug.Log(
            "StorageRoomInteraction: Status interaksi dan " +
            "efek sementara telah dibersihkan."
        );
    }

    private void OnDialogueFinished()
    {
        if (!eventRunning || !isWaitingForRoomDialogue)
            return;

        isWaitingForRoomDialogue = false;

        if (currentEvent == "Catatan" ||
            currentEvent.StartsWith("Gentong") ||
            currentEvent == "BakulTerhalang")
        {
            FinishCurrentEvent();
        }
    }

    private void Awake()
    {
        if (jumpscare != null)
        {
            jumpscare.SetActive(false);

            if (jumpscareCanvasGroup == null)
                jumpscareCanvasGroup =
                    jumpscare.GetComponent<CanvasGroup>();
        }

        if (catatanZoom != null)
            catatanZoom.SetActive(false);

        if (catatanDimmer != null)
            catatanDimmer.SetActive(false);

        if (bakulZoom != null)
            bakulZoom.SetActive(false);

        if (buttonInvestigasiArtefak != null)
            buttonInvestigasiArtefak.SetActive(false);

        // Ambil komponen dari objek Gentong jika belum diisi.
        if (gentong != null)
        {
            if (gentongRectTransform == null)
                gentongRectTransform =
                    gentong.GetComponent<RectTransform>();

            if (gentongCanvasGroup == null)
                gentongCanvasGroup =
                    gentong.GetComponent<CanvasGroup>();
        }

        if (jendelaCahaya != null)
        {
            jendelaCahaya.SetActive(false);

            if (jendelaCahayaCanvasGroup == null)
            {
                jendelaCahayaCanvasGroup =
                    jendelaCahaya.GetComponent<CanvasGroup>();
            }

            if (jendelaCahayaCanvasGroup != null)
                jendelaCahayaCanvasGroup.alpha = 0f;
        }
    }

    private IEnumerator PlayJendelaCahayaFlash()
    {
        if (jendelaCahaya == null)
        {
            Debug.LogWarning(
                "Jendela_Cahaya belum dihubungkan di Inspector."
            );
            yield break;
        }

        jendelaCahaya.SetActive(true);

        int flashes = Mathf.Max(1, jumlahKilatan);
        float flashDuration = Mathf.Max(0.01f, durasiKilatan);
        float interval = Mathf.Max(0f, jedaAntarKilatan);

        for (int i = 0; i < flashes; i++)
        {
            // Cahaya muncul.
            if (jendelaCahayaCanvasGroup != null)
            {
                jendelaCahayaCanvasGroup.alpha = 1f;
            }

            yield return new WaitForSeconds(flashDuration);

            // Cahaya menghilang sesaat.
            if (jendelaCahayaCanvasGroup != null)
            {
                jendelaCahayaCanvasGroup.alpha = 0f;
            }
            else
            {
                jendelaCahaya.SetActive(false);
                yield return new WaitForSeconds(interval);

                if (i < flashes - 1)
                    jendelaCahaya.SetActive(true);

                continue;
            }

            if (i < flashes - 1)
                yield return new WaitForSeconds(interval);
        }

        // Pastikan gambar benar-benar tidak terlihat setelah efek selesai.
        if (jendelaCahayaCanvasGroup != null)
            jendelaCahayaCanvasGroup.alpha = 0f;

        jendelaCahaya.SetActive(false);

        Debug.Log("Efek kilatan Jendela_Cahaya selesai.");
    }

    // =====================================================
    // DIALOG
    // =====================================================

    private bool StartRoomDialogue(params string[] lines)
    {
        if (dialogueSystem == null)
        {
            Debug.LogError(
                "DialogueSystem belum dihubungkan di Inspector."
            );

            isWaitingForRoomDialogue = false;
            FinishCurrentEvent();
            return false;
        }

        isWaitingForRoomDialogue = false;

        bool started = dialogueSystem.StartDialogue(
            "Arka",
            lines
        );

        if (!started)
        {
            Debug.LogWarning(
                "Dialog RuangPenyimpanan gagal dimulai."
            );

            FinishCurrentEvent();
            return false;
        }

        isWaitingForRoomDialogue = true;
        return true;
    }

    private void FinishCurrentEvent()
    {
        // Zoom Catatan masih terbuka setelah dialog selesai.
        // Karena itu, event interaksinya belum boleh diakhiri.
        bool keepInteractionForCatatanZoom =
            currentEvent == "Catatan";

        eventRunning = false;
        isWaitingForRoomDialogue = false;
        currentEvent = "";

        if (arrowBack != null)
            arrowBack.SetActive(true);

        if (!keepInteractionForCatatanZoom)
            EndStorageInteraction();
    }

    // =====================================================
    // CATATAN
    // =====================================================

    public void OpenCatatan()
    {
        if (IsInteractionBlocked())
            return;

        if (catatan == null || catatanZoom == null)
        {
            Debug.LogError(
                "Catatan atau Catatan Zoom belum dihubungkan."
            );
            return;
        }

        eventRunning = true;
        currentEvent = "Catatan";

        BeginStorageInteraction("Catatan");

        catatan.SetActive(false);

        // Aktifkan Dimmer di belakang Catatan_Zoom.
        if (catatanDimmer != null)
            catatanDimmer.SetActive(true);

        catatanZoom.SetActive(true);

        if (arrowBack != null)
            arrowBack.SetActive(false);

        StartCoroutine(StartCatatanDialogue());
    }

    private IEnumerator StartCatatanDialogue()
    {
        if (catatanSource != null)
            catatanSource.Play();

        yield return new WaitForSeconds(2f);

        if (!eventRunning || currentEvent != "Catatan")
            yield break;

        StartRoomDialogue(
            "Hmm...",
            "Seharusnya ada maksud dari dokumen ini..."
        );
    }

    private void FinishCatatanEvent()
    {
        Debug.Log("Event Catatan selesai.");
        FinishCurrentEvent();
    }

    public void CloseCatatanZoom()
    {
        if (eventRunning)
            return;

        catatanZoom.SetActive(false);

        // Matikan Dimmer ketika Zoom Catatan ditutup.
        if (catatanDimmer != null)
            catatanDimmer.SetActive(false);

        catatan.SetActive(true);

        if (arrowBack != null)
            arrowBack.SetActive(true);

        EndStorageInteraction();
    }

    // =====================================================
    // GENTONG
    // =====================================================

    public void ClickGentong()
    {
        if (IsInteractionBlocked())
            return;

        eventRunning = true;

        BeginStorageInteraction("Gentong");

        if (arrowBack != null)
            arrowBack.SetActive(false);

        gentongClickCount++;

        NiskalaProgress.gentongClickCount = gentongClickCount;

        currentEvent = "Gentong" + gentongClickCount;

        Debug.Log("Gentong diklik: " + gentongClickCount);

        StartCoroutine(GentongEvent());
    }

    private IEnumerator GentongEvent()
    {
        switch (gentongClickCount)
        {
            case 1:
                Debug.Log("Event Gentong 1 dimulai.");

                yield return new WaitForSeconds(1f);

                // Suara benda jatuh dan kilatan dimulai bersamaan.
                    if (gentongThunderSource != null)
                        gentongThunderSource.Play();
                StartCoroutine(PlayJendelaCahayaFlash());

                yield return new WaitForSeconds(2f);

                StartRoomDialogue("Hujannya semakin deras...");
                break;

            case 2:
                Debug.Log("Event Gentong 2 dimulai.");

                yield return new WaitForSeconds(1f);

                 if (gentongWhisperSource != null)
                    gentongWhisperSource.Play();

                yield return new WaitForSeconds(1.2f);

                StartRoomDialogue("Jangan bilang ada seseorang...");
                break;

            case 3:
                Debug.Log("Event Gentong 3 dimulai.");

                yield return new WaitForSeconds(1.5f);
                // Putar suara jumpscare.
                if (gentongJumpscareSource != null)
                    gentongJumpscareSource.Play();

                yield return StartCoroutine(PlayJumpscare());

                yield return new WaitForSeconds(2f);

                StartRoomDialogue("Sosok bayangan...Apa hanya imajinasiku?");
                break;

            case 4:
                Debug.Log("Event Gentong 4 dimulai.");

                yield return new WaitForSeconds(0.5f);

                if (gentongMoveSource != null)
                    gentongMoveSource.Play();

                // Gentong bergeser dengan efek fade.
                yield return StartCoroutine(ShiftGentong());

                bakulUnlocked = true;

                NiskalaProgress.bakulUnlocked = true;
                NiskalaProgress.gentongShifted = true;

                bakul.SetActive(true);

                Debug.Log("Gentong bergeser. Bakul terbuka.");

                yield return new WaitForSeconds(1f);

                StartRoomDialogue("Bakul...?");
                break;

            default:
                // Tidak ada event tambahan setelah klik keempat.
                FinishCurrentEvent();
                break;
        }
    }

    private IEnumerator PlayJumpscare()
    {
        if (jumpscare == null || jumpscareCanvasGroup == null)
        {
            Debug.LogError(
                "Jumpscare atau CanvasGroup Jumpscare belum dihubungkan."
            );
            yield break;
        }

        float fadeIn = Mathf.Max(0.01f, jumpscareFadeInDuration);
        float hold = Mathf.Max(0f, jumpscareHoldDuration);
        float fadeOut = Mathf.Max(0.01f, jumpscareFadeOutDuration);

        // Aktifkan jumpscare dalam keadaan transparan.
        jumpscareCanvasGroup.alpha = 0f;
        jumpscare.SetActive(true);

        Debug.Log("JUMPSCARE FADE IN");

        // Fade in: transparan menjadi terlihat.
        float elapsed = 0f;

        while (elapsed < fadeIn)
        {
            elapsed += Time.deltaTime;

            jumpscareCanvasGroup.alpha =
                Mathf.Clamp01(elapsed / fadeIn);

            yield return null;
        }

        jumpscareCanvasGroup.alpha = 1f;

        // Tahan jumpscare agar pemain sempat melihatnya.
        yield return new WaitForSeconds(hold);

        Debug.Log("JUMPSCARE FADE OUT");

        // Fade out: terlihat menjadi transparan.
        elapsed = 0f;

        while (elapsed < fadeOut)
        {
            elapsed += Time.deltaTime;

            jumpscareCanvasGroup.alpha =
                1f - Mathf.Clamp01(elapsed / fadeOut);

            yield return null;
        }

        jumpscareCanvasGroup.alpha = 0f;
        jumpscare.SetActive(false);

        Debug.Log("JUMPSCARE SELESAI");
    }

    private IEnumerator ShiftGentong()
    {
        if (gentong == null || gentongRectTransform == null)
        {
            Debug.LogError(
                "Gentong atau RectTransform Gentong belum dihubungkan."
            );
            yield break;
        }

        Vector2 originalPosition =
            gentongRectTransform.anchoredPosition;

        // Tanpa CanvasGroup, geser langsung sebagai fallback.
        if (gentongCanvasGroup == null)
        {
            Debug.LogWarning(
                "CanvasGroup Gentong belum ada. " +
                "Gentong akan bergeser tanpa fade."
            );

            gentongRectTransform.anchoredPosition =
                gentongShiftedPosition;

            yield break;
        }

        float duration = Mathf.Max(0.01f, gentongFadeDuration);
        float elapsed = 0f;

        // Fade keluar.
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            gentongCanvasGroup.alpha =
                Mathf.Lerp(1f, 0f, elapsed / duration);

            yield return null;
        }

        gentongCanvasGroup.alpha = 0f;

        // Pindahkan Gentong agar tidak menutupi Bakul.
        gentongRectTransform.anchoredPosition =
            gentongShiftedPosition;

        // Fade masuk.
        elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            gentongCanvasGroup.alpha =
                Mathf.Lerp(0f, 1f, elapsed / duration);

            yield return null;
        }

        gentongCanvasGroup.alpha = 1f;

        Debug.Log(
            "Gentong berpindah dari " + originalPosition +
            " ke " + gentongShiftedPosition
        );
    }

    private void FinishGentongEvent()
    {
        Debug.Log(currentEvent + " selesai.");
        FinishCurrentEvent();
    }

    // =====================================================
    // BAKUL TERHALANG
    // =====================================================

    public void HandleBakulClick()
    {
        if (IsInteractionBlocked())
            return;

        if (bakulUnlocked)
        {
            ClickBakul();
        }
        else
        {
            ClickBlockedBakul();
        }
    }

    public void ClickBlockedBakul()
    {
        if (IsInteractionBlocked())
            return;

        eventRunning = true;
        currentEvent = "BakulTerhalang";

        BeginStorageInteraction("BakulTerhalang");

        if (arrowBack != null)
            arrowBack.SetActive(false);

        StartRoomDialogue(
            "Benda ini terhalang sesuatu."
        );
    }

    private void FinishBlockedBakulEvent()
    {
        Debug.Log("Event Bakul terhalang selesai.");
        FinishCurrentEvent();
    }

    // =====================================================
    // BAKUL ZOOM DAN INVENTORY
    // =====================================================

    public void ClickBakul()
    {
        if (IsInteractionBlocked())
            return;

        Debug.Log("Bakul diklik.");

        if (bakulPickupSource != null)
            bakulPickupSource.Play();

        // Bakul di ruangan menghilang setelah diambil.
        bakul.SetActive(false);

        // Simpan status pengambilan Bakul.
        NiskalaProgress.bakulCollected = true;

        // Tampilkan notifikasi artefak berhasil diperoleh.
        if (artifactNotification != null)
        {
            artifactNotification.ShowNotification(
                "Artefak Ditemukan"
            );
        }

        if (inventoryUIController != null)
            inventoryUIController.RefreshInventory();

        // Buka tampilan zoom Bakul.
        OpenBakulZoom();
    }

    public void ClickBakulInventory()
    {
        if (IsInteractionBlocked())
            return;

        Debug.Log("Bakul di inventory diklik.");
        OpenBakulZoom();
    }

    private void OpenBakulZoom()
    {
        BeginStorageInteraction("BakulZoom");

        bakulZoom.SetActive(true);

        if (buttonInvestigasiArtefak != null)
            buttonInvestigasiArtefak.SetActive(true);

        if (arrowBack != null)
            arrowBack.SetActive(true);
    }

    public void CloseBakulZoom()
    {
        if (eventRunning)
            return;

        bakulZoom.SetActive(false);

        if (buttonInvestigasiArtefak != null)
            buttonInvestigasiArtefak.SetActive(false);

        if (arrowBack != null)
            arrowBack.SetActive(true);

        EndStorageInteraction();

        // Periksa apakah dialog pengantar LoreOrder
        // perlu dijalankan setelah Zoom ditutup.
        if (artifactZoomController != null)
        {
            artifactZoomController.TryStartPendingLoreOrderTransition();
        }
    }

    // =====================================================
    // ARROW BACK
    // =====================================================

    public void ClickArrowBack()
    {
        if (eventRunning)
            return;

        // Prioritas 1: tutup Zoom Bakul.
        if (bakulZoom != null && bakulZoom.activeSelf)
        {
            CloseBakulZoom();
            return;
        }

        // Prioritas 2: tutup Zoom Catatan.
        if (catatanZoom != null && catatanZoom.activeSelf)
        {
            CloseCatatanZoom();
            return;
        }

        // Prioritas 3: tutup Zoom artefak inventory.
        if (artifactZoomController != null &&
            artifactZoomController.TryCloseArtifactZoom())
        {
            return;
        }

        // Prioritas 4: kembali ke Ruang Makan.
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.LoadScene("RuangMakan");
        }
        else
        {
            Debug.LogError(
                "SceneTransitionManager tidak ditemukan."
            );
        }
    }
}