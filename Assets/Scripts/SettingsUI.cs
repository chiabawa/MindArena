using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class SettingsUI : MonoBehaviour
{
    [Header("Volume")]
    public Slider volumeSlider;
    public TextMeshProUGUI volumeValueText;

    [Header("Resolution")]
    public TMP_Dropdown resolutionDropdown;

    [Header("Quality")]
    public TMP_Dropdown qualityDropdown;

    [Header("Fullscreen")]
    public Toggle fullscreenToggle; // Keep for inspector wiring, but we use PillToggle at runtime

    [Header("Buttons")]
    public Button applyButton;
    public Button backButton;

    // Filtered resolution list
    private List<Resolution> filteredResolutions = new List<Resolution>();
    private int selectedResolutionIndex;
    private int selectedQualityIndex;
    private bool selectedFullscreen;
    private PillToggle pillToggle;

    // Allowed 16:9 resolutions
    private static readonly int[][] ALLOWED_RES = new int[][] {
        new[]{1280, 720}, new[]{1366, 768}, new[]{1600, 900},
        new[]{1920, 1080}, new[]{2560, 1440}, new[]{3840, 2160}
    };

    private void Start()
    {
        SetupVolume();
        SetupResolution();
        SetupQuality();
        SetupFullscreen();

        if (applyButton)
            applyButton.onClick.AddListener(ApplySettings);
        if (backButton)
            backButton.onClick.AddListener(GoBack);
    }

    private void GoBack()
    {
        var menuUI = GetComponentInParent<MainMenuUI>();
        if (menuUI == null)
        {
            // Settings panel is a sibling, not child — find in parent
            var parent = transform.parent;
            if (parent != null) menuUI = parent.GetComponent<MainMenuUI>();
        }
        if (menuUI) menuUI.ShowMain();
    }

    // ═══ VOLUME ═══
    private void SetupVolume()
    {
        float saved = PlayerPrefs.GetFloat("MasterVolume", 1f);
        AudioListener.volume = saved;
        if (volumeSlider)
        {
            volumeSlider.value = saved;
            volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        }
        UpdateVolumeText(saved);
    }

    private void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("MasterVolume", value);
        UpdateVolumeText(value);
    }

    private void UpdateVolumeText(float value)
    {
        if (volumeValueText)
            volumeValueText.text = Mathf.RoundToInt(value * 100) + "%";
    }

    // ═══ RESOLUTION (filtered 16:9 only) ═══
    private void SetupResolution()
    {
        if (!resolutionDropdown) return;

        filteredResolutions.Clear();
        var allRes = Screen.resolutions;

        // For each allowed resolution, find the highest refresh rate match
        foreach (var allowed in ALLOWED_RES)
        {
            Resolution best = default;
            bool found = false;
            foreach (var r in allRes)
            {
                if (r.width == allowed[0] && r.height == allowed[1])
                {
                    if (!found || r.refreshRateRatio.value > best.refreshRateRatio.value)
                    {
                        best = r;
                        found = true;
                    }
                }
            }
            if (found) filteredResolutions.Add(best);
        }

        // Fallback: if no 16:9 resolutions matched, add current resolution
        if (filteredResolutions.Count == 0)
        {
            filteredResolutions.Add(Screen.currentResolution);
        }

        resolutionDropdown.ClearOptions();
        var options = new List<string>();
        int currentIdx = 0;
        for (int i = 0; i < filteredResolutions.Count; i++)
        {
            var r = filteredResolutions[i];
            options.Add(r.width + " x " + r.height);
            if (r.width == Screen.currentResolution.width && r.height == Screen.currentResolution.height)
                currentIdx = i;
        }
        resolutionDropdown.AddOptions(options);

        int saved = PlayerPrefs.GetInt("Resolution", currentIdx);
        if (saved >= filteredResolutions.Count) saved = currentIdx;
        resolutionDropdown.value = saved;
        selectedResolutionIndex = saved;
        resolutionDropdown.onValueChanged.AddListener(i => selectedResolutionIndex = i);
    }

    // ═══ QUALITY (6 standard presets mapped to runtime settings) ═══
    private static readonly string[] QUALITY_NAMES = {
        "Very Low", "Low", "Medium", "High", "Very High", "Ultra"
    };

    private void SetupQuality()
    {
        if (!qualityDropdown) return;
        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new List<string>(QUALITY_NAMES));

        int saved = PlayerPrefs.GetInt("Quality", 3); // Default to "High"
        if (saved >= QUALITY_NAMES.Length) saved = 3;
        qualityDropdown.value = saved;
        selectedQualityIndex = saved;
        qualityDropdown.onValueChanged.AddListener(i => selectedQualityIndex = i);
    }

    private void ApplyQualityPreset(int index)
    {
        // Map 6 presets to actual settings
        // Use the higher of the 2 project levels (index 1 = "PC") as baseline
        int projectLevel = Mathf.Min(index / 3, QualitySettings.names.Length - 1);
        QualitySettings.SetQualityLevel(projectLevel);

        switch (index)
        {
            case 0: // Very Low
                QualitySettings.shadows = ShadowQuality.Disable;
                QualitySettings.shadowDistance = 0;
                QualitySettings.antiAliasing = 0;
                QualitySettings.globalTextureMipmapLimit = 2;
                break;
            case 1: // Low
                QualitySettings.shadows = ShadowQuality.HardOnly;
                QualitySettings.shadowDistance = 20;
                QualitySettings.antiAliasing = 0;
                QualitySettings.globalTextureMipmapLimit = 1;
                break;
            case 2: // Medium
                QualitySettings.shadows = ShadowQuality.All;
                QualitySettings.shadowDistance = 40;
                QualitySettings.antiAliasing = 2;
                QualitySettings.globalTextureMipmapLimit = 1;
                break;
            case 3: // High
                QualitySettings.shadows = ShadowQuality.All;
                QualitySettings.shadowDistance = 70;
                QualitySettings.antiAliasing = 2;
                QualitySettings.globalTextureMipmapLimit = 0;
                break;
            case 4: // Very High
                QualitySettings.shadows = ShadowQuality.All;
                QualitySettings.shadowDistance = 100;
                QualitySettings.antiAliasing = 4;
                QualitySettings.globalTextureMipmapLimit = 0;
                break;
            case 5: // Ultra
                QualitySettings.shadows = ShadowQuality.All;
                QualitySettings.shadowDistance = 150;
                QualitySettings.antiAliasing = 8;
                QualitySettings.globalTextureMipmapLimit = 0;
                break;
        }
    }

    // ═══ FULLSCREEN ═══
    private void SetupFullscreen()
    {
        bool saved = PlayerPrefs.GetInt("Fullscreen", Screen.fullScreen ? 1 : 0) == 1;
        selectedFullscreen = saved;

        // Try PillToggle first
        pillToggle = GetComponentInChildren<PillToggle>(true);
        if (pillToggle != null)
        {
            pillToggle.SetImmediate(saved);
            pillToggle.onValueChanged += v => selectedFullscreen = v;
            return;
        }

        // Fallback to standard Toggle
        if (fullscreenToggle != null)
        {
            fullscreenToggle.isOn = saved;
            fullscreenToggle.onValueChanged.AddListener(v => selectedFullscreen = v);
        }
    }

    // ═══ APPLY ═══
    private void ApplySettings()
    {
        // Resolution
        if (filteredResolutions.Count > 0 && selectedResolutionIndex < filteredResolutions.Count)
        {
            var res = filteredResolutions[selectedResolutionIndex];
            Screen.SetResolution(res.width, res.height, selectedFullscreen);
            PlayerPrefs.SetInt("Resolution", selectedResolutionIndex);
        }

        // Quality
        ApplyQualityPreset(selectedQualityIndex);
        PlayerPrefs.SetInt("Quality", selectedQualityIndex);

        // Fullscreen
        Screen.fullScreen = selectedFullscreen;
        PlayerPrefs.SetInt("Fullscreen", selectedFullscreen ? 1 : 0);

        PlayerPrefs.Save();
    }
}
