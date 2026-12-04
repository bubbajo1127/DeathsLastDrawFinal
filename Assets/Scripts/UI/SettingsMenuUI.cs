using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenuUI : MonoBehaviour
{
    private const string VolumeKey = "MasterVolume";
    private const string FullscreenKey = "Fullscreen";

    [Header("UI References")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Text volumeText;
    [SerializeField] private Toggle fullscreenToggle;

    public bool IsOpen => settingsPanel.activeSelf;

    private void Awake()
    {
        settingsPanel.SetActive(false);

        float volume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 1f));
        bool fullscreen = PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;

        AudioListener.volume = volume;

        if (PlayerPrefs.HasKey(FullscreenKey))
            Screen.fullScreen = fullscreen;

        volumeSlider.SetValueWithoutNotify(volume);
        fullscreenToggle.SetIsOnWithoutNotify(fullscreen);

        UpdateVolumeText(volume);

        volumeSlider.onValueChanged.AddListener(SetMasterVolume);
        fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
    }

    public void Open()
    {
        settingsPanel.SetActive(true);
    }

    public void Close()
    {
        settingsPanel.SetActive(false);

        PlayerPrefs.Save();
    }

    public void SetMasterVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);

        AudioListener.volume = volume;

        PlayerPrefs.SetFloat(VolumeKey, volume);

        UpdateVolumeText(volume);
    }

    public void SetFullscreen(bool fullscreen)
    {
        Screen.fullScreen = fullscreen;

        PlayerPrefs.SetInt(FullscreenKey, fullscreen ? 1 : 0);
    }

    private void UpdateVolumeText(float volume)
    {
        if (volumeText != null)
            volumeText.text = $"{Mathf.RoundToInt(volume * 100f)}%";
    }

    private void OnDestroy()
    {
        if (volumeSlider != null)
            volumeSlider.onValueChanged.RemoveListener(SetMasterVolume);

        if (fullscreenToggle != null)
            fullscreenToggle.onValueChanged.RemoveListener(SetFullscreen);
    }
}