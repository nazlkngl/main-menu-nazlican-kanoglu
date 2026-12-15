using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

public class SettingsPanel : MonoBehaviour
{
    public Slider volume;
    public Toggle music;
    public TMP_Dropdown quality;
    public AudioSource musicSource;
    public GameObject settingsPage, controlsPage;

    GameObject previous;
    CanvasGroup group;
    Tween tween;

    public void Apply()
    {
        AudioListener.volume = PlayerPrefs.GetFloat("volume", 1f);
        musicSource.mute = PlayerPrefs.GetInt("music", 1) == 0;
        QualitySettings.SetQualityLevel(PlayerPrefs.GetInt("quality", QualitySettings.GetQualityLevel()));
    }

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
        if (group == null) group = gameObject.AddComponent<CanvasGroup>();

        quality.ClearOptions();
        quality.AddOptions(new System.Collections.Generic.List<string>(QualitySettings.names));
        volume.SetValueWithoutNotify(PlayerPrefs.GetFloat("volume", 1f));
        music.SetIsOnWithoutNotify(PlayerPrefs.GetInt("music", 1) == 1);
        quality.SetValueWithoutNotify(PlayerPrefs.GetInt("quality", QualitySettings.GetQualityLevel()));
        volume.onValueChanged.AddListener(v => { PlayerPrefs.SetFloat("volume", v); Apply(); });
        music.onValueChanged.AddListener(on => { PlayerPrefs.SetInt("music", on ? 1 : 0); Apply(); });
        quality.onValueChanged.AddListener(i => { PlayerPrefs.SetInt("quality", i); Apply(); });
    }

    void OnEnable()
    {
        previous = EventSystem.current.currentSelectedGameObject;
        ShowSettings();
        PlayOpen();
    }

    void OnDisable()
    {
        tween?.Kill();
        PlayerPrefs.Save();
        if (EventSystem.current != null && !EventSystem.current.alreadySelecting)
            EventSystem.current.SetSelectedGameObject(previous);
    }

    void PlayOpen()
    {
        tween?.Kill();
        group.interactable = true;
        group.alpha = 0f;
        transform.localScale = Vector3.one * 0.85f;
        tween = DOTween.Sequence()
            .Append(group.DOFade(1f, 0.3f))
            .Join(transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack))
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    public void Close()
    {
        if (!gameObject.activeSelf) return;
        tween?.Kill();
        group.interactable = false;
        tween = DOTween.Sequence()
            .Append(group.DOFade(0f, 0.15f))
            .Join(transform.DOScale(0.9f, 0.15f).SetEase(Ease.InQuad))
            .SetUpdate(true)
            .OnComplete(() => gameObject.SetActive(false))
            .SetLink(gameObject);
    }

    public void ShowSettings() { settingsPage.SetActive(true); controlsPage.SetActive(false); }
    public void ShowControls() { settingsPage.SetActive(false); controlsPage.SetActive(true); }
}