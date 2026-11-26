using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Week 9 HW - Main Menu
public class MainMenuController : MonoBehaviour
{
    [Header("Panel")]
    public GameObject settingsPanel;

    [Header("Buttons (assigned automatically, or found by name)")]
    public Button playButton;
    public Button settingsButton;
    public Button quitButton;
    public Button closeButton;

    [Header("Scene to load when pressing Play")]
    public string gameSceneName = "Game";

    private void Awake()
    {
        if (settingsPanel == null)
        {
            var c = FindObjectOfType<Canvas>(true);
            if (c != null)
            {
                var t = c.transform.Find("Settings Panel");
                if (t != null) settingsPanel = t.gameObject;
            }
        }

        if (playButton == null) playButton = FindButton("Play Button");
        if (settingsButton == null) settingsButton = FindButton("Settings Button");
        if (quitButton == null) quitButton = FindButton("Quit Button");
        if (closeButton == null && settingsPanel != null)
        {
            var t = settingsPanel.transform.Find("Close Button");
            if (t != null) closeButton = t.GetComponent<Button>();
        }

        Hook(playButton, Play);
        Hook(settingsButton, OpenSettings);
        Hook(quitButton, Quit);
        Hook(closeButton, CloseSettings);
    }

    private void Start()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    private static Button FindButton(string objectName)
    {
        var c = FindObjectOfType<Canvas>(true);
        if (c == null) return null;
        var t = c.transform.Find(objectName);
        return t != null ? t.GetComponent<Button>() : null;
    }

    private static void Hook(Button b, UnityEngine.Events.UnityAction action)
    {
        if (b == null) return;
        b.onClick.RemoveListener(action);
        b.onClick.AddListener(action);
    }

    public void Play()
    {
        Debug.Log("PLAY clicked");
        if (Application.CanStreamedLevelBeLoaded(gameSceneName))
            SceneManager.LoadScene(gameSceneName);
        else
            Debug.LogWarning("Scene '" + gameSceneName + "' is not in Build Settings. " +
                             "Add your game scene (File > Build Profiles) or change gameSceneName.");
    }

    public void OpenSettings()
    {
        Debug.Log("SETTINGS clicked");
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        Debug.Log("BACK clicked");
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    public void Quit()
    {
        Debug.Log("QUIT clicked");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
