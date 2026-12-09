#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using WSH._01.Scripts.SnailBride;

namespace Chahn.Editor
{
    public static class SnailBrideStageContextConfigurator
    {
        [MenuItem("Tools/Chahn/Configure Snail Bride Stage Context")]
        public static void Configure()
        {
            Scene scene = SceneManager.GetActiveScene();
            GameObject stageObject = FindSceneObject(scene, "Stage");
            SnailBride snailBride = FindSceneComponent<SnailBride>(scene);

            if (stageObject == null || snailBride == null)
            {
                Debug.LogError("[SnailBrideStageContext] Stage 또는 SnailBrde를 찾지 못했습니다.");
                return;
            }

            StageSceneContext context = stageObject.GetComponent<StageSceneContext>();
            if (context == null)
                context = Undo.AddComponent<StageSceneContext>(stageObject);

            Transform spawnPoint = stageObject.transform.Find("PlayerSpawnPoint");
            if (spawnPoint == null)
            {
                GameObject spawnObject = new GameObject("PlayerSpawnPoint");
                Undo.RegisterCreatedObjectUndo(spawnObject, "Create Player Spawn Point");
                spawnPoint = spawnObject.transform;
                spawnPoint.SetParent(stageObject.transform, false);
            }

            GameObject testPlayer = FindSceneObject(scene, "Player v2");
            GameObject lectern = FindSceneObject(scene, "Lectern");

            if (testPlayer != null)
            {
                spawnPoint.SetPositionAndRotation(
                    testPlayer.transform.position,
                    testPlayer.transform.rotation);
            }
            else if (lectern != null)
            {
                spawnPoint.position = lectern.transform.position + new Vector3(3.3f, 1f, 0f);
                spawnPoint.rotation = Quaternion.identity;
            }

            SerializedObject serializedContext = new SerializedObject(context);
            serializedContext.FindProperty("playerSpawnPoint").objectReferenceValue = spawnPoint;
            serializedContext.FindProperty("playerTransformReceiver").objectReferenceValue = snailBride;
            serializedContext.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(context);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            Debug.Log("[SnailBrideStageContext] PlayerSpawnPoint와 SnailBrde 초기화 참조를 연결했습니다.");
        }

        private static GameObject FindSceneObject(Scene scene, string objectName)
        {
            return scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                .FirstOrDefault(transform => transform.name == objectName)
                ?.gameObject;
        }

        private static T FindSceneComponent<T>(Scene scene) where T : Component
        {
            return scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<T>(true))
                .FirstOrDefault();
        }
    }
}
#endif
