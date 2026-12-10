#if UNITY_EDITOR
using Chahn._00.Scripts.Inventory;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class InventorySystemPrefabBuilder
{
    private const string SourceScenePath = "Assets/YMH/test.unity";
    private const string InventoryPrefabPath = "Assets/Chahn/03.Prefabs/InventorySystem.prefab";
    private const string PlaySystemPrefabPath = "Assets/Chahn/03.Prefabs/PlaySystem(각 씬 마다 가지고 있는).prefab";

    [InitializeOnLoadMethod]
    private static void BuildOnceAfterCompile()
    {
        EditorApplication.delayCall += () =>
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(InventoryPrefabPath) != null)
                return;

            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorApplication.playModeStateChanged += HandlePlayModeStateChanged;
                EditorApplication.isPlaying = false;
                return;
            }

            Build();
        };
    }

    private static void HandlePlayModeStateChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredEditMode)
            return;

        EditorApplication.playModeStateChanged -= HandlePlayModeStateChanged;
        EditorApplication.delayCall += () =>
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(InventoryPrefabPath) == null)
                Build();
        };
    }

    [MenuItem("Tools/Chahn/Build Inventory System")]
    public static void Build()
    {
        Scene sourceScene = EditorSceneManager.OpenScene(SourceScenePath, OpenSceneMode.Additive);

        try
        {
            GameObject canvas = FindRoot(sourceScene, "Canvas");
            GameObject inventoryUIRoot = FindRoot(sourceScene, "Inven UI");
            GameObject equipControllerRoot = FindRoot(sourceScene, "Equip Controller");
            GameObject inventorySlotsRoot = FindRoot(sourceScene, "PassiveInfoPannel");
            GameObject equippedSlotsRoot = FindRoot(sourceScene, "NormalEquippedUI");

            GameObject inventorySystem = new GameObject("InventorySystem");
            SceneManager.MoveGameObjectToScene(inventorySystem, sourceScene);

            canvas.transform.SetParent(inventorySystem.transform, true);
            inventoryUIRoot.transform.SetParent(inventorySystem.transform, true);
            equipControllerRoot.transform.SetParent(inventorySystem.transform, true);
            inventorySlotsRoot.transform.SetParent(inventorySystem.transform, true);
            equippedSlotsRoot.transform.SetParent(inventorySystem.transform, true);

            ClearScenePassiveManagerReferences(inventorySystem);

            InventoryUI inventoryUI = inventorySystem.GetComponentInChildren<InventoryUI>(true);
            if (inventoryUI == null)
                throw new MissingComponentException("원본 씬에서 InventoryUI를 찾지 못했습니다.");

            InventorySceneConnector connector = inventorySystem.AddComponent<InventorySceneConnector>();
            SerializedObject connectorSerialized = new SerializedObject(connector);
            connectorSerialized.FindProperty("inventoryUI").objectReferenceValue = inventoryUI;
            connectorSerialized.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(inventorySystem, InventoryPrefabPath);
            AddToPlaySystemPrefab();

            Debug.Log("InventorySystem 프리팹 생성 및 PlaySystem 연결을 완료했습니다.");
        }
        finally
        {
            EditorSceneManager.CloseScene(sourceScene, true);
        }
    }

    private static void AddToPlaySystemPrefab()
    {
        GameObject playSystemRoot = PrefabUtility.LoadPrefabContents(PlaySystemPrefabPath);

        try
        {
            Transform oldInventory = playSystemRoot.transform.Find("InventorySystem");
            if (oldInventory != null)
                Object.DestroyImmediate(oldInventory.gameObject);

            GameObject inventoryPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(InventoryPrefabPath);
            GameObject inventoryInstance = PrefabUtility.InstantiatePrefab(inventoryPrefab) as GameObject;
            inventoryInstance.transform.SetParent(playSystemRoot.transform, false);

            Stage stage = playSystemRoot.GetComponentInChildren<Stage>(true);
            InventorySceneConnector connector = inventoryInstance.GetComponent<InventorySceneConnector>();

            if (stage == null || connector == null)
                throw new MissingComponentException("PlaySystem의 Stage 또는 InventorySceneConnector를 찾지 못했습니다.");

            SerializedObject connectorSerialized = new SerializedObject(connector);
            connectorSerialized.FindProperty("stage").objectReferenceValue = stage;
            connectorSerialized.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(playSystemRoot, PlaySystemPrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(playSystemRoot);
        }
    }

    private static void ClearScenePassiveManagerReferences(GameObject inventorySystem)
    {
        ClearReference(inventorySystem.GetComponentInChildren<PassiveEquipController>(true), "_passiveManager");
        ClearReference(inventorySystem.GetComponentInChildren<PassiveInventorySlotUI>(true), "_passiveManager");
        ClearReference(inventorySystem.GetComponentInChildren<PassiveEquippedSlotUI>(true), "_passiveManager");
        ClearReference(inventorySystem.GetComponentInChildren<PassiveInfoUI>(true), "_passiveManager");
    }

    private static void ClearReference(Object target, string propertyName)
    {
        if (target == null)
            return;

        SerializedObject serializedObject = new SerializedObject(target);
        serializedObject.FindProperty(propertyName).objectReferenceValue = null;
        serializedObject.ApplyModifiedPropertiesWithoutUndo();
    }

    private static GameObject FindRoot(Scene scene, string objectName)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == objectName)
                return root;
        }

        throw new MissingReferenceException($"{SourceScenePath}에서 루트 오브젝트 '{objectName}'을 찾지 못했습니다.");
    }
}
#endif
