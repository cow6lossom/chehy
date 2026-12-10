#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Chahn._00.Scripts.BattleFeedback;
using Chahn._00.Scripts.BattleHUD;
using Chahn._00.Scripts.SnailBride;
using WSH._01.Scripts.SnailBride;
using WSH._01.Scripts.SnailBride.Bachelor;

namespace Chahn.Editor
{
    public static class SnailBrideStageContextConfigurator
    {
        [MenuItem("Tools/Chahn/Configure Snail Bride Stage Context")]
        public static void Configure()
        {
            Scene scene = SceneManager.GetActiveScene();
            const string borderPrefabPath = "Assets/Chahn/03.Prefabs/BattleFieldBorders.prefab";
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

            ConfigureCombatPresentation(scene, snailBride);

            if (FindSceneObject(scene, "BattleFieldBorders") == null)
            {
                GameObject borderPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(borderPrefabPath);
                if (borderPrefab != null)
                {
                    GameObject borderInstance =
                        PrefabUtility.InstantiatePrefab(borderPrefab, scene) as GameObject;
                    if (borderInstance != null)
                        Undo.RegisterCreatedObjectUndo(borderInstance, "Add Battle Field Borders");
                }
            }

            EditorUtility.SetDirty(context);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            Debug.Log("[SnailBrideStageContext] PlayerSpawnPoint와 SnailBrde 초기화 참조를 연결했습니다.");
        }

