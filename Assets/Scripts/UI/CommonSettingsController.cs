
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CommonSettingsController : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Text volumePercentage;

    [Header("Brightness Settings")]
    [SerializeField] private Slider brightnessSlider;
    [SerializeField] private TMP_Text brightnessPercentage;

    private void Start()
    {
        // Ambil nilai Volume yang tersimpan.
        float savedVolume = PlayerPrefs.GetFloat(
            "GameVolume",
            100f
        );

        // Ambil nilai Brightness yang tersimpan.
        float savedBrightness = PlayerPrefs.GetFloat(
            "GameBrightness",
            100f
        );

        // =========================================
        // VOLUME
        // =========================================

        if (volumeSlider != null)
        {
            volumeSlider.minValue = 0;
            volumeSlider.maxValue = 100;
            volumeSlider.wholeNumbers = true;

            // Atur posisi slider tanpa memanggil event.
            volumeSlider.SetValueWithoutNotify(
                savedVolume
            );

            // Terapkan nilai Volume.
            SetVolume(savedVolume);

            // Hubungkan event perubahan slider.
            volumeSlider.onValueChanged.AddListener(
                SetVolume
            );
        }

        // =========================================
        // BRIGHTNESS
        // =========================================

        if (brightnessSlider != null)
        {
            brightnessSlider.minValue = 0;
            brightnessSlider.maxValue = 100;
            brightnessSlider.wholeNumbers = true;

            // Atur posisi slider tanpa memanggil event.
            brightnessSlider.SetValueWithoutNotify(
                savedBrightness
            );

            // Terapkan nilai Brightness.
            SetBrightness(savedBrightness);

            // Hubungkan event perubahan slider.
            brightnessSlider.onValueChanged.AddListener(
                SetBrightness
            );
        }
    }

    // =========================================
    // VOLUME
    // =========================================

    private void SetVolume(float value)
    {
        // Terapkan Volume.
        AudioListener.volume = value / 100f;

        // Perbarui persentase.
        if (volumePercentage != null)
        {
            volumePercentage.text =
                Mathf.RoundToInt(value) + "%";
        }

        // Simpan nilai Volume.
        PlayerPrefs.SetFloat("GameVolume", value);
        PlayerPrefs.Save();
    }

    // =========================================
    // BRIGHTNESS
    // =========================================

    private void SetBrightness(float value)
    {
        // Terapkan kecerahan global.
        if (GlobalBrightnessController.Instance != null)
        {
            GlobalBrightnessController.Instance.ApplyBrightness(
                value
            );
        }
        else
        {
            Debug.LogWarning(
                "GlobalBrightnessController belum ditemukan."
            );
        }

        // Perbarui persentase.
        if (brightnessPercentage != null)
        {
            brightnessPercentage.text =
                Mathf.RoundToInt(value) + "%";
        }

        // Simpan nilai kecerahan.
        PlayerPrefs.SetFloat("GameBrightness", value);
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        // Lepaskan listener ketika object dihancurkan.
        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.RemoveListener(
                SetVolume
            );
        }

        if (brightnessSlider != null)
        {
            brightnessSlider.onValueChanged.RemoveListener(
                SetBrightness
            );
        }
    }
}
