
using System.Collections;
using UnityEngine;

public class RuangTamuInteraction : MonoBehaviour,
    IInteractionBlocker, IRoomNameHoverCondition
{
    [Header("Dialog")]
    [SerializeField] private DialogueSystem dialogueSystem;

    [Header("Jumpscare Audio")]
    public AudioSource jumpscareSource;
    public AudioClip jumpscareSound;

    [Header("Jumpscare Audio 2 - Sisir")]
    public AudioSource jumpscareSource2;
    public AudioClip jumpscareSound2;

    [Header("Audio Interaksi")]
    [SerializeField] private AudioSource interactionSource;
    [SerializeField] private AudioClip doorLockedSound;
    [SerializeField] private AudioClip doorClosedSound;
    [SerializeField] private AudioClip femaleLaughSound;
    [SerializeField] private AudioClip slamSound;
    [SerializeField] private AudioClip soldierFootstepsSound;

    [Header("Arrow Back")]
    [SerializeField] private GameObject arrowBack;

    [Header("UI Objektif")]
    [SerializeField] private GameObject objektifEksplorasi;
    [SerializeField] private TMPro.TMP_Text teksObjektif;
    [SerializeField] private CanvasGroup objektifCanvasGroup;

    [Header("Animasi Objektif")]
    [SerializeField] private float objektifTotalDuration = 2f;
    [SerializeField] private float objektifFadeDuration = 0.3f;

    [Header("Pintu Ruang Tamu")]
    [SerializeField] private GameObject pintuDikunci;

    [Header("Artifact Zoom")]
    [SerializeField] private ArtifactZoomController artifactZoomController;

    [Header("Lukisan")]
    [SerializeField] private GameObject lukisan;
    [SerializeField] private GameObject lukisanZoom;
    [SerializeField] private GameObject lukisanDimmer;

    [Header("Perhiasan")]
    [SerializeField] private GameObject perhiasan;
    [SerializeField] private GameObject perhiasanZoom;
    [SerializeField] private GameObject perhiasanDimmer;
    [SerializeField] private GameObject jumpscare;

    [Header("Animasi Jumpscare")]
    [SerializeField] private RectTransform jumpscareRect;
    [SerializeField] private float jumpscareDuration = 1f;
    [SerializeField] private float jumpscareMoveDistance = 800f;

    [Header("Sisir")]
    [SerializeField] private GameObject sisir;
    [SerializeField] private GameObject sisirZoom;
    [SerializeField] private GameObject sisirRambutZoom;
    [SerializeField] private GameObject sisirDimmer;

    [Header("Senjata")]
    [SerializeField] private GameObject senjata;

    [Header("Efek Getaran")]
    [SerializeField] private RectTransform gameplay;
    [SerializeField] private float shakeDuration = 0.3f;
    [SerializeField] private float shakeMagnitude = 8f;

    private bool interactionBusy;
    private bool zoomOpen;

    private bool lukisanClickedOnce;
    private bool perhiasanClickedOnce;
    private bool sisirClickedOnce;
    private bool senjataClickedOnce;

    private Vector2 originalGameplayPosition;
    private Vector2 originalJumpscarePosition;

    private void Awake()
    {
        SetActiveSafe(lukisanZoom, false);
        SetActiveSafe(lukisanDimmer, false);
        SetActiveSafe(perhiasanZoom, false);
        SetActiveSafe(perhiasanDimmer, false);
        SetActiveSafe(sisirZoom, false);
        SetActiveSafe(sisirRambutZoom, false);
        SetActiveSafe(sisirDimmer, false);
        SetActiveSafe(jumpscare, false);

        SetActiveSafe(objektifEksplorasi, false);

        if (objektifCanvasGroup != null)
            objektifCanvasGroup.alpha = 0f;

        SetArrowBack(false);

        if (gameplay != null)
            originalGameplayPosition = gameplay.anchoredPosition;

        if (jumpscareRect != null)
            originalJumpscarePosition = jumpscareRect.anchoredPosition;
    }

    private void Start()
    {
        // Pulihkan progres interaksi objek.
        lukisanClickedOnce =
            NiskalaProgress.lukisanClickedOnce;

        perhiasanClickedOnce =
            NiskalaProgress.perhiasanClickedOnce;

        sisirClickedOnce =
            NiskalaProgress.sisirClickedOnce;

        senjataClickedOnce =
            NiskalaProgress.senjataClickedOnce;

        // Pintu_Dikunci hanya aktif saat pertama kali
        // pemain memasuki RuangTamu.
        SetActiveSafe(
            pintuDikunci,
            !NiskalaProgress.ruangTamuOpeningDialogueShown
        );

        // Periksa apakah dialog pembuka sudah pernah ditampilkan.
        if (!NiskalaProgress.ruangTamuOpeningDialogueShown)
        {
            // Simpan status agar dialog tidak muncul kembali.
            NiskalaProgress.ruangTamuOpeningDialogueShown = true;

            StartCoroutine(OpeningSequence());
        }
        else
        {
            Debug.Log(
                "Dialog pembuka Ruang Tamu sudah pernah ditampilkan."
            );
        }
    }

    // =========================================
    // DIALOG PEMBUKA RUANG TAMU
    // =========================================

    private IEnumerator OpeningSequence()
    {
        interactionBusy = true;
        BeginInteraction();

         yield return new WaitForSeconds(0.5f);

         // Suara pintu tertutup.
        if (interactionSource != null && doorClosedSound != null)
        {
            interactionSource.PlayOneShot(doorClosedSound);
            yield return new WaitForSeconds(doorClosedSound.length);
        }

        // Suara pintu terkunci.
        if (interactionSource != null && doorLockedSound != null)
        {
            interactionSource.PlayOneShot(doorLockedSound);
            yield return new WaitForSeconds(doorLockedSound.length);
        }

        // Jeda 1.5 detik sebelum dialog pembuka.
        yield return new WaitForSeconds(1.5f);

        // Nonaktifkan Pintu_Dikunci sesaat sebelum dialog dimulai.
        SetActiveSafe(pintuDikunci, false);

        if (dialogueSystem != null)
        {
            bool started = dialogueSystem.StartDialogue(
                "Arka",
                "Hah?",
                "Kenapa tiba-tiba pintunya langsung terkunci?",
                "....",
                "Yah... mau tidak mau aku harus tetap di sini untuk sementara.",
                "Sekalian berteduh juga."
            );

            if (started)
                yield return WaitForDialogue();
        }
        else
        {
            Debug.LogError("DialogueSystem belum dihubungkan.");
        }

        // Menampilkan objektif setelah dialog opening selesai.
        if (objektifEksplorasi != null &&
            teksObjektif != null &&
            objektifCanvasGroup != null)
        {
            yield return StartCoroutine(
                ObjektifSequence()
            );
        }
        else
        {
            Debug.LogWarning(
                "Referensi UI Objektif RuangTamu belum lengkap."
            );
        }

        // Membuka kembali interaksi setelah objektif selesai.
        interactionBusy = false;
        EndInteraction();

        Debug.Log("Dialog pembuka RuangTamu selesai.");
    }

    // =========================================
    // OBJEKTIF RUANG TAMU
    // =========================================

    private IEnumerator ObjektifSequence()
    {
        // Mengatur teks objektif.
        teksObjektif.text = "EKSPLORASI BANGUNAN";

        // Aktifkan panel objektif.
        objektifEksplorasi.SetActive(true);

        // Mulai dari transparan.
        objektifCanvasGroup.alpha = 0f;

        float fadeDuration = Mathf.Clamp(
            objektifFadeDuration,
            0f,
            objektifTotalDuration / 2f
        );

        float visibleDuration =
            objektifTotalDuration - (fadeDuration * 2f);

        // Fade In.
        yield return StartCoroutine(
            FadeObjektif(0f, 1f, fadeDuration)
        );

        // Tampil penuh.
        yield return new WaitForSeconds(
            visibleDuration
        );

        // Fade Out.
        yield return StartCoroutine(
            FadeObjektif(1f, 0f, fadeDuration)
        );

        // Nonaktifkan panel setelah selesai.
        objektifEksplorasi.SetActive(false);

        objektifCanvasGroup.alpha = 0f;
    }

    private IEnumerator FadeObjektif(
        float startAlpha,
        float targetAlpha,
        float duration
    )
    {
        if (duration <= 0f)
        {
            objektifCanvasGroup.alpha = targetAlpha;
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / duration
            );

            objektifCanvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                progress
            );

            yield return null;
        }

        objektifCanvasGroup.alpha = targetAlpha;
    }

    // =========================================
    // LUKISAN
    // =========================================

    public void ClickLukisan()
    {
        if (IsInteractionBlocked())
            return;

        bool firstClick = !lukisanClickedOnce;

        OpenZoom(lukisan, lukisanZoom);

        // Aktifkan latar hitam ketika Lukisan dizoom.
        if (lukisanDimmer != null)
            lukisanDimmer.SetActive(true);

        if (firstClick)
        {
            lukisanClickedOnce = true;
            NiskalaProgress.lukisanClickedOnce = true;

            interactionBusy = true;
            BeginInteraction();

            Debug.Log("SFX: Suara perempuan tertawa.");

            StartCoroutine(PlayLukisanDialogue());
        }
        else
        {
            SetArrowBack(true);
        }
    }

    private IEnumerator PlayLukisanDialogue()
    {
        yield return new WaitForSeconds(1f);
        // Memutar suara perempuan tertawa.
        if (interactionSource != null && femaleLaughSound != null)
        {
            interactionSource.PlayOneShot(femaleLaughSound);

            yield return new WaitForSeconds(femaleLaughSound.length);
        }

        yield return StartDialogue(
            "Darimana suara itu berasal?"
        );

        interactionBusy = false;
        EndInteraction();

        SetArrowBack(true);
    }

    // =========================================
    // PERHIASAN
    // =========================================

    public void ClickPerhiasan()
    {
        if (IsInteractionBlocked())
            return;

        bool firstClick = !perhiasanClickedOnce;

        OpenZoom(perhiasan, perhiasanZoom);

        // Aktifkan dimmer ketika Perhiasan dizoom.
        SetActiveSafe(perhiasanDimmer, true);

        if (firstClick)
        {
            perhiasanClickedOnce = true;
            NiskalaProgress.perhiasanClickedOnce = true;

            interactionBusy = true;
            BeginInteraction();

            StartCoroutine(PlayPerhiasanEvent());
        }
        else
        {
            SetArrowBack(true);
        }
    }

    private IEnumerator PlayPerhiasanEvent()
    {
       // Memutar suara jumpscare Perhiasan.
        if (interactionSource != null && slamSound != null)
        {
            interactionSource.PlayOneShot(slamSound);
        }
        yield return new WaitForSeconds(0.05f);
        if (jumpscareSource != null && jumpscareSound != null)
        {
            jumpscareSource.PlayOneShot(jumpscareSound);
        }

        // Jumpscare langsung muncul setelah Perhiasan diklik.
        if (jumpscare != null)
        {
            if (jumpscareRect != null)
                jumpscareRect.anchoredPosition = originalJumpscarePosition;

            jumpscare.SetActive(true);
        }

        Debug.Log("Jumpscare: Tangan tiba-tiba menempel di layar pemain.");

        // Efek getaran layar berlangsung bersamaan dengan jumpscare.
        Debug.Log("Efek getaran layar dimulai.");

        yield return StartCoroutine(ShakeScreen());

        // Tangan bergeser ke bawah sebelum menghilang.
        if (jumpscare != null && jumpscare.activeSelf)
        {
            yield return StartCoroutine(MoveJumpscareDown());

            jumpscare.SetActive(false);
        }

        Debug.Log("Jumpscare Perhiasan selesai.");

        // Jeda setelah jumpscare sebelum dialog.
        yield return new WaitForSeconds(1f);

        yield return StartDialogue("Astaga!");

        interactionBusy = false;
        EndInteraction();

        SetArrowBack(true);
    }

    private IEnumerator MoveJumpscareDown()
    {
        if (jumpscareRect == null)
        {
            Debug.LogWarning("Jumpscare RectTransform belum dihubungkan.");
            yield break;
        }

        Vector2 startPosition = jumpscareRect.anchoredPosition;

        Vector2 targetPosition = startPosition +
            new Vector2(0f, -jumpscareMoveDistance);

        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, jumpscareDuration);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            // Gerakan dimulai dan berakhir secara halus.
            t = Mathf.SmoothStep(0f, 1f, t);

            jumpscareRect.anchoredPosition = Vector2.Lerp(
                startPosition,
                targetPosition,
                t
            );

            yield return null;
        }

        jumpscareRect.anchoredPosition = targetPosition;
    }

    private IEnumerator ShakeScreen()
    {
        if (gameplay == null)
            yield break;

        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            float x = Random.Range(
                -shakeMagnitude,
                shakeMagnitude
            );

            float y = Random.Range(
                -shakeMagnitude,
                shakeMagnitude
            );

            gameplay.anchoredPosition =
                originalGameplayPosition + new Vector2(x, y);

            elapsed += Time.deltaTime;
            yield return null;
        }

        gameplay.anchoredPosition = originalGameplayPosition;
    }

    // =========================================
    // SISIR
    // =========================================

    public void ClickSisir()
    {
        if (IsInteractionBlocked())
            return;

        bool firstClick = !sisirClickedOnce;

        if (firstClick)
        {
            OpenZoom(sisir, sisirZoom);

            // Pastikan Sisir asli tetap nonaktif.
            SetActiveSafe(sisir, false);

            // Aktifkan dimmer Sisir.
            SetActiveSafe(sisirDimmer, true);

            sisirClickedOnce = true;
            NiskalaProgress.sisirClickedOnce = true;

            interactionBusy = true;
            BeginInteraction();

            StartCoroutine(PlaySisirEvent());
        }
        else
        {
            // Nonaktifkan Sisir asli.
            SetActiveSafe(sisir, false);

            // Aktifkan dimmer Sisir.
            SetActiveSafe(sisirDimmer, true);

            // Gunakan visual rambut pada klik berikutnya.
            SetActiveSafe(sisirZoom, false);
            SetActiveSafe(sisirRambutZoom, true);

            zoomOpen = true;

            SetArrowBack(true);
        }
    }

    private IEnumerator PlaySisirEvent()
    {
        yield return new WaitForSeconds(0.5f);

        // Pastikan Sisir asli tetap nonaktif.
        SetActiveSafe(sisir, false);

        // Tutup Zoom Sisir biasa.
        SetActiveSafe(sisirZoom, false);

        // Tampilkan Zoom Sisir_Rambut.
        SetActiveSafe(sisirRambutZoom, true);

        Debug.Log("Tampilan Sisir_Rambut_Zoom muncul.");

        // Memutar jumpscare sound 2 khusus sisir.
        if (jumpscareSource2 != null && jumpscareSound2 != null)
        {
            jumpscareSource2.PlayOneShot(jumpscareSound2);
        }

        yield return new WaitForSeconds(1f);

        // Jeda setelah pergantian tampilan sebelum dialog.
        yield return new WaitForSeconds(1f);

        yield return StartDialogue(
            "Kenapa tiba-tiba ada rambut?"
        );

        interactionBusy = false;
        EndInteraction();

        SetArrowBack(true);
    }


    // =========================================
    // SENJATA
    // =========================================

    public void ClickSenjata()
    {
        if (IsInteractionBlocked())
            return;

        bool firstClick = !senjataClickedOnce;

        if (firstClick)
        {
            senjataClickedOnce = true;
            NiskalaProgress.senjataClickedOnce = true;

            interactionBusy = true;
            BeginInteraction("Senjata");

            SetArrowBack(false);

            StartCoroutine(PlaySenjataSound());
        }
    }

    private IEnumerator PlaySenjataSound()
    {
        if (interactionSource != null && soldierFootstepsSound != null)
        {
            interactionSource.PlayOneShot(soldierFootstepsSound);

            yield return new WaitForSeconds(soldierFootstepsSound.length);
        }

        interactionBusy = false;
        EndInteraction();
    }

    // =========================================
    // ZOOM DAN ARROW BACK
    // =========================================

    private void OpenZoom(
        GameObject originalObject,
        GameObject zoomObject)
    {
        if (originalObject == null || zoomObject == null)
        {
            Debug.LogError(
                "Objek asli atau objek zoom belum dihubungkan."
            );
            return;
        }

        originalObject.SetActive(false);
        zoomObject.SetActive(true);

        zoomOpen = true;

        // ArrowBack baru ditampilkan setelah event selesai.
        SetArrowBack(false);

        Debug.Log("Zoom dibuka: " + zoomObject.name);
    }

    public void ClickArrowBack()
    {
        if (interactionBusy)
            return;

        // Prioritaskan penutupan zoom dari inventory.
        if (artifactZoomController != null &&
            artifactZoomController.TryCloseArtifactZoom())
        {
            return;
        }

        if (!zoomOpen)
            return;

        CloseAllZoom();

        // Tidak memanggil EndInteraction di sini karena
        // zoom kedua dan Senjata tidak memulai interaction lock.
        Debug.Log("Zoom RuangTamu ditutup.");
    }

    private void CloseAllZoom()
    {
        // Lukisan
        if (lukisanZoom != null && lukisanZoom.activeSelf)
        {
            lukisanZoom.SetActive(false);
            SetActiveSafe(lukisan, true);
        }

        // Perhiasan
        if (perhiasanZoom != null && perhiasanZoom.activeSelf)
        {
            perhiasanZoom.SetActive(false);
            SetActiveSafe(perhiasan, true);
        }

        // Sisir
        if (sisirZoom != null)
            sisirZoom.SetActive(false);

        if (sisirRambutZoom != null)
            sisirRambutZoom.SetActive(false);

        // Aktifkan kembali objek Sisir asli.
        if (sisir != null)
            sisir.SetActive(true);

        // Matikan seluruh dimmer zoom RuangTamu.
        SetActiveSafe(lukisanDimmer, false);
        SetActiveSafe(perhiasanDimmer, false);
        SetActiveSafe(sisirDimmer, false);

        zoomOpen = false;
        SetArrowBack(false);
    }

    // =========================================
    // DIALOG
    // =========================================

    private IEnumerator StartDialogue(string line)
    {
        if (dialogueSystem == null)
        {
            Debug.LogError("DialogueSystem belum dihubungkan.");
            yield break;
        }

        bool started = dialogueSystem.StartDialogue(
            "Arka",
            line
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
    }

    private void BeginInteraction(string interactionName)
    {
        GameEvents.RaiseInteractionStarted(interactionName);
    }

    private void EndInteraction()
    {
        GameEvents.RaiseInteractionFinished();
    }

    public bool IsInteractionBlocked()
    {
        // Blokir interaksi saat Zoom artefak terbuka.
        if (artifactZoomController != null &&
            artifactZoomController.IsArtifactZoomOpen)
        {
            return true;
        }

        if (interactionBusy || zoomOpen)
            return true;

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
