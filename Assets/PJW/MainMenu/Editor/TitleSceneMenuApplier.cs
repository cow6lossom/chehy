#if UNITY_EDITOR
using System.Linq;
using MoreMountains.Feedbacks;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// POP > UI > Apply Menu To TitleScene(0)
// Keeps TitleScene and TitleMenuUI (boss progress reset, tutorial load). Only the look of
// StartButton/QuitButton changes, and the click plays the brush ring before calling
// TitleMenuUI.StartGame / QuitGame through MMF_Events.
public static class TitleSceneMenuApplier
{
    private const string TitleScenePath = "Assets/Chahn/01.Scenes/StageScenes/TitleScene(0).unity";

    [MenuItem("POP/UI/Apply Menu To TitleScene(0)")]
    public static void Apply()
    {
        AssetDatabase.Refresh();
        Scene scene = EditorSceneManager.OpenScene(TitleScenePath, OpenSceneMode.Single);

        TitleMenuUI titleMenu = Object.FindAnyObjectByType<TitleMenuUI>(FindObjectsInactive.Include);
        Button start = FindButton("StartButton");
        Button quit = FindButton("QuitButton");
        if (titleMenu == null || start == null || quit == null)
        {
            Debug.LogError("[TitleMenu] TitleMenuUI, StartButton or QuitButton not found in TitleScene(0).");
            return;
        }
        if (start.GetComponent<MMF_Player>() != null)
        {
            Debug.Log("[TitleMenu] Menu already applied to TitleScene(0). Nothing changed.");
            return;
        }

        MenuButtonSetup.ConfigureSprites();
        Sprite[] ringFrames = MenuButtonSetup.LoadRingFrames();

        MenuTween startFade = GetOrAddMenuTween(start);
        MenuTween quitFade = GetOrAddMenuTween(quit);

        MMF_Player startPlayer = MenuButtonSetup.Attach(start, "start", ringFrames, new[] { startFade, quitFade });
        MenuButtonSetup.AddEndEvent(startPlayer, titleMenu.StartGame);

        MMF_Player quitPlayer = MenuButtonSetup.Attach(quit, "exit", ringFrames, new[] { startFade, quitFade });
        MenuButtonSetup.AddEndEvent(quitPlayer, titleMenu.QuitGame);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[TitleMenu] Applied brush menu to TitleScene(0).");
    }

    private static Button FindButton(string name)
    {
        // Include inactive scene objects; skip assets and prefabs.
        return Resources.FindObjectsOfTypeAll<Button>()
            .FirstOrDefault(b => b.name == name && b.gameObject.scene.IsValid() && !EditorUtility.IsPersistent(b));
    }

    private static MenuTween GetOrAddMenuTween(Button button)
    {
        var group = button.GetComponent<CanvasGroup>();
        if (group == null) group = button.gameObject.AddComponent<CanvasGroup>();
        var tween = button.GetComponent<MenuTween>();
        if (tween == null) tween = button.gameObject.AddComponent<MenuTween>();
        tween.group = group;
        EditorUtility.SetDirty(button.gameObject);
        return tween;
    }
}
#endif
