
using UnityEngine;
using UnityEngine.UI;

public class GlobalBrightnessController : MonoBehaviour
{
    public static GlobalBrightnessController Instance { get; private set; }

    [Header("Brightness Settings")]
    [SerializeField] private float maximumDarkness = 0.8f;

    private Image brightnessImage;

    private void Awake()
    {
        // Hindari duplikasi controller.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Pertahankan controller selama pergantian scene.
        DontDestroyOnLoad(gameObject);

        // Buat overlay kecerahan.
        CreateBrightnessOverlay();

        // Terapkan nilai kecerahan yang tersimpan.
        float savedBrightness = PlayerPrefs.GetFloat(
            "GameBrightness",
            100f
        );

        ApplyBrightness(savedBrightness);
    }

    private void CreateBrightnessOverlay()
    {
        // Buat Canvas untuk overlay global.
        GameObject canvasObject = new GameObject(
            "GlobalBrightnessCanvas"
        );

        canvasObject.transform.SetParent(transform);

        Canvas canvas = canvasObject.AddComponent<Canvas>();

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = 32767;

        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();

        // Buat objek Image.
        GameObject imageObject = new GameObject(
            "BrightnessOverlay"
        );

        imageObject.transform.SetParent(
            canvasObject.transform,
            false
        );

        brightnessImage = imageObject.AddComponent<Image>();

        // Overlay memenuhi seluruh layar.
        RectTransform rectTransform =
            brightnessImage.rectTransform;

        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
        rectTransform.localScale = Vector3.one;

        // Overlay tidak menghalangi interaksi UI.
        brightnessImage.raycastTarget = false;

        // Warna overlay hitam.
        brightnessImage.color = new Color(
            0f,
            0f,
            0f,
            0f
        );
    }

    public void ApplyBrightness(float value)
    {
        if (brightnessImage == null)
            return;

        // Batasi nilai antara 0-100.
        value = Mathf.Clamp(value, 0f, 100f);

        // Kecerahan 100% = overlay transparan.
        // Kecerahan 0% = overlay hitam dengan
        // transparansi maksimal yang ditentukan.
        float alpha = (1f - value / 100f) *
                      maximumDarkness;

        brightnessImage.color = new Color(
            0f,
            0f,
            0f,
            alpha
        );
    }
}
