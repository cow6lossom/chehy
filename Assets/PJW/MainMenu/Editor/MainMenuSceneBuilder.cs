#if UNITY_EDITOR
using MoreMountains.Feedbacks;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// POP > UI > Build Main Menu Scene
// Builds Assets/PJW/MainMenu/Scenes/MainMenu.unity from MenuButtonSetup (sprites, ring, MMF_Player).
public static class MainMenuSceneBuilder
{
    private const string Root = "Assets/PJW/MainMenu";
    private const string ScenePath = Root + "/Scenes/MainMenu.unity";
    private const int GameSceneBuildIndex = 1; // TutorialScene(1) in Build Settings

    [MenuItem("POP/UI/Build Main Menu Scene")]
    public static void Build()
    {
        AssetDatabase.Refresh();
        if (!AssetDatabase.IsValidFolder(Root + "/Scenes"))
            AssetDatabase.CreateFolder(Root, "Scenes");
        MenuButtonSetup.ConfigureSprites();
        Sprite[] ringFrames = MenuButtonSetup.LoadRingFrames();

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color32(0x1A, 0x0F, 0x0C, 0xFF);
        }

        var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        var rootGo = new GameObject("MenuRoot", typeof(RectTransform), typeof(CanvasGroup), typeof(MenuTween));
        rootGo.transform.SetParent(canvasGo.transform, false);
        var rootRt = (RectTransform)rootGo.transform;
        rootRt.anchorMin = Vector2.zero;
        rootRt.anchorMax = Vector2.one;
        rootRt.offsetMin = Vector2.zero;
        rootRt.offsetMax = Vector2.zero;
        var menuTween = rootGo.GetComponent<MenuTween>();
        menuTween.group = rootGo.GetComponent<CanvasGroup>();

        Button start = CreateButton(rootGo.transform, "StartButton", new Vector2(0, 120));
        Button quit = CreateButton(rootGo.transform, "QuitButton", new Vector2(0, -120));

        MMF_Player startPlayer = MenuButtonSetup.Attach(start, "start", ringFrames, new[] { menuTween });
        MenuButtonSetup.AddLoadSceneEvent(startPlayer, GameSceneBuildIndex);

        MMF_Player quitPlayer = MenuButtonSetup.Attach(quit, "exit", ringFrames, new[] { menuTween });
        MenuButtonSetup.AddEndEvent(quitPlayer, Application.Quit);

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("[MainMenu] Built " + ScenePath + " with " + ringFrames.Length + " ring frames.");
    }

    private static Button CreateButton(Transform parent, string name, Vector2 position)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(MMF_Player));
        go.transform.SetParent(parent, false);
        ((RectTransform)go.transform).anchoredPosition = position;
        return go.GetComponent<Button>();
    }
}
#endif
