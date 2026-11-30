
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ExteriorController : MonoBehaviour
{
    [Header("Dialog")]
    [SerializeField] private DialogueSystem dialogueSystem;

    [Header("Tombol Masuk Bangunan")]
    [SerializeField] private Button enterButton;
    [SerializeField] private GameObject pintuOpened;

    [Header("Pengaturan Scene")]
    [SerializeField] private string nextSceneName = "RuangTamu";
    [SerializeField] private float dialogueStartDelay = 2f;

    [Header("Audio Ambience")]
    [SerializeField] private AudioSource ambienceMalamSource;
    [SerializeField] private AudioSource ambienceGledekSource;

    [Header("Fade Ambience Malam")]
    [SerializeField] private AudioFadeController ambienceMalamFade;

    [Header("Audio Interaksi")]
    [SerializeField] private AudioSource interactionSource;
    [SerializeField] private AudioClip doorOpenSound;

    [Header("UI Objektif")]
    [SerializeField] private GameObject objektifMasuk;
    [SerializeField] private TMPro.TMP_Text teksObjektif;
    [SerializeField] private CanvasGroup objektifCanvasGroup;

    [Header("Animasi Objektif")]
    [SerializeField] private float objektifTotalDuration = 2f;
    [SerializeField] private float objektifFadeDuration = 0.3f;

    private bool dialogueFinished;
    private bool isTransitioning;

    private void Awake()
    {
        if (enterButton != null)
        {
            enterButton.gameObject.SetActive(false);
            enterButton.onClick.AddListener(EnterBuilding);
        }

        if (pintuOpened != null)
        {
            pintuOpened.SetActive(false);
        }
    }

    private void Start()
    {
        if (dialogueSystem == null)
        {
            Debug.LogError(
                "DialogueSystem belum dihubungkan pada ExteriorController."
            );
            return;
        }

        if (enterButton == null)
        {
            Debug.LogError(
                "EnterButton belum dihubungkan pada ExteriorController."
            );
            return;
        }

        // Memulai ambience malam dengan fade-in.
        if (ambienceMalamSource != null)
        {
            ambienceMalamSource.loop = true;

            if (ambienceMalamFade != null)
            {
                ambienceMalamFade.FadeIn();
            }
            else
            {
                ambienceMalamSource.Play();

                Debug.LogWarning(
                    "AudioFadeController Ambience Malam belum dihubungkan."
                );
            }
        }

        // Memulai ambience gledek.
        if (ambienceGledekSource != null)
        {
            ambienceGledekSource.loop = true;
            ambienceGledekSource.Play();
        }

        StartCoroutine(ExteriorSequence());
    }

    private IEnumerator ExteriorSequence()
    {
        // Jeda sebelum dialog pembuka Exterior.
        yield return new WaitForSeconds(dialogueStartDelay);

        Debug.Log("Dialog pembuka Exterior dimulai.");

        bool started = dialogueSystem.StartDialogue(
            "Arka",
            "Jadi... ini bangunannya.",
            "Dari luar saja sudah kelihatan sangat tua.",
            "Katanya tempat ini sudah lama kosong.",
            "Tapi masih banyak cerita aneh yang beredar tentang tempat ini.",
            "Kalau memang ada sesuatu di dalam, aku harus tahu apa itu.",
            "Hujannya juga semakin deras. Aku harus cepat-cepat masuk."
        );

        if (!started)
        {
            Debug.LogError(
                "Dialog pembuka Exterior gagal dimulai."
            );
            yield break;
        }

        // Menunggu sampai seluruh dialog selesai.
        while (dialogueSystem.IsDialogueActive)
        {
            yield return null;
        }

        dialogueFinished = true;

        // Tampilkan objektif setelah dialog Exterior selesai.
        ShowObjektif("MASUK KE DALAM BANGUNAN");

        // Tampilkan tombol masuk setelah dialog selesai.
        enterButton.gameObject.SetActive(true);

        Debug.Log("Dialog Exterior selesai. EnterButton ditampilkan.");
    }

    private void ShowObjektif(string message)
    {
        if (objektifMasuk == null ||
            teksObjektif == null ||
            objektifCanvasGroup == null)
        {
            Debug.LogWarning(
                "Referensi UI Objektif Exterior belum lengkap."
            );

            return;
        }

        // Mengatur teks objektif.
        teksObjektif.text = message;

        // Memastikan panel aktif.
        objektifMasuk.SetActive(true);

        // Memulai dari transparan.
        objektifCanvasGroup.alpha = 0f;

        // Memulai animasi objektif.
        StartCoroutine(ObjektifFadeSequence());
    }

    private IEnumerator ObjektifFadeSequence()
    {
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

        // Nonaktifkan panel setelah animasi selesai.
        objektifMasuk.SetActive(false);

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

    public void EnterBuilding()
    {
        if (!dialogueFinished || isTransitioning)
            return;

        isTransitioning = true;

        // Nonaktifkan EnterButton.
        if (enterButton != null)
        {
            enterButton.gameObject.SetActive(false);
        }

        // Tampilkan pintu yang terbuka.
        if (pintuOpened != null)
        {
            pintuOpened.SetActive(true);
        }

        StartCoroutine(EnterBuildingSequence());
    }

    private IEnumerator EnterBuildingSequence()
    {
        // Memulai fade-out ambience malam.
        if (ambienceMalamSource != null)
        {
            if (ambienceMalamFade != null)
            {
                ambienceMalamFade.FadeOut();
            }
            else
            {
                ambienceMalamSource.Stop();
            }
        }

        // Hentikan ambience gledek seperti sebelumnya.
        if (ambienceGledekSource != null)
            ambienceGledekSource.Stop();

        // Putar suara pintu langsung tanpa menunggu fade-out.
        float doorSoundDuration = 0f;

        if (interactionSource != null && doorOpenSound != null)
        {
            interactionSource.PlayOneShot(doorOpenSound);

            doorSoundDuration = doorOpenSound.length;
        }

        // Tunggu sampai fade-out ambience dan suara pintu selesai.
        float waitDuration = Mathf.Max(
            1.5f,
            doorSoundDuration
        );

        yield return new WaitForSecondsRealtime(waitDuration);

        // Pindah ke scene RuangTamu.
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.LoadScene(nextSceneName);
        }
        else
        {
            isTransitioning = false;

            Debug.LogError(
                "SceneTransitionManager tidak ditemukan."
            );
        }
    }

    private void OnDestroy()
    {
        if (enterButton != null)
            enterButton.onClick.RemoveListener(EnterBuilding);

        // Memastikan ambience berhenti saat scene dihancurkan.
        if (ambienceMalamSource != null)
            ambienceMalamSource.Stop();

        if (ambienceGledekSource != null)
            ambienceGledekSource.Stop();
    }
}
