
using UnityEngine;
using System.Collections;

public class MayangHideSpot : MonoBehaviour
{
    [Header("Tampilan Tempat Persembunyian")]
    [SerializeField] private GameObject safeView;
    [SerializeField] private GameObject dangerView;

    [Header("Waktu Kemunculan Bahaya")]
    [SerializeField] private float warningStartTime = 7f;

    [Header("Fade Tampilan Bahaya")]
    [SerializeField] private CanvasGroup dangerCanvasGroup;
    [SerializeField] private float fadeDuration = 0.5f;

    [Header("Pre-Chase Interaction Blocker")]
    [SerializeField] private GameObject preChaseInteractionBlocker;

    private bool isHiding;
    private bool currentDangerState;
    private Coroutine transitionCoroutine;

    public bool IsHiding => isHiding;

    public static bool IsPreChaseHideViewActive()
    {
        // Kondisi ini hanya berlaku sebelum pengejaran.
        if (NiskalaProgress.chaseStarted)
            return false;

        MayangHideSpot[] hideSpots =
            FindObjectsByType<MayangHideSpot>(
                FindObjectsSortMode.None
            );

        foreach (MayangHideSpot spot in hideSpots)
        {
            if (spot == null || !spot.isHiding)
                continue;

            return true;
        }

        return false;
    }

    public bool CanInteractNow()
    {
        // Blokir jika dialog sedang berlangsung.
        if (DialogueSystem.Instance != null &&
            DialogueSystem.Instance.IsDialogueActive)
        {
            return false;
        }

        // Blokir jika event interaksi bernama sedang berlangsung.
        if (!string.IsNullOrEmpty(GameEvents.ActiveInteractionName))
        {
            return false;
        }

        // Blokir jika RoomController sedang menjalankan interaksi.
        RoomController[] roomControllers =
            FindObjectsByType<RoomController>(
                FindObjectsSortMode.None
            );

        foreach (RoomController controller in roomControllers)
        {
            if (controller != null && controller.IsBusy)
                return false;
        }

        // Blokir jika ada interaksi ruangan lain yang masih aktif.
        MonoBehaviour[] activeScripts =
            FindObjectsByType<MonoBehaviour>(
                FindObjectsSortMode.None
            );

        foreach (MonoBehaviour script in activeScripts)
        {
            if (script == null || script == this)
                continue;

            if (script is IInteractionBlocker blocker &&
                blocker.IsInteractionBlocked())
            {
                return false;
            }
        }

        return true;
    }

    private void Update()
    {
        if (!isHiding || MayangChaseManager.Instance == null)
            return;

        bool shouldShowDanger = ShouldShowDangerView();

        if (currentDangerState != shouldShowDanger)
        {
            currentDangerState = shouldShowDanger;

            if (transitionCoroutine != null)
                StopCoroutine(transitionCoroutine);

            transitionCoroutine =
                StartCoroutine(ChangeDangerView(shouldShowDanger));
        }
    }

    public void EnterHideSpot()
    {
        if (!CanInteractNow())
        {
            Debug.Log(
                "Tempat persembunyian tidak dapat digunakan karena interaksi lain sedang berlangsung."
            );
            return;
        }

        if (isHiding)
            return;

        MayangChaseManager manager = MayangChaseManager.Instance;

        isHiding = true;

        if (!NiskalaProgress.chaseStarted &&
            preChaseInteractionBlocker != null)
        {
            preChaseInteractionBlocker.SetActive(true);
        }

        // Beri tahu MayangChaseManager hanya jika pengejaran aktif.
        if (manager != null && manager.IsChaseRunning)
        {
            manager.SetPlayerHiding(true);
        }

        // Aktifkan tampilan aman.
        if (safeView != null)
            safeView.SetActive(true);

        // Tampilan bahaya selalu nonaktif saat pertama masuk.
        if (dangerView != null)
            dangerView.SetActive(false);

        if (dangerCanvasGroup != null)
            dangerCanvasGroup.alpha = 0f;

        currentDangerState = false;

        Debug.Log(
            manager != null && manager.IsChaseRunning
                ? "Arka mulai bersembunyi saat pengejaran."
                : "Arka mencoba tempat persembunyian sebelum pengejaran."
        );

        // Jika pengejaran sudah aktif dan pemain masuk
        // ketika peringatan atau bahaya berlangsung,
        // periksa kembali tampilan yang harus muncul.
        if (manager != null &&
            manager.IsChaseRunning &&
            ShouldShowDangerView())
        {
            currentDangerState = true;

            transitionCoroutine =
                StartCoroutine(ChangeDangerView(true));
        }
    }

    public void ExitHideSpot()
    {
        if (!isHiding)
            return;

        isHiding = false;

        if (preChaseInteractionBlocker != null)
        {
            preChaseInteractionBlocker.SetActive(false);
        }

        MayangChaseManager manager = MayangChaseManager.Instance;

        // Perbarui status persembunyian hanya jika pengejaran aktif.
        if (manager != null && manager.IsChaseRunning)
        {
            manager.SetPlayerHiding(false);
        }

        currentDangerState = false;

        if (transitionCoroutine != null)
        {
            StopCoroutine(transitionCoroutine);
            transitionCoroutine = null;
        }

        if (safeView != null)
            safeView.SetActive(false);

        if (dangerView != null)
            dangerView.SetActive(false);

        if (dangerCanvasGroup != null)
            dangerCanvasGroup.alpha = 0f;

        Debug.Log("Arka keluar dari tempat persembunyian.");
    }

    private bool ShouldShowDangerView()
    {
        MayangChaseManager manager = MayangChaseManager.Instance;

        if (manager == null || !manager.IsChaseRunning)
            return false;

        // Peringatan dimulai saat tersisa 3 detik
        // dari fase aman.
        bool warningStarted =
            manager.PhaseTimeRemaining <=
            (manager.SafeDuration - warningStartTime);

        return manager.IsDangerPhase || warningStarted;
    }

    private IEnumerator ChangeDangerView(bool showDanger)
    {
        if (dangerView == null || dangerCanvasGroup == null)
        {
            transitionCoroutine = null;
            yield break;
        }

        if (showDanger)
        {
            // Aktifkan tampilan bahaya sebelum Fade In.
            dangerView.SetActive(true);
        }

        float startAlpha = dangerCanvasGroup.alpha;
        float targetAlpha = showDanger ? 1f : 0f;

        float duration = Mathf.Max(0.01f, fadeDuration);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            dangerCanvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                Mathf.Clamp01(elapsed / duration)
            );

            yield return null;
        }

        dangerCanvasGroup.alpha = targetAlpha;

        // Setelah Fade Out selesai, nonaktifkan tampilan bahaya.
        if (!showDanger)
            dangerView.SetActive(false);

        transitionCoroutine = null;
    }
}
