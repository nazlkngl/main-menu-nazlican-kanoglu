using UnityEngine;
using DG.Tweening;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public SettingsPanel settings;

    void Start() { Time.timeScale = 1f; settings.Apply(); }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) CloseSettings();
    }

    public void Play() => DOVirtual.DelayedCall(0.25f, () => SceneManager.LoadScene("Game")).SetLink(gameObject);
    public void OpenSettings() => settings.gameObject.SetActive(true);
    public void CloseSettings() => settings.gameObject.SetActive(false);

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
