#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using Chahn._00.Scripts.Tutorial;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Chahn._00.Scripts.Tutorial.Editor
{
    public static class TutorialSceneBuilder
    {
        private const string ScenePath = "Assets/Chahn/01.Scenes/StageScenes/TutorialScene(1).unity";

        [MenuItem("Tools/Chahn/Build Tutorial Scene")]
        public static void Build()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateCamera();
            CreateEventSystem();

            Canvas canvas = CreateCanvas();
            GameObject tutorialRoot = CreateTutorialRoot(canvas.transform, out TutorialReferences refs);
            GameObject bossSelectionRoot = CreateBossSelection();

            GameObject controllerObject = new("TutorialSceneController");
            TutorialSceneController controller = controllerObject.AddComponent<TutorialSceneController>();
            ConfigureController(controller, tutorialRoot, bossSelectionRoot, refs);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings();
            UpdateTitleSceneTarget();

            Selection.activeGameObject = controllerObject;
            Debug.Log($"새 튜토리얼 씬을 생성했습니다: {ScenePath}");
        }

        private static void CreateCamera()
        {
            GameObject cameraObject = new("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.055f, 0.06f, 0.075f);
            camera.orthographic = true;
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
        }

        private static void CreateEventSystem()
        {
            GameObject eventSystem = new("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }

        private static Canvas CreateCanvas()
        {
            GameObject canvasObject = new("Canvas");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        private static GameObject CreateTutorialRoot(Transform parent, out TutorialReferences refs)
        {
            GameObject root = CreatePanel("TutorialRoot", parent, new Color(0.055f, 0.06f, 0.075f, 1f));

            TMP_Text title = CreateText("Title", root.transform, "조작 튜토리얼", 48, TextAlignmentOptions.Center);
            SetRect(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -60f), new Vector2(900f, 70f));

            TMP_Text step = CreateText("StepText", root.transform, "1 / 2", 24, TextAlignmentOptions.Center);
            SetRect(step.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -125f), new Vector2(300f, 45f));

            TMP_Text quest = CreateText("QuestText", root.transform, "Quest", 34, TextAlignmentOptions.Center);
            SetRect(quest.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -180f), new Vector2(1000f, 60f));

            GameObject playAreaObject = CreatePanel("PlayArea", root.transform, new Color(0.11f, 0.12f, 0.15f, 1f));
            RectTransform playArea = playAreaObject.GetComponent<RectTransform>();
            SetRect(playArea, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -20f), new Vector2(900f, 540f));
            Outline playOutline = playAreaObject.AddComponent<Outline>();
            playOutline.effectColor = new Color(0.45f, 0.48f, 0.55f);
            playOutline.effectDistance = new Vector2(2f, -2f);

            RectTransform destination = CreateIcon("Destination", playArea, new Color(0.25f, 0.75f, 0.45f), "목표");
            RectTransform item = CreateIcon("Item", playArea, new Color(0.95f, 0.7f, 0.2f), "아이템");
            RectTransform player = CreateIcon("Player", playArea, new Color(0.35f, 0.65f, 1f), "플레이어");

            TMP_Text guide = CreateText("GuideText", root.transform, "안내", 28, TextAlignmentOptions.Center);
            SetRect(guide.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 70f), new Vector2(1100f, 60f));

            refs = new TutorialReferences(step, quest, guide, playArea, player, destination, item);
            return root;
        }

        private static GameObject CreateBossSelection()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Chahn/03.Prefabs/BossSelect.prefab");
            if (prefab != null)
            {
                // BossSelect는 자체 Canvas를 가지고 있으므로 다른 Canvas의 자식으로 만들지 않습니다.
                GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                instance.name = "BossSelectionRoot";
                instance.SetActive(false);
                return instance;
            }

            GameObject fallbackCanvasObject = new("BossSelectionFallbackCanvas");
            Canvas fallbackCanvas = fallbackCanvasObject.AddComponent<Canvas>();
            fallbackCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            fallbackCanvasObject.AddComponent<CanvasScaler>();
            fallbackCanvasObject.AddComponent<GraphicRaycaster>();

            GameObject fallback = CreatePanel("BossSelectionRoot", fallbackCanvas.transform,
                new Color(0.055f, 0.06f, 0.075f, 1f));
            TMP_Text text = CreateText("MissingBossSelection", fallback.transform,
                "튜토리얼 완료\nBossSelect 프리팹을 연결해 주세요.", 38, TextAlignmentOptions.Center);
            Stretch(text.rectTransform);
            fallback.SetActive(false);
            return fallback;
        }

        private static void ConfigureController(
            TutorialSceneController controller,
            GameObject tutorialRoot,
            GameObject bossSelectionRoot,
            TutorialReferences refs)
        {
            SerializedObject serialized = new(controller);
            SerializedProperty steps = serialized.FindProperty("tutorialSteps");
            steps.arraySize = 2;
            steps.GetArrayElementAtIndex(0).objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<TutorialDataSO>("Assets/PJW/0.0Code/Tutorial/TutorialData/0Tutorial.asset");
            steps.GetArrayElementAtIndex(1).objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<TutorialDataSO>("Assets/PJW/0.0Code/Tutorial/TutorialData/1Tutorial.asset");

            serialized.FindProperty("tutorialRoot").objectReferenceValue = tutorialRoot;
            serialized.FindProperty("stepText").objectReferenceValue = refs.Step;
            serialized.FindProperty("questText").objectReferenceValue = refs.Quest;
            serialized.FindProperty("guideText").objectReferenceValue = refs.Guide;
            serialized.FindProperty("playArea").objectReferenceValue = refs.PlayArea;
            serialized.FindProperty("playerIcon").objectReferenceValue = refs.Player;
            serialized.FindProperty("destinationIcon").objectReferenceValue = refs.Destination;
            serialized.FindProperty("itemIcon").objectReferenceValue = refs.Item;
            serialized.FindProperty("bossSelectionRoot").objectReferenceValue = bossSelectionRoot;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AddSceneToBuildSettings()
        {
            List<EditorBuildSettingsScene> scenes = new(EditorBuildSettings.scenes);
            scenes.RemoveAll(scene => scene.path == ScenePath || scene.path.EndsWith("KeyTutoScene.unity"));
            scenes.Insert(Mathf.Min(1, scenes.Count), new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        private static void UpdateTitleSceneTarget()
        {
            Scene titleScene = EditorSceneManager.OpenScene(
                "Assets/Chahn/01.Scenes/StageScenes/TitleScene(0).unity", OpenSceneMode.Additive);

            foreach (GameObject root in titleScene.GetRootGameObjects())
            {
                TitleMenuUI titleMenu = root.GetComponentInChildren<TitleMenuUI>(true);
                if (titleMenu == null)
                    continue;

                SerializedObject serialized = new(titleMenu);
                serialized.FindProperty("tutorialSceneName").stringValue = "TutorialScene(1)";
                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorSceneManager.MarkSceneDirty(titleScene);
                break;
            }

            EditorSceneManager.SaveScene(titleScene);
            EditorSceneManager.CloseScene(titleScene, true);
        }

        private static GameObject CreatePanel(string name, Transform parent, Color color)
        {
            GameObject gameObject = new(name, typeof(RectTransform), typeof(Image));
            gameObject.transform.SetParent(parent, false);
            Stretch(gameObject.GetComponent<RectTransform>());
            gameObject.GetComponent<Image>().color = color;
            return gameObject;
        }

        private static TMP_Text CreateText(string name, Transform parent, string value, int size, TextAlignmentOptions alignment)
        {
            GameObject gameObject = new(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            gameObject.transform.SetParent(parent, false);
            TextMeshProUGUI text = gameObject.GetComponent<TextMeshProUGUI>();
            TMP_FontAsset koreanFont = AssetDatabase
                .LoadAllAssetsAtPath("Assets/Key/07.Font/Mulmaru SDF.asset")
                .OfType<TMP_FontAsset>()
                .FirstOrDefault();
            if (koreanFont != null)
                text.font = koreanFont;
            text.text = value;
            text.fontSize = size;
            text.color = Color.white;
            text.alignment = alignment;
            return text;
        }

        private static RectTransform CreateIcon(string name, Transform parent, Color color, string label)
        {
            GameObject iconObject = new(name, typeof(RectTransform), typeof(Image));
            iconObject.transform.SetParent(parent, false);
            RectTransform rect = iconObject.GetComponent<RectTransform>();
            SetRect(rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(90f, 90f));
            iconObject.GetComponent<Image>().color = color;

            TMP_Text text = CreateText("Label", iconObject.transform, label, 18, TextAlignmentOptions.Center);
            Stretch(text.rectTransform);
            return rect;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private readonly struct TutorialReferences
        {
            public readonly TMP_Text Step;
            public readonly TMP_Text Quest;
            public readonly TMP_Text Guide;
            public readonly RectTransform PlayArea;
            public readonly RectTransform Player;
            public readonly RectTransform Destination;
            public readonly RectTransform Item;

            public TutorialReferences(TMP_Text step, TMP_Text quest, TMP_Text guide, RectTransform playArea,
                RectTransform player, RectTransform destination, RectTransform item)
            {
                Step = step;
                Quest = quest;
                Guide = guide;
                PlayArea = playArea;
                Player = player;
                Destination = destination;
                Item = item;
            }
        }
    }
}
#endif
