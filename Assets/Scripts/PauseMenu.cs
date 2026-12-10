using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel, gameOverPanel;
    public SettingsPanel settings;

    void Start() { Time.timeScale = 1f; settings.Apply(); }

    void Update()
    {
        var k = Keyboard.current;
        if (k == null || !k.escapeKey.wasPressedThisFrame || gameOverPanel.activeSelf) return;
        if (settings.gameObject.activeSelf) CloseSettings();
        else if (pausePanel.activeSelf) Resume();
        else Pause();
    }

    public void Pause() { pausePanel.SetActive(true); Time.timeScale = 0f; }
    public void Resume() { pausePanel.SetActive(false); Time.timeScale = 1f; }
    public void OpenSettings() => settings.gameObject.SetActive(true);
    public void CloseSettings() => settings.gameObject.SetActive(false);
    public void MainMenu() { Time.timeScale = 1f; SceneManager.LoadScene("MainMenu"); }
}
