using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Adds the gameplay, sounds and responsive anchors to the existing scenes.
// Safe to run again: it replaces only what it created.
public static class FinalScreensBuilder
{
    const string Art = "Assets/Art/UI/", Audio = "Assets/Audio/";
    static readonly Color Pale = new Color(0.86f, 0.93f, 1f);
    static readonly Color Dark = new Color(0.12f, 0.21f, 0.38f);
    static readonly Color Blue = new Color(0.3f, 0.6f, 1f);
    static readonly Color MenuTint = Color.white, SplashTint = new Color(0.45f, 0.5f, 0.6f), GameTint = new Color(0.62f, 0.66f, 0.72f);

    [MenuItem("Tools/Add Gameplay And Sounds")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Import("UI_Sprite_Spirit.png", 256, Vector4.zero);
        Import("UI_Icon_Light.png", 128, Vector4.zero);
        Import("UI_Icon_Shadow.png", 128, Vector4.zero);
        Import("UI_Icon_Knob.png", 64, Vector4.zero);
        Import("UI_Icon_Arrow.png", 64, Vector4.zero);
        Import("UI_Panel_Platform.png", 256, new Vector4(40, 0, 40, 0));
        Import("UI_Panel_Rounded.png", 64, new Vector4(24, 24, 24, 24));

        var scene = EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        var canvas = GameObject.Find("Canvas").transform;
        StyleSettings(canvas.Find("SettingsPanel"));
        AddAudio(0.5f);
        EditorSceneManager.SaveScene(scene);

        scene = EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");
        canvas = GameObject.Find("Canvas").transform;
        StyleSettings(canvas.Find("SettingsPanel"));
        AddAudio(0.35f);
        AnchorHud(canvas);
        BuildPlayField(canvas);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        AddHitEffect();
        ApplyBackgrounds();
        AssetDatabase.SaveAssets();
        Debug.Log("Gameplay and sounds added.");
    }

    static void Import(string file, int maxSize, Vector4 border)
    {
        var ti = (TextureImporter)AssetImporter.GetAtPath(Art + file);
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spriteBorder = border;
        ti.alphaIsTransparency = true;
        ti.mipmapEnabled = false;
        ti.maxTextureSize = maxSize;
        ti.SaveAndReimport();
    }

    static Sprite Load(string file) => AssetDatabase.LoadAssetAtPath<Sprite>(Art + file);

