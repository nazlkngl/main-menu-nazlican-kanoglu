using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

// Tools > Build Main Menu Scene  ->  creates Assets/Scenes/Main Menu.unity
public static class MainMenuSceneBuilder
{
    const string ScenePath = "Assets/Scenes/Main Menu.unity";

    [MenuItem("Tools/Build Main Menu Scene")]
    public static void Build()
    {
        Directory.CreateDirectory("Assets/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Font font = LoadFont();

        // Camera
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        camGo.AddComponent<AudioListener>();

        // Canvas
        var canvasGo = new GameObject("Canvas", typeof(RectTransform));
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();

        // Background (stretch to all four corners)
        var bg = CreateRect("Background", canvasGo.transform);
        Stretch(bg);
        var bgImg = bg.gameObject.AddComponent<Image>();
        bgImg.color = new Color(0.08f, 0.10f, 0.20f, 1f);
        bgImg.raycastTarget = false;

        // Title (top center)
        var title = CreateRect("Game Title", canvasGo.transform);
        title.anchorMin = title.anchorMax = new Vector2(0.5f, 1f);
        title.pivot = new Vector2(0.5f, 1f);
        title.sizeDelta = new Vector2(1400, 220);
        title.anchoredPosition = new Vector2(0, -90);
        var titleText = title.gameObject.AddComponent<Text>();
        titleText.font = font;
        titleText.text = "MY GAME";
        titleText.fontStyle = FontStyle.Bold;
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.color = Color.white;
        titleText.resizeTextForBestFit = true;
        titleText.resizeTextMinSize = 20;
        titleText.resizeTextMaxSize = 140;
        titleText.raycastTarget = false;

        // Buttons (center anchored)
        var playBtn = CreateButton(canvasGo.transform, "Play Button", "PLAY", new Vector2(0, 40), font);
        var settingsBtn = CreateButton(canvasGo.transform, "Settings Button", "SETTINGS", new Vector2(0, -60), font);
        var quitBtn = CreateButton(canvasGo.transform, "Quit Button", "QUIT", new Vector2(0, -160), font);

        // Settings panel (hidden by default, only a panel)
        var panel = CreateRect("Settings Panel", canvasGo.transform);
        panel.anchorMin = panel.anchorMax = new Vector2(0.5f, 0.5f);
        panel.pivot = new Vector2(0.5f, 0.5f);
        panel.sizeDelta = new Vector2(900, 600);
        panel.anchoredPosition = Vector2.zero;
        var panelImg = panel.gameObject.AddComponent<Image>();
        panelImg.color = new Color(0f, 0f, 0f, 0.85f);

        var panelTitle = CreateRect("Settings Title", panel);
        panelTitle.anchorMin = panelTitle.anchorMax = new Vector2(0.5f, 1f);
        panelTitle.pivot = new Vector2(0.5f, 1f);
        panelTitle.sizeDelta = new Vector2(700, 100);
        panelTitle.anchoredPosition = new Vector2(0, -30);
        var pt = panelTitle.gameObject.AddComponent<Text>();
        pt.font = font; pt.text = "SETTINGS"; pt.fontSize = 60;
        pt.alignment = TextAnchor.MiddleCenter; pt.color = Color.white; pt.raycastTarget = false;

        var closeBtn = CreateButton(panel, "Close Button", "BACK", Vector2.zero, font);
        var closeRt = closeBtn.GetComponent<RectTransform>();
        closeRt.anchorMin = closeRt.anchorMax = new Vector2(0.5f, 0f);
        closeRt.pivot = new Vector2(0.5f, 0f);
        closeRt.anchoredPosition = new Vector2(0, 40);

        // Controller + wiring
        var ctrlGo = new GameObject("MainMenuController");
        var ctrl = ctrlGo.AddComponent<MainMenuController>();
        ctrl.settingsPanel = panel.gameObject;

        UnityEventTools.AddPersistentListener(playBtn.onClick, ctrl.Play);
        UnityEventTools.AddPersistentListener(settingsBtn.onClick, ctrl.OpenSettings);
        UnityEventTools.AddPersistentListener(quitBtn.onClick, ctrl.Quit);
        UnityEventTools.AddPersistentListener(closeBtn.onClick, ctrl.CloseSettings);

        panel.gameObject.SetActive(false);

        // EventSystem
        var es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
        es.AddComponent<InputSystemUIInputModule>();
#else
        es.AddComponent<StandaloneInputModule>();
#endif

        EditorSceneManager.SaveScene(scene, ScenePath);
        AddToBuildSettings(ScenePath);
        Selection.activeGameObject = canvasGo;
        Debug.Log("Main Menu scene created at " + ScenePath);
    }

    static Font LoadFont()
    {
        Font f = null;
        try { f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch { }
        if (f == null)
        {
            try { f = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { }
        }
        return f;
    }

    static RectTransform CreateRect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static Button CreateButton(Transform parent, string name, string label, Vector2 pos, Font font)
    {
        var rt = CreateRect(name, parent);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(320, 80);
        rt.anchoredPosition = pos;

        var img = rt.gameObject.AddComponent<Image>();
        img.color = Color.white;
        var btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;

        var txtRt = CreateRect("Text", rt);
        Stretch(txtRt);
        var t = txtRt.gameObject.AddComponent<Text>();
        t.font = font;
        t.text = label;
        t.fontSize = 40;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = new Color(0.1f, 0.1f, 0.1f);
        t.raycastTarget = false;
        return btn;
    }

    static void AddToBuildSettings(string path)
    {
        var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        list.RemoveAll(s => s.path == path);
        list.Insert(0, new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = list.ToArray();
    }
}
