#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MoreMountains.Feedbacks;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Shared setup for brush-text menu buttons: pixel sprites (Sprite Swap), a red brush ring
// child, and an MMF_Player that plays ring -> fade -> end event. Used by the menu builder and
// by the TitleScene applier. Adds no runtime code.
public static class MenuButtonSetup
{
    public const string PixelDir = "Assets/PJW/MainMenu/Art/Pixel";
    public const string RingDir = "Assets/PJW/MainMenu/Art/BrushRing";

    public const int PixelScale = 2;           // 1 texel = 2 screen px at 1920x1080
    public const float RingFrameTime = 0.06f;  // time per ring frame
    public const float FadeWaitTime = 0.35f;   // wait for the fade before the end event

    public static Sprite[] LoadRingFrames()
    {
        string[] paths = Directory.GetFiles(RingDir, "frame_*.png")
            .OrderBy(p => p, System.StringComparer.Ordinal)
            .ToArray();
        return paths.Select(p => RequireSprite(p)).ToArray();
    }

    public static Sprite LoadPixel(string name)
    {
        return RequireSprite(PixelDir + "/" + name + ".png");
    }

    // A texture that was not sliced into a Single sprite loads as null; fail with the file name.
    private static Sprite RequireSprite(string path)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null)
            throw new System.IO.FileNotFoundException("Sprite not imported as Single sprite: " + path);
        return sprite;
    }

    // Pixel art must stay crisp: point filter, no mipmaps, no compression.
    public static void ConfigureSprites()
    {
        foreach (string path in Directory.GetFiles(PixelDir, "*.png"))
            ConfigureSprite(path);
        foreach (string path in Directory.GetFiles(RingDir, "frame_*.png"))
            ConfigureSprite(path);
    }

    private static void ConfigureSprite(string path)
    {
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.alphaIsTransparency = true;
        importer.SaveAndReimport();
    }

    // Applies the brush-text look to an existing Button and returns its MMF_Player.
    // fadeTargets: MenuTween components faded when the click plays (usually every menu button).
    public static MMF_Player Attach(Button button, string word, Sprite[] ringFrames, IEnumerable<MenuTween> fadeTargets)
    {
        Sprite normal = LoadPixel(word + "_normal");
        Sprite highlight = LoadPixel(word + "_highlight");
        Sprite pressed = LoadPixel(word + "_pressed");

        // Remove any text label left from the old design.
        foreach (TMPro.TMP_Text label in button.GetComponentsInChildren<TMPro.TMP_Text>(true))
            label.gameObject.SetActive(false);

        var rt = (RectTransform)button.transform;
        rt.sizeDelta = normal.rect.size * PixelScale;

        var image = button.GetComponent<Image>();
        image.sprite = normal;
        image.color = Color.white; // keep the sprite's own solid cream color (no tint)
        image.preserveAspect = true;

        button.transition = Selectable.Transition.SpriteSwap;
        var state = button.spriteState;
        state.highlightedSprite = highlight;
        state.pressedSprite = pressed;
        state.selectedSprite = highlight;
        button.spriteState = state;

        // Red brush ring: child of the button, hidden until the feedback enables it.
        Transform existingRing = button.transform.Find("BrushRing");
        GameObject ringGo = existingRing != null ? existingRing.gameObject : new GameObject("BrushRing", typeof(RectTransform), typeof(Image));
        ringGo.transform.SetParent(button.transform, false);
        var ringRt = (RectTransform)ringGo.transform;
        ringRt.sizeDelta = ringFrames[0].rect.size * PixelScale;
        ringRt.anchoredPosition = Vector2.zero;
        var ringImage = ringGo.GetComponent<Image>();
        ringImage.sprite = ringFrames[0];
        ringImage.raycastTarget = false;
        ringImage.enabled = false;

        // MMF_Player: enable ring -> paint frames -> fade -> (end events added by the caller).
        var player = button.GetComponent<MMF_Player>();
        if (player == null) player = button.gameObject.AddComponent<MMF_Player>();
        player.FeedbacksList = new List<MMF_Feedback>();
        player.FeedbacksList.Add(new MMF_Enable { TargetBehaviour = ringImage, StateOnPlay = MMF_Enable.PossibleStates.Enabled });
        foreach (Sprite frame in ringFrames)
        {
            player.FeedbacksList.Add(new MMF_ImageSprite { BoundImage = ringImage, NewSprite = frame });
            player.FeedbacksList.Add(new MMF_Pause { PauseDuration = RingFrameTime });
        }

        var fadeEvent = new MMF_Events();
        fadeEvent.PlayEvents ??= new UnityEvent();
        foreach (MenuTween target in fadeTargets)
            UnityEventTools.AddVoidPersistentListener(fadeEvent.PlayEvents, target.FadeOut);
        player.FeedbacksList.Add(fadeEvent);
        player.FeedbacksList.Add(new MMF_Pause { PauseDuration = FadeWaitTime });

        UnityEventTools.AddVoidPersistentListener(button.onClick, player.PlayFeedbacks);
        EditorUtility.SetDirty(button.gameObject);
        return player;
    }

    public static void AddEndEvent(MMF_Player player, UnityAction action)
    {
        var endEvent = new MMF_Events();
        endEvent.PlayEvents ??= new UnityEvent();
        UnityEventTools.AddVoidPersistentListener(endEvent.PlayEvents, action);
        player.FeedbacksList.Add(endEvent);
        EditorUtility.SetDirty(player);
    }

    public static void AddLoadSceneEvent(MMF_Player player, int buildIndex)
    {
        var endEvent = new MMF_Events();
        endEvent.PlayEvents ??= new UnityEvent();
        UnityAction<int> load = UnityEngine.SceneManagement.SceneManager.LoadScene;
        UnityEventTools.AddIntPersistentListener(endEvent.PlayEvents, load, buildIndex);
        player.FeedbacksList.Add(endEvent);
        EditorUtility.SetDirty(player);
    }
}
#endif