    [MenuItem("Tools/Apply Backgrounds")]
    public static void ApplyBackgrounds()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Import("UI_Background_Menu.jpg", 2048, Vector4.zero);
        Import("UI_Background_MenuClean.jpg", 2048, Vector4.zero);
        Import("UI_Background_Game.jpg", 2048, Vector4.zero);
        SetBackground("Game", "UI_Background_Game.jpg", GameTint);
        SetBackground("Splash", "UI_Background_Menu.jpg", SplashTint);
        SetBackground("MainMenu", "UI_Background_MenuClean.jpg", MenuTint);
        AddLeaves();
        Debug.Log("Backgrounds applied.");
    }

    // Fills any screen shape without stretching the picture
    static void SetBackground(string sceneName, string file, Color tint)
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/" + sceneName + ".unity");
        var canvas = GameObject.Find("Canvas").transform;
        var image = canvas.Find("Background").GetComponent<Image>();
        image.sprite = Load(file);
        image.color = tint;
        image.raycastTarget = false;
        var fit = image.GetComponent<AspectRatioFitter>();
        if (fit == null) fit = image.gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectRatio = image.sprite.rect.width / image.sprite.rect.height;
        fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;

        // Darker layer behind the menu text, so it stays readable
        var shade = canvas.Find("Shade");
        if (shade != null) shade.GetComponent<Image>().color = new Color(0f, 0.05f, 0.1f, 0.5f);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    // File names without spaces, clear camera name, three quality levels
    [MenuItem("Tools/Clean Up Project")]
    public static void CleanUp()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        AssetDatabase.RenameAsset(Art + "UI_Background_Forest 1.jpg", "UI_Background_ForestNight");
        AssetDatabase.MoveAsset("Assets/nazlican kanoglu ui design homework.unity", "Assets/Scenes/OldMainMenu.unity");

        var scene = EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        var cam = GameObject.Find("Main Camera");
        if (cam != null)
        {
            cam.name = "MainCamera";
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        AddQualityLevels();
        AssetDatabase.SaveAssets();
        Debug.Log("Clean up done. Quality levels: " + string.Join(", ", QualitySettings.names));
    }

    static void AddQualityLevels()
    {
        var file = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0]);
        var levels = file.FindProperty("m_QualitySettings");
        if (levels.arraySize != 2) return;
        levels.InsertArrayElementAtIndex(1);
        var pipeline = levels.GetArrayElementAtIndex(2).FindPropertyRelative("customRenderPipeline").objectReferenceValue;
        levels.GetArrayElementAtIndex(1).FindPropertyRelative("customRenderPipeline").objectReferenceValue = pipeline;
        var names = new[] { "Low", "Medium", "High" };
        for (int i = 0; i < 3; i++)
        {
            levels.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue = names[i];
            levels.GetArrayElementAtIndex(i).FindPropertyRelative("excludedTargetPlatforms").ClearArray();
        }
        var defaults = file.FindProperty("m_PerPlatformDefaultQuality");
        for (int i = 0; i < defaults.arraySize; i++)
        {
            var pair = defaults.GetArrayElementAtIndex(i);
            if (pair.FindPropertyRelative("first").stringValue == "Standalone") pair.FindPropertyRelative("second").intValue = 2;
        }
        file.ApplyModifiedPropertiesWithoutUndo();
        QualitySettings.SetQualityLevel(2);
        PlayerPrefs.SetInt("quality", 2);
        PlayerPrefs.Save();
    }

    [MenuItem("Tools/Add Hit Effect")]
    public static void AddHitEffect()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Game.unity");
        var canvas = GameObject.Find("Canvas").transform;
        var field = (RectTransform)canvas.Find("PlayField");
        var hud = GameObject.Find("GameHud").GetComponent<GameHud>();

        var old = canvas.Find("RedFlash");
        if (old != null) Object.DestroyImmediate(old.gameObject);
        var flash = Piece("RedFlash", canvas, null, 0f, 0f, 0f, 0f, 0.5f);
        flash.anchorMin = Vector2.zero;
        flash.anchorMax = Vector2.one;
        flash.SetSiblingIndex(field.GetSiblingIndex() + 1);
        var image = flash.gameObject.AddComponent<Image>();
        image.color = Color.clear;
        image.raycastTarget = false;

        var hit = hud.GetComponent<HitEffect>();
        if (hit == null) hit = hud.gameObject.AddComponent<HitEffect>();
        hit.playField = field;
        hit.redFlash = image;
        hit.spirit = field.Find("Spirit/SpiritImage").GetComponent<Image>();
        hud.hitEffect = hit;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Hit effect added.");
    }

    [MenuItem("Tools/Test Hit")]
    public static void TestHit()
    {
        var hud = Object.FindAnyObjectByType<GameHud>();
        if (Application.isPlaying && hud != null) hud.LoseLife();
    }

    // Shows the win screen at once, only while the game is playing
    [MenuItem("Tools/Test Win Screen")]
    public static void TestWin()
    {
        var hud = Object.FindAnyObjectByType<GameHud>();
        if (!Application.isPlaying || hud == null) return;
        while (hud.IsPlaying) hud.AddScore();
    }

    // The drawn logo sits on the old title text; the text is only switched off
    [MenuItem("Tools/Logo/Use Drawn Logo")]
    public static void UseLogo() => SetLogo(true);

    [MenuItem("Tools/Logo/Back To Text")]
    public static void UseText() => SetLogo(false);

    static void SetLogo(bool drawn)
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Import("UI_Logo_ForestSpirit.png", 2048, Vector4.zero);
        SwapTitle("Splash", "LogoText", 0f, drawn);
        SwapTitle("MainMenu", "TitleText", -40f, drawn);
        Debug.Log(drawn ? "Drawn logo applied." : "Title text restored.");
    }

    static void SwapTitle(string sceneName, string titleName, float y, bool drawn)
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/" + sceneName + ".unity");
        var title = GameObject.Find("Canvas").transform.Find(titleName);
        var old = title.Find("LogoImage");
        if (old != null) Object.DestroyImmediate(old.gameObject);
        title.GetComponent<TMP_Text>().enabled = !drawn;
        if (drawn)
        {
            var logo = Piece("LogoImage", title, "UI_Logo_ForestSpirit.png", 0f, y, 1150f, 332f, 0.5f);
            logo.GetComponent<Image>().preserveAspect = true;
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    // The hanging branches are separate sprites on top of the clean picture
    static void AddLeaves()
    {
        var scene = EditorSceneManager.GetActiveScene();
        var parent = GameObject.Find("Canvas").transform.Find("Background");
        for (int i = parent.childCount - 1; i >= 0; i--)
            if (parent.GetChild(i).name.StartsWith("Leaves")) Object.DestroyImmediate(parent.GetChild(i).gameObject);
        Leaf(parent, "LeftOuter", 0, 130, 600, 62, 1.0f, 3.6f, 0.1f);
        Leaf(parent, "LeftInner", 110, 292, 505, 140, 1.5f, 2.9f, 0.6f);
        Leaf(parent, "RightInner", 886, 1007, 600, 973, 1.2f, 3.2f, 0.3f);
        Leaf(parent, "RightLeaf", 990, 1050, 156, 1035, 1.8f, 2.4f, 0.8f);
        Leaf(parent, "RightMiddle", 999, 1147, 600, 1100, 1.3f, 3.4f, 0.7f);
        Leaf(parent, "RightOuter", 1139, 1200, 592, 1180, 1.0f, 2.8f, 0.2f);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    // left, right, bottom and stem are pixels in the 1200 x 600 picture; the sprite starts 12 px above it
    static void Leaf(Transform parent, string name, float left, float right, float bottom, float stem, float angle, float duration, float offset)
    {
        string file = "UI_Sprite_Leaves" + name + ".png";
        Import(file, 2048, Vector4.zero);
        var rt = Piece("Leaves" + name, parent, file, 0f, 0f, 0f, 0f, 1f);
        rt.pivot = new Vector2((stem - left) / (right - left), bottom / (bottom + 12f));
        rt.anchorMin = new Vector2(left / 1200f, 1f - bottom / 600f);
        rt.anchorMax = new Vector2(right / 1200f, 1f + 12f / 600f);
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        var sway = rt.gameObject.AddComponent<LeafSway>();
        sway.angle = angle;
        sway.duration = duration;
        sway.startOffset = offset;
    }

    static void Anchor(Transform t, float ax, float ay, float x, float y)
    {
        var rt = (RectTransform)t;
        rt.anchorMin = rt.anchorMax = new Vector2(ax, ay);
        rt.pivot = new Vector2(ax, 0.5f);
        rt.anchoredPosition = new Vector2(x, y);
    }

    static void AddAudio(float volume)
    {
        var music = GameObject.Find("MusicSource").GetComponent<AudioSource>();
        music.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Audio + "MusicForest.ogg");
        music.loop = true;
        music.playOnAwake = true;
        music.volume = volume;

        var old = GameObject.Find("SfxPlayer");
        if (old != null) Object.DestroyImmediate(old);
        var go = new GameObject("SfxPlayer", typeof(AudioSource));
        go.GetComponent<AudioSource>().playOnAwake = false;
        var sfx = go.AddComponent<SfxPlayer>();
        sfx.click = Clip("SfxClick"); sfx.collect = Clip("SfxCollect"); sfx.jump = Clip("SfxJump");
        sfx.hurt = Clip("SfxHurt"); sfx.win = Clip("SfxWin"); sfx.lose = Clip("SfxLose");
        EditorSceneManager.MarkSceneDirty(go.scene);
    }

    static AudioClip Clip(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>(Audio + name + ".wav");

    static void Skin(Transform t, string sprite, Color color)
    {
        var image = t.GetComponent<Image>();
        image.sprite = Load(sprite);
        image.type = sprite.Contains("Panel") ? Image.Type.Sliced : Image.Type.Simple;
        image.pixelsPerUnitMultiplier = 2f;
        image.color = color;
    }

    // Same dark blue + pale look for the slider, toggle and dropdown
    static void StyleSettings(Transform panel)
    {
        // Solid, so the pause buttons behind it do not show through
        panel.GetComponent<Image>().color = new Color(0.01f, 0.02f, 0.05f, 1f);
        Anchor(panel.Find("SettingsTab"), 0f, 0.5f, 100f, 340f);
        Anchor(panel.Find("ControlsTab"), 0f, 0.5f, 100f, 250f);
        Anchor(panel.Find("HintText"), 0.5f, 0f, 0f, 60f);

        var slider = panel.Find("SettingsPage/VolumeSlider");
        Skin(slider.Find("Background"), "UI_Panel_Rounded.png", Dark);
        Skin(slider.Find("Fill Area/Fill"), "UI_Panel_Rounded.png", Blue);
        var handle = (RectTransform)slider.Find("Handle Slide Area/Handle");
        Skin(handle, "UI_Icon_Knob.png", Pale);
        handle.sizeDelta = new Vector2(36f, 12f);

        var toggle = panel.Find("SettingsPage/MusicToggle");
        Skin(toggle.Find("Background"), "UI_Panel_Rounded.png", Dark);
        Skin(toggle.Find("Background/Checkmark"), "UI_Panel_Rounded.png", Blue);

        var drop = panel.Find("SettingsPage/QualityDropdown");
        Skin(drop, "UI_Panel_Rounded.png", Dark);
        Skin(drop.Find("Arrow"), "UI_Icon_Arrow.png", Pale);
        Anchor(drop.Find("Arrow"), 1f, 0.5f, -16f, 0f);
        ((RectTransform)drop.Find("Arrow")).sizeDelta = new Vector2(28f, 28f);
        Skin(drop.Find("Template"), "UI_Panel_Rounded.png", Dark);
        ((RectTransform)drop.Find("Template")).sizeDelta = new Vector2(0f, 170f);
        var content = (RectTransform)drop.Find("Template/Viewport/Content");
        content.sizeDelta = new Vector2(0f, 56f);
        var item = (RectTransform)content.Find("Item");
        item.sizeDelta = new Vector2(0f, 52f);
        item.Find("Item Background").GetComponent<Image>().color = new Color(0.2f, 0.33f, 0.56f);
        Skin(item.Find("Item Checkmark"), "UI_Icon_Knob.png", Blue);
        var scrollbar = drop.Find("Template/Scrollbar");
        Skin(scrollbar, "UI_Panel_Rounded.png", Dark);
        Skin(scrollbar.Find("Sliding Area/Handle"), "UI_Panel_Rounded.png", Blue);
        foreach (var text in drop.GetComponentsInChildren<TMP_Text>(true)) text.color = Pale;
        EditorSceneManager.MarkSceneDirty(panel.gameObject.scene);
    }

    static void AnchorHud(Transform canvas)
    {
        Anchor(canvas.Find("ScoreText"), 0f, 1f, 60f, -60f);
        canvas.Find("ScoreText").GetComponent<TMP_Text>().alignment = TextAlignmentOptions.Left;
        Anchor(canvas.Find("TimeText"), 0.5f, 1f, 0f, -60f);
        Anchor(canvas.Find("LivesText"), 1f, 1f, -300f, -60f);
        canvas.Find("LivesText").GetComponent<TMP_Text>().alignment = TextAlignmentOptions.Right;

        var pause = canvas.Find("PauseButton");
        Anchor(pause, 1f, 1f, -40f, -60f);
        ((RectTransform)pause).sizeDelta = new Vector2(220f, 72f);
        ((RectTransform)pause.Find("Glow")).sizeDelta = new Vector2(300f, 100f);

        var hint = canvas.Find("TestHintText");
        if (hint == null) return;
        hint.name = "ControlsHintText";
        hint.GetComponent<TMP_Text>().text = "A / D  Move        SPACE  Jump        ESC  Pause";
        Anchor(hint, 0.5f, 0f, 0f, 30f);
    }

    static RectTransform Piece(string name, Transform parent, string file, float x, float y, float w, float h, float pivotY)
    {
        var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.pivot = new Vector2(0.5f, pivotY);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(w, h);
        if (file == null) return rt;
        var image = rt.gameObject.AddComponent<Image>();
        image.sprite = Load(file);
        image.raycastTarget = false;
        if (file.Contains("Panel")) image.type = Image.Type.Sliced;
        return rt;
    }

    static void BuildPlayField(Transform canvas)
    {
        var old = canvas.Find("PlayField");
        if (old != null) Object.DestroyImmediate(old.gameObject);
        var hud = GameObject.Find("GameHud").GetComponent<GameHud>();

        // A fixed 1600 x 800 area in the centre: it fits on 4:3, 16:9 and 21:9
        var field = Piece("PlayField", canvas, null, 0f, -20f, 1600f, 800f, 0.5f);
        field.SetSiblingIndex(canvas.Find("Background").GetSiblingIndex() + 1);

        var names = new[] { "Ground", "PlatformLowLeft", "PlatformLowRight", "PlatformCenter", "PlatformHighLeft", "PlatformHighRight" };
        var tops = new[] { new Vector2(0, -340), new Vector2(-500, -170), new Vector2(500, -170), new Vector2(0, -10), new Vector2(-520, 150), new Vector2(520, 150) };
        var widths = new[] { 1600f, 340f, 340f, 340f, 320f, 320f };
        var platforms = names.Select((n, i) => Piece(n, field, "UI_Panel_Platform.png", tops[i].x, tops[i].y, widths[i], 58f, 1f)).ToArray();

        var lights = Enumerable.Range(1, 3).Select(i => Piece("Light" + i, field, "UI_Icon_Light.png", 0, 0, 96, 96, 0.5f)).ToArray();
        // The image has empty space under the feet, so it hangs a little below the pivot
        var spirit = Piece("Spirit", field, null, 0f, -340f, 130f, 130f, 0f);
        Piece("SpiritImage", spirit, "UI_Sprite_Spirit.png", 0f, -17f, 130f, 130f, 0.5f);
        var shadows = Enumerable.Range(1, 2).Select(i => Piece("Shadow" + i, field, "UI_Icon_Shadow.png", 0, 600, 96, 96, 0.5f)).ToArray();

        var player = spirit.gameObject.AddComponent<SpiritPlayer>();
        player.hud = hud;
        player.platforms = platforms;

        var lightSpawner = field.gameObject.AddComponent<LightSpawner>();
        lightSpawner.hud = hud;
        lightSpawner.player = player;
        lightSpawner.lights = lights;
        lightSpawner.spots = tops.Skip(1).Select(t => t + Vector2.up * 65f)
            .Concat(new[] { new Vector2(-650, -275), new Vector2(-250, -275), new Vector2(250, -275), new Vector2(650, -275) }).ToArray();

        var shadowSpawner = field.gameObject.AddComponent<ShadowSpawner>();
        shadowSpawner.hud = hud;
        shadowSpawner.player = player;
        shadowSpawner.shadows = shadows;
    }
}
