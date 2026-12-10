using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SettingsPanel : MonoBehaviour
{
    public Slider volume;
    public Toggle music;
    public TMP_Dropdown quality;
    public AudioSource musicSource;
    public GameObject settingsPage, controlsPage;

    GameObject previous;

    public void Apply()
    {
        AudioListener.volume = PlayerPrefs.GetFloat("volume", 1f);
        musicSource.mute = PlayerPrefs.GetInt("music", 1) == 0;
        QualitySettings.SetQualityLevel(PlayerPrefs.GetInt("quality", QualitySettings.GetQualityLevel()));
    }

    void Awake()
    {
        quality.ClearOptions();
        quality.AddOptions(new System.Collections.Generic.List<string>(QualitySettings.names));
        volume.SetValueWithoutNotify(PlayerPrefs.GetFloat("volume", 1f));
        music.SetIsOnWithoutNotify(PlayerPrefs.GetInt("music", 1) == 1);
        quality.SetValueWithoutNotify(PlayerPrefs.GetInt("quality", QualitySettings.GetQualityLevel()));
        volume.onValueChanged.AddListener(v => { PlayerPrefs.SetFloat("volume", v); Apply(); });
        music.onValueChanged.AddListener(on => { PlayerPrefs.SetInt("music", on ? 1 : 0); Apply(); });
        quality.onValueChanged.AddListener(i => { PlayerPrefs.SetInt("quality", i); Apply(); });
    }

    void OnEnable() { previous = EventSystem.current.currentSelectedGameObject; ShowSettings(); }

    void OnDisable()
    {
        PlayerPrefs.Save();
        if (EventSystem.current != null && !EventSystem.current.alreadySelecting)
            EventSystem.current.SetSelectedGameObject(previous);
    }

    public void ShowSettings() { settingsPage.SetActive(true); controlsPage.SetActive(false); }
    public void ShowControls() { settingsPage.SetActive(false); controlsPage.SetActive(true); }
}
