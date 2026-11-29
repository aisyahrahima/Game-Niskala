using System.Collections;
using UnityEngine;

public class EndingMelancholicBGM : MonoBehaviour
{
    public static EndingMelancholicBGM Instance { get; private set; }

    [Header("Ending Audio")]
    private AudioSource audioSource;

    [Header("Audio Fade")]
    [SerializeField] private AudioFadeController audioFadeController;
    [SerializeField] private float fadeOutDestroyDelay = 1.5f;

    private bool isStopping;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        audioSource = GetComponentInChildren<AudioSource>(true);

        DontDestroyOnLoad(gameObject);
    }

    public void PlayBGM()
    {
        Debug.Log("PlayBGM DIPANGGIL!");

        if (audioSource == null)
        {
            Debug.LogError("AudioSource TIDAK DITEMUKAN!");
            return;
        }

        audioSource.loop = true;

        if (audioFadeController != null)
        {
            audioFadeController.FadeIn();
        }
        else
        {
            audioSource.Play();

            Debug.LogWarning(
                "AudioFadeController BGM Ending belum dihubungkan!"
            );
        }

        Debug.Log("Status BGM: " + audioSource.isPlaying);
    }

    public void StopBGM()
    {
        Debug.Log("STOP BGM DIPANGGIL!");

        if (isStopping)
            return;

        isStopping = true;

        if (audioSource != null)
        {
            if (audioFadeController != null &&
                audioSource.isPlaying)
            {
                audioFadeController.FadeOut();

                StartCoroutine(DestroyAfterFade());
            }
            else
            {
                audioSource.Stop();

                DestroyEndingBGM();
            }
        }
        else
        {
            DestroyEndingBGM();
        }
    }

    private IEnumerator DestroyAfterFade()
    {
        yield return new WaitForSecondsRealtime(
            fadeOutDestroyDelay
        );

        DestroyEndingBGM();
    }

    private void DestroyEndingBGM()
    {
        if (Instance == this)
            Instance = null;

        Destroy(gameObject);
    }
}