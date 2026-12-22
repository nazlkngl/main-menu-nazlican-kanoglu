using UnityEngine;
using DG.Tweening;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel, gameOverPanel;
    public SettingsPanel settings;

    CanvasGroup group;
    Tween tween;
    bool closing;

    void Awake()
    {
        group = pausePanel.GetComponent<CanvasGroup>();
        if (group == null) group = pausePanel.AddComponent<CanvasGroup>();
    }

    void Start() { Time.timeScale = 1f; settings.Apply(); }

    void Update()
    {
        var k = Keyboard.current;
        if (k == null || !k.escapeKey.wasPressedThisFrame || gameOverPanel.activeSelf) return;
        if (settings.gameObject.activeSelf) CloseSettings();
        else if (pausePanel.activeSelf) Resume();
        else Pause();
    }

    // SetUpdate(true): the tweens keep running while the game is stopped
    public void Pause()
    {
        tween?.Kill();
        closing = false;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
        group.interactable = true;
        group.alpha = 0f;
        pausePanel.transform.localScale = Vector3.one * 0.85f;
        tween = DOTween.Sequence()
            .Append(group.DOFade(1f, 0.3f))
            .Join(pausePanel.transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack))
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    public void Resume()
    {
        if (closing) return;
        closing = true;
        tween?.Kill();
        group.interactable = false;
        tween = DOTween.Sequence()
            .Append(group.DOFade(0f, 0.15f))
            .Join(pausePanel.transform.DOScale(0.9f, 0.15f).SetEase(Ease.InQuad))
            .SetUpdate(true)
            .OnComplete(() =>
            {
                closing = false;
                pausePanel.SetActive(false);
                Time.timeScale = 1f;
            })
            .SetLink(gameObject);
    }

    public void OpenSettings() => settings.gameObject.SetActive(true);
    public void CloseSettings() => settings.Close();
    public void MainMenu() { Time.timeScale = 1f; SceneManager.LoadScene("MainMenu"); }
}
