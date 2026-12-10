using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public static class UIBuilder
{
    const string BgPath = "Assets/Art/UI/UI_Background_Forest.jpg";
    const string GlowPath = "Assets/Art/UI/UI_Panel_Glow.png";
    static TMP_FontAsset font;
    static Sprite bg, glow;
    static readonly Color Pale = new Color(0.86f, 0.93f, 1f);

    [MenuItem("Tools/Build All Screens")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        foreach (var d in new[] { "Assets/Scenes", "Assets/Art/UI", "Assets/Prefabs", "Assets/Audio" })
            Directory.CreateDirectory(d);
        AssetDatabase.Refresh();
        Move("Assets/indir (2).jpg", BgPath);
        Move("Assets/Scenes/Main Menu.unity", "Assets/Scenes/MainMenu.unity");
        LoadAssets();
        BuildSplash();
        BuildMainMenu();
        BuildGame();
        EditorBuildSettings.scenes = new[] {
            new EditorBuildSettingsScene("Assets/Scenes/Splash.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Game.unity", true) };
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene("Assets/Scenes/Splash.unity");
        Debug.Log("All screens built.");
    }

    static void Move(string from, string to)
    {
        if (File.Exists(from) && !File.Exists(to)) AssetDatabase.MoveAsset(from, to);
    }

    static Sprite ImportSprite(string path)
    {
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.maxTextureSize = 2048;
        ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static void LoadAssets()
    {
        if (!File.Exists(GlowPath))
        {
            var t = new Texture2D(256, 64, TextureFormat.RGBA32, false);
            for (int x = 0; x < 256; x++)
                for (int y = 0; y < 64; y++)
                {
                    float d = new Vector2((x - 127.5f) / 128f, (y - 31.5f) / 32f).magnitude;
                    t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Pow(Mathf.Clamp01(1f - d), 1.5f)));
                }
            File.WriteAllBytes(GlowPath, t.EncodeToPNG());
            AssetDatabase.ImportAsset(GlowPath);
        }
        glow = ImportSprite(GlowPath);
        bg = ImportSprite(BgPath);

        const string fontPath = "Assets/Fonts/AlegreyaSans_SDF.asset";
        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontPath);
        if (font != null) return;
        font = TMP_FontAsset.CreateFontAsset(AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/AlegreyaSans-Regular.ttf"));
        AssetDatabase.CreateAsset(font, fontPath);
        font.material.name = "AlegreyaSans_Material";
        font.atlasTexture.name = "AlegreyaSans_Atlas";
        AssetDatabase.AddObjectToAsset(font.material, font);
        AssetDatabase.AddObjectToAsset(font.atlasTexture, font);
        font.TryAddCharacters("çğıöşüÇĞİÖŞÜ");
        EditorUtility.SetDirty(font);
    }

    // ---------- helpers ----------
    static RectTransform Rect(string name, Transform parent, float x = 0, float y = 0, float w = 0, float h = 0)
    {
        var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(w, h);
        return rt;
    }

    static RectTransform Full(string name, Transform parent, Color? color = null, Sprite sprite = null)
    {
        var rt = Rect(name, parent);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        if (color.HasValue) { var i = rt.gameObject.AddComponent<Image>(); i.color = color.Value; i.sprite = sprite; }
        return rt;
    }

    static TMP_Text Text(string name, Transform parent, string value, float size, float x, float y, float w = 900)
    {
        var t = Rect(name, parent, x, y, w, size * 1.6f).gameObject.AddComponent<TextMeshProUGUI>();
        t.font = font; t.text = value; t.fontSize = size; t.color = Pale;
        t.alignment = TextAlignmentOptions.Center;
        t.raycastTarget = false;
        return t;
    }

    static Button Btn(string name, Transform parent, string label, float x, float y, UnityAction action)
    {
        var rt = Rect(name, parent, x, y, 420, 72);
        var hit = rt.gameObject.AddComponent<Image>();
        hit.color = Color.clear;
        var b = rt.gameObject.AddComponent<Button>();
        b.targetGraphic = hit;
        var g = Rect("Glow", rt, 0, 0, 560, 100).gameObject.AddComponent<Image>();
        g.sprite = glow; g.color = new Color(0.3f, 0.6f, 1f, 0f); g.raycastTarget = false;
        Text("Label", rt, label, 44, 0, 0, 420);
        rt.gameObject.AddComponent<ButtonJuice>().glow = g;
        UnityEventTools.AddPersistentListener(b.onClick, action);
        return b;
    }

    static Transform Canvas(Transform existing = null)
    {
        if (existing == null)
        {
            var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            existing = go.transform;
        }
        var s = existing.GetComponent<CanvasScaler>();
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        s.referenceResolution = new Vector2(1920, 1080);
        s.matchWidthOrHeight = 0.5f;
        if (Object.FindAnyObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        return existing;
    }

    static void NewScene()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cam = new GameObject("MainCamera", typeof(Camera), typeof(AudioListener));
        cam.tag = "MainCamera";
        cam.GetComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;
        cam.GetComponent<Camera>().backgroundColor = Color.black;
        LoadAssets();
    }

    static SettingsPanel Settings(Transform canvas, UnityAction back)
    {
        var root = Full("SettingsPanel", canvas, new Color(0.01f, 0.02f, 0.05f, 0.97f));
        var p = root.gameObject.AddComponent<SettingsPanel>();
        var s = Full("SettingsPage", root);
        var c = Full("ControlsPage", root);
        p.settingsPage = s.gameObject; p.controlsPage = c.gameObject;
        var first = Btn("SettingsTab", root, "SETTINGS", -650, 340, p.ShowSettings);
        Btn("ControlsTab", root, "CONTROLS", -650, 250, p.ShowControls);

        Text("VolumeLabel", s, "Volume", 40, -180, 150, 300);
        var slider = DefaultControls.CreateSlider(new DefaultControls.Resources());
        Place(slider, "VolumeSlider", s, 200, 150, 380, 24);
        p.volume = slider.GetComponent<Slider>(); p.volume.value = 1f;

        Text("MusicLabel", s, "Music", 40, -180, 40, 300);
        var toggle = DefaultControls.CreateToggle(new DefaultControls.Resources());
        Place(toggle, "MusicToggle", s, 200, 40, 40, 40);
        Object.DestroyImmediate(toggle.transform.Find("Label").gameObject);
        p.music = toggle.GetComponent<Toggle>();
        p.music.graphic.color = new Color(0.2f, 0.5f, 1f);
        foreach (var n in new[] { "Background", "Background/Checkmark" })
        {
            var r = (RectTransform)toggle.transform.Find(n);
            r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
            r.anchoredPosition = Vector2.zero;
            r.sizeDelta = Vector2.one * (n == "Background" ? 40 : 24);
        }

        Text("QualityLabel", s, "Quality", 40, -180, -70, 300);
        var drop = TMP_DefaultControls.CreateDropdown(new TMP_DefaultControls.Resources());
        Place(drop, "QualityDropdown", s, 200, -70, 380, 60);
        p.quality = drop.GetComponent<TMP_Dropdown>();
        foreach (var t in drop.GetComponentsInChildren<TMP_Text>(true)) { t.font = font; t.fontSize = 28; }

        string[] rows = { "A / D  —  Move", "SPACE  —  Jump", "ESC  —  Pause / Back", "W S / Arrows  —  Navigate", "ENTER  —  Select" };
        for (int i = 0; i < rows.Length; i++) Text("Control" + i, c, rows[i], 44, 100, 200 - i * 90);

        Btn("BackButton", root, "BACK", 0, -330, back);
        Text("HintText", root, "ARROWS  Navigate        ENTER  Select        ESC  Back", 28, 0, -480, 1400);
        var music = new GameObject("MusicSource").AddComponent<AudioSource>();
        music.loop = true;
        p.musicSource = music;
        root.gameObject.AddComponent<SelectOnEnable>().first = first.gameObject;
        root.gameObject.SetActive(false);
        return p;
    }

    static void Place(GameObject go, string name, Transform parent, float x, float y, float w, float h)
    {
        go.name = name;
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(w, h);
    }

    // ---------- scenes ----------
    static void BuildSplash()
    {
        NewScene();
        var c = Canvas();
        Full("Background", c, new Color(0.35f, 0.4f, 0.55f), bg);
        Text("LogoText", c, "FOREST SPIRIT", 130, 0, 100, 1600);
        var bar = Rect("LoadingBar", c, 0, -300, 600, 14);
        bar.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0.6f);
        var fill = Full("LoadingFill", bar, Pale, glow).GetComponent<Image>();
        fill.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        new GameObject("SplashScreen").AddComponent<SplashScreen>().fill = fill;
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), "Assets/Scenes/Splash.unity");
    }

    static void BuildMainMenu()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        LoadAssets();
        var c = Canvas(GameObject.Find("Canvas").transform);
        for (int i = c.childCount - 1; i >= 0; i--)
            if (c.GetChild(i).name != "Background") Object.DestroyImmediate(c.GetChild(i).gameObject);
        foreach (var n in new[] { "MainMenuController", "MusicSource" })
        {
            var old = GameObject.Find(n);
            if (old != null) Object.DestroyImmediate(old);
        }
        var image = c.Find("Background").GetComponent<Image>();
        image.sprite = bg; image.color = Color.white;
        Full("Shade", c, new Color(0f, 0.03f, 0.1f, 0.3f)).GetComponent<Image>().raycastTarget = false;

        Text("TitleText", c, "FOREST SPIRIT", 150, 0, 330, 1600).gameObject.AddComponent<TitleBreathe>();
        var ctrl = new GameObject("MainMenuController").AddComponent<MainMenuController>();
        var menu = Full("MenuButtons", c);
        var play = Btn("PlayButton", menu, "START GAME", 0, -60, ctrl.Play);
        PrefabUtility.SaveAsPrefabAsset(play.gameObject, "Assets/Prefabs/MenuButton.prefab");
        Btn("SettingsButton", menu, "OPTIONS", 0, -145, ctrl.OpenSettings);
        Btn("QuitButton", menu, "EXIT GAME", 0, -230, ctrl.Quit);
        menu.gameObject.AddComponent<SelectOnEnable>().first = play.gameObject;
        ctrl.settings = Settings(c, ctrl.CloseSettings);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void BuildGame()
    {
        NewScene();
        var c = Canvas();
        Full("Background", c, new Color(0.25f, 0.3f, 0.45f), bg);
        var hud = new GameObject("GameHud").AddComponent<GameHud>();
        var pause = new GameObject("PauseMenu").AddComponent<PauseMenu>();
        hud.scoreText = Text("ScoreText", c, "Score", 44, -700, 480, 400);
        hud.timeText = Text("TimeText", c, "Time", 44, 0, 480, 300);
        hud.livesText = Text("LivesText", c, "Lives", 44, 450, 480, 300);
        Btn("PauseButton", c, "PAUSE", 760, 480, pause.Pause);
        Text("TestHintText", c, "TEST:  C = collect    H = damage", 28, 0, -480);

        var pp = Full("PausePanel", c, new Color(0.01f, 0.02f, 0.06f, 0.9f));
        var resume = Btn("ResumeButton", pp, "RESUME", 0, 100, pause.Resume);
        Btn("PauseSettingsButton", pp, "OPTIONS", 0, 0, pause.OpenSettings);
        Btn("PauseMainMenuButton", pp, "MAIN MENU", 0, -100, pause.MainMenu);
        pp.gameObject.AddComponent<SelectOnEnable>().first = resume.gameObject;
        pp.gameObject.SetActive(false);

        var go = Full("GameOverPanel", c, new Color(0.01f, 0.02f, 0.06f, 0.95f));
        var over = go.gameObject.AddComponent<GameOverPanel>();
        over.group = go.gameObject.AddComponent<CanvasGroup>();
        over.resultText = Text("ResultText", go, "GAME OVER", 110, 0, 220, 1400);
        over.scoreText = Text("FinalScoreText", go, "Score", 48, 0, 80);
        var restart = Btn("RestartButton", go, "RESTART", 0, -80, over.Restart);
        Btn("GameOverMainMenuButton", go, "MAIN MENU", 0, -180, over.MainMenu);
        go.gameObject.AddComponent<SelectOnEnable>().first = restart.gameObject;
        go.gameObject.SetActive(false);

        hud.gameOver = over;
        pause.pausePanel = pp.gameObject;
        pause.gameOverPanel = go.gameObject;
        pause.settings = Settings(c, pause.CloseSettings);
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), "Assets/Scenes/Game.unity");
    }
}