        private static void ConfigureCombatPresentation(Scene scene, SnailBride snailBride)
        {
            Camera mainCamera = FindSceneComponent<Camera>(scene);
            if (mainCamera == null)
            {
                Debug.LogWarning("[SnailBrideStageContext] Main Camera를 찾지 못해 전투 연출을 연결하지 못했습니다.");
                return;
            }

            BossCombatPresentation presentation =
                mainCamera.GetComponent<BossCombatPresentation>();
            if (presentation == null)
                presentation = Undo.AddComponent<BossCombatPresentation>(mainCamera.gameObject);

            SnailBrideHealth health = snailBride.GetComponentInChildren<SnailBrideHealth>(true);
            Animator animator = snailBride.GetComponent<Animator>();
            SpriteRenderer renderer = snailBride.GetComponent<SpriteRenderer>();
            Bachelor[] bachelors = snailBride.GetComponentsInChildren<Bachelor>(true);
            BachelorMovement[] bachelorMovements =
                snailBride.GetComponentsInChildren<BachelorMovement>(true);

            SerializedObject serializedPresentation = new SerializedObject(presentation);

            // 우렁각시는 AbstractBoss를 상속하지 않으므로 전용 폴백 참조를 직접 연결한다.
            serializedPresentation.FindProperty("boss").objectReferenceValue = null;
            serializedPresentation.FindProperty("cameraBossTarget").objectReferenceValue = snailBride.transform;
            serializedPresentation.FindProperty("bossDamageSource").objectReferenceValue = health;
            serializedPresentation.FindProperty("bossCombatBehaviour").objectReferenceValue = snailBride;
            SerializedProperty additionalBehaviours =
                serializedPresentation.FindProperty("introAdditionalCombatBehaviours");
            additionalBehaviours.arraySize = bachelors.Length + bachelorMovements.Length;
            for (int i = 0; i < bachelors.Length; i++)
                additionalBehaviours.GetArrayElementAtIndex(i).objectReferenceValue = bachelors[i];
            for (int i = 0; i < bachelorMovements.Length; i++)
            {
                additionalBehaviours.GetArrayElementAtIndex(bachelors.Length + i).objectReferenceValue =
                    bachelorMovements[i];
            }

            SerializedProperty additionalAnimators =
                serializedPresentation.FindProperty("introAdditionalIdleAnimators");
            additionalAnimators.arraySize = bachelors.Length;
            for (int i = 0; i < bachelors.Length; i++)
            {
                additionalAnimators.GetArrayElementAtIndex(i).objectReferenceValue =
                    bachelors[i].GetComponent<Animator>();
            }
            serializedPresentation.FindProperty("introAdditionalIdleAnimationState").stringValue = "Idle";
            serializedPresentation.FindProperty("introAdditionalMovingAnimationBool").stringValue = "IsMoving";
            serializedPresentation.FindProperty("bossRevealRenderer").objectReferenceValue = renderer;
            serializedPresentation.FindProperty("bossAnimator").objectReferenceValue = animator;

            // 1페이즈 손짓을 인트로 미리보기로 사용하고 종료 후 대기 자세로 복귀한다.
            serializedPresentation.FindProperty("playBattleIntro").boolValue = true;
            serializedPresentation.FindProperty("bossPreviewAnimationState").stringValue = "P1_HandSignal";
            serializedPresentation.FindProperty("bossPreviewAnimationBool").stringValue = string.Empty;
            SerializedProperty preservedBools =
                serializedPresentation.FindProperty("bossPreviewPreservedBools");
            preservedBools.arraySize = 1;
            preservedBools.GetArrayElementAtIndex(0).stringValue = "Phase2";
            serializedPresentation.FindProperty("bossIdleAnimationState").stringValue = "P1_Idle";

            // 큰 실루엣을 온전히 담되 팥쥐보다 조금 느리고 묵직하게 카메라가 반응한다.
            serializedPresentation.FindProperty("bossFocusOffset").vector2Value = new Vector2(0f, 0.2f);
            serializedPresentation.FindProperty("bossFocusZoom").floatValue = 3.8f;
            serializedPresentation.FindProperty("bossFocusPadding").floatValue = 0.55f;
            serializedPresentation.FindProperty("bossFocusDuration").floatValue = 0.8f;
            serializedPresentation.FindProperty("beforeBossAnimationDelay").floatValue = 0.8f;
            serializedPresentation.FindProperty("afterBossAnimationDelay").floatValue = 0.8f;
            serializedPresentation.FindProperty("bossAnimationMaximumWait").floatValue = 4.5f;
            serializedPresentation.FindProperty("playerReturnZoom").floatValue = 5.2f;
            serializedPresentation.FindProperty("returnToPlayerDuration").floatValue = 0.55f;
            serializedPresentation.FindProperty("beforeCombatDelay").floatValue = 0.8f;
            serializedPresentation.FindProperty("combatFramingDuration").floatValue = 0.85f;

            serializedPresentation.FindProperty("bossScreenWeight").floatValue = 0.5f;
            serializedPresentation.FindProperty("useManualCombatZoom").boolValue = true;
            serializedPresentation.FindProperty("openingBachelorShakeWindow").floatValue = 0f;
            serializedPresentation.FindProperty("manualCombatZoom").floatValue = 6f;
            serializedPresentation.FindProperty("followSharpness").floatValue = 5.2f;
            serializedPresentation.FindProperty("movementLookAheadTime").floatValue = 0.12f;
            serializedPresentation.FindProperty("maximumMovementLookAhead").floatValue = 0.55f;
            serializedPresentation.FindProperty("framingPadding").floatValue = 1.1f;
            serializedPresentation.FindProperty("combatFramingOffset").vector2Value = new Vector2(0f, -0.4f);
            serializedPresentation.FindProperty("minimumZoom").floatValue = 5.2f;
            serializedPresentation.FindProperty("maximumZoom").floatValue = 8.2f;
            serializedPresentation.FindProperty("zoomPerDistance").floatValue = 0.18f;
            serializedPresentation.FindProperty("zoomSharpness").floatValue = 4f;
            serializedPresentation.FindProperty("zoomDeadZone").floatValue = 0.15f;
            serializedPresentation.FindProperty("zoomInSharpness").floatValue = 2.4f;
            serializedPresentation.FindProperty("zoomOutSharpness").floatValue = 5.2f;
            serializedPresentation.FindProperty("keepCombatantsFullyVisible").boolValue = true;

            serializedPresentation.FindProperty("attackShakeStrength").floatValue = 0.12f;
            serializedPresentation.FindProperty("attackShakeDuration").floatValue = 0.12f;
            serializedPresentation.FindProperty("damagedShakeStrength").floatValue = 0.3f;
            serializedPresentation.FindProperty("damagedShakeDuration").floatValue = 0.24f;
            serializedPresentation.FindProperty("repeatedDamagedShakeStrengthMultiplier").floatValue = 0.45f;
            serializedPresentation.FindProperty("repeatedDamagedShakeDurationMultiplier").floatValue = 0.55f;
            serializedPresentation.FindProperty("damagedShakeCooldown").floatValue = 0.18f;
            serializedPresentation.FindProperty("enableSlashVfx").boolValue = true;
            // 연속 피격으로 전역 시간이 반복 정지하는지 확인하기 위해 우렁각시 씬에서는 잠시 비활성화한다.
            serializedPresentation.FindProperty("attackHitStop").floatValue = 0f;
            serializedPresentation.FindProperty("damagedHitStop").floatValue = 0f;
            serializedPresentation.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(presentation);

            foreach (Bachelor bachelor in bachelors)
            {
                BachelorFacingController facingController =
                    bachelor.GetComponent<BachelorFacingController>();
                if (facingController == null)
                    facingController = Undo.AddComponent<BachelorFacingController>(bachelor.gameObject);

                BachelorMovement bachelorMovement =
                    bachelor.GetComponentInChildren<BachelorMovement>(true);
                SpriteRenderer bachelorRenderer =
                    bachelor.GetComponentInChildren<SpriteRenderer>(true);
                SerializedObject serializedFacing = new SerializedObject(facingController);
                serializedFacing.FindProperty("movement").objectReferenceValue = bachelorMovement;
                serializedFacing.FindProperty("targetRenderer").objectReferenceValue = bachelorRenderer;
                serializedFacing.FindProperty("facesLeftByDefault").boolValue = true;
                serializedFacing.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(facingController);

                BachelorWorldHealthBar healthBar = bachelor.GetComponent<BachelorWorldHealthBar>();
                if (healthBar == null)
                    healthBar = Undo.AddComponent<BachelorWorldHealthBar>(bachelor.gameObject);

                BachelorHealth bachelorHealth = bachelor.GetComponentInChildren<BachelorHealth>(true);
                SerializedObject serializedHealthBar = new SerializedObject(healthBar);
                serializedHealthBar.FindProperty("targetHealth").objectReferenceValue = bachelorHealth;
                serializedHealthBar.FindProperty("worldOffset").vector3Value = new Vector3(0f, 1.15f, 0f);
                serializedHealthBar.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(healthBar);
            }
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
