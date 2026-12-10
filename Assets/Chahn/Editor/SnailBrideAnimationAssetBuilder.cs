#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Chahn._00.Scripts.SnailBride;
using WSH._01.Scripts.SnailBride;
using WSH._01.Scripts.SnailBride.Bachelor;

namespace Chahn.Editor
{
    public static class SnailBrideAnimationAssetBuilder
    {
        private const string SpriteRoot = "Assets/Chahn/05.Sprites/SnailBride";
        private const string OutputRoot = "Assets/Chahn/06.Animations/02.SnailBride";
        private const string PrefabPath = "Assets/WSH/02.Prefab/SnailBrde.prefab";

        private const string BachelorSheet = SpriteRoot + "/chongak-Sheet.png";
        private const string PhaseOneSheet = SpriteRoot + "/realbossw-Sheet (1).png";
        private const string PhaseTwoSheet = SpriteRoot + "/realboss-Sheet.png";
        private const string CutsceneSheet = SpriteRoot + "/realbossw-Sheet.png";
        private const float CombatCharacterScale = 1.6f;

        [MenuItem("Tools/Chahn/Build Snail Bride Animations")]
        public static void Build()
        {
            EnsureFolders();

            Dictionary<string, Sprite> bachelorSprites = LoadSprites(BachelorSheet);
            Dictionary<string, Sprite> phaseOneSprites = LoadSprites(PhaseOneSheet);
            Dictionary<string, Sprite> phaseTwoSprites = LoadSprites(PhaseTwoSheet);
            Dictionary<string, Sprite> cutsceneSprites = LoadSprites(CutsceneSheet);

            Dictionary<string, AnimationClip> bachelorClips = BuildBachelorClips(bachelorSprites);
            Dictionary<string, AnimationClip> phaseOneClips = BuildPhaseOneClips(phaseOneSprites);
            Dictionary<string, AnimationClip> phaseTwoClips = BuildPhaseTwoClips(phaseTwoSprites);
            AnimationClip cutsceneClip = CreateClip(
                OutputRoot + "/Cutscene/SnailBride_Cutscene.anim",
                Frames(cutsceneSprites, "realbossw-Sheet", 0, 50),
                10f,
                false);

            AnimatorController bachelorController = BuildBachelorController(bachelorClips);
            AnimatorController snailController = BuildSnailBrideController(phaseOneClips, phaseTwoClips);
            BuildDustController(phaseTwoClips["SnailBride_P2_SpinDust"]);
            BuildCutsceneController(cutsceneClip);

            ConfigurePrefab(bachelorController, snailController, bachelorSprites, phaseOneSprites);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[SnailBrideAnimationAssetBuilder] Animation clips, controllers, and prefab Animator references were created successfully.");
        }

        private static Dictionary<string, AnimationClip> BuildBachelorClips(
            IReadOnlyDictionary<string, Sprite> sprites)
        {
            string folder = OutputRoot + "/Bachelor";
            return new Dictionary<string, AnimationClip>
            {
                ["Bachelor_Idle"] = CreateClip(folder + "/Bachelor_Idle.anim", Frames(sprites, "chongak-Sheet", 0, 5), 8f, true),
                ["Bachelor_Walk"] = CreateClip(folder + "/Bachelor_Walk.anim", Frames(sprites, "chongak-Sheet", 6, 11), 10f, true),
                ["Bachelor_NormalAttack"] = CreateClip(folder + "/Bachelor_NormalAttack.anim", Frames(sprites, "chongak-Sheet", 12, 21), 12f, false),
                ["Bachelor_ChargeReady"] = CreateClip(folder + "/Bachelor_ChargeReady.anim", Frames(sprites, "chongak-Sheet", 22, 23), 8f, false),
                ["Bachelor_Charge"] = CreateClip(folder + "/Bachelor_Charge.anim", Frames(sprites, "chongak-Sheet", 24, 27), 12f, true),
                ["Bachelor_Stun"] = CreateClip(folder + "/Bachelor_Stun.anim", Frames(sprites, "chongak-Sheet", 28, 33), 8f, true),
                ["Bachelor_Recover"] = CreateClip(folder + "/Bachelor_Recover.anim", Frames(sprites, "chongak-Sheet", 34, 39), 10f, false),
                ["Bachelor_Death"] = CreateClip(folder + "/Bachelor_Death.anim", Frames(sprites, "chongak-Sheet", 40, 47), 10f, false)
            };
        }

        private static Dictionary<string, AnimationClip> BuildPhaseOneClips(
            IReadOnlyDictionary<string, Sprite> sprites)
        {
            string folder = OutputRoot + "/Phase1";
            return new Dictionary<string, AnimationClip>
            {
                ["SnailBride_P1_Idle"] = CreateClip(folder + "/SnailBride_P1_Idle.anim", Frames(sprites, "realbossw-Sheet (1)", 0, 6), 8f, true),
                ["SnailBride_P1_Protect"] = CreateClip(folder + "/SnailBride_P1_Protect.anim", Frames(sprites, "realbossw-Sheet (1)", 7, 14), 10f, true),
                ["SnailBride_P1_HandReady"] = CreateClip(folder + "/SnailBride_P1_HandReady.anim", Frames(sprites, "realbossw-Sheet (1)", 15, 18), 10f, false),
                ["SnailBride_P1_HandActivate"] = CreateClip(folder + "/SnailBride_P1_HandActivate.anim", Frames(sprites, "realbossw-Sheet (1)", 19, 23), 10f, false),
                ["SnailBride_P1_HandSignal"] = CreateClip(folder + "/SnailBride_P1_HandSignal.anim", Frames(sprites, "realbossw-Sheet (1)", 24, 28), 10f, false),
                ["SnailBride_P1_HandSkill"] = CreateClip(folder + "/SnailBride_P1_HandSkill.anim", Frames(sprites, "realbossw-Sheet (1)", 15, 28), 10f, false)
            };
        }

        private static Dictionary<string, AnimationClip> BuildPhaseTwoClips(
            IReadOnlyDictionary<string, Sprite> sprites)
        {
            string folder = OutputRoot + "/Phase2";
            return new Dictionary<string, AnimationClip>
            {
                ["SnailBride_P2_Idle"] = CreateClip(folder + "/SnailBride_P2_Idle.anim", Frames(sprites, "realboss-Sheet", 0, 4), 8f, true),
                ["SnailBride_P2_Walk"] = CreateClip(folder + "/SnailBride_P2_Walk.anim", Frames(sprites, "realboss-Sheet", 5, 10), 10f, true),
                ["SnailBride_P2_Transform"] = CreateClip(folder + "/SnailBride_P2_Transform.anim", Frames(sprites, "realboss-Sheet", 11, 17), 10f, false),
                ["SnailBride_P2_SpinPrepare"] = CreateClip(folder + "/SnailBride_P2_SpinPrepare.anim", Frames(sprites, "realboss-Sheet", 18, 20), 10f, false),
                ["SnailBride_P2_RushLoop"] = CreateClip(folder + "/SnailBride_P2_RushLoop.anim", Frames(sprites, "realboss-Sheet", 21, 23), 12f, true),
                ["SnailBride_P2_RushPrepare"] = CreateClip(folder + "/SnailBride_P2_RushPrepare.anim", Frames(sprites, "realboss-Sheet", 24, 27), 10f, false),
                ["SnailBride_P2_RushRecover"] = CreateClip(folder + "/SnailBride_P2_RushRecover.anim", Frames(sprites, "realboss-Sheet", 28, 30), 10f, false),
                ["SnailBride_P2_SpinLoop"] = CreateClip(folder + "/SnailBride_P2_SpinLoop.anim", Frames(sprites, "realboss-Sheet", 31, 33), 12f, true),
                ["SnailBride_P2_SpinDust"] = CreateClip(folder + "/SnailBride_P2_SpinDust.anim", Frames(sprites, "realboss-Sheet", 34, 37), 12f, true),
                ["SnailBride_P2_RollSkill"] = CreateClip(folder + "/SnailBride_P2_RollSkill.anim", Frames(sprites, "realboss-Sheet", 24, 30), 10f, false),
                ["SnailBride_P2_SpinSkill"] = CreateClip(folder + "/SnailBride_P2_SpinSkill.anim", Frames(sprites, "realboss-Sheet", 18, 23), 10f, false)
            };
        }

        private static AnimatorController BuildBachelorController(
            IReadOnlyDictionary<string, AnimationClip> clips)
        {
            string path = OutputRoot + "/Bachelor/BachelorAnimator.controller";
            AnimatorController controller = CreateFreshController(path);
            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;

            AnimatorState idle = AddState(stateMachine, "Idle", clips["Bachelor_Idle"]);
            AnimatorState walk = AddState(stateMachine, "Walk", clips["Bachelor_Walk"]);
            AnimatorState normalAttack = AddState(stateMachine, "NormalAttack", clips["Bachelor_NormalAttack"]);
            AnimatorState chargeReady = AddState(stateMachine, "ChargeReady", clips["Bachelor_ChargeReady"]);
            AnimatorState charge = AddState(stateMachine, "Charge", clips["Bachelor_Charge"]);
            AnimatorState stun = AddState(stateMachine, "Stun", clips["Bachelor_Stun"]);
            AnimatorState recover = AddState(stateMachine, "Recover", clips["Bachelor_Recover"]);
            AnimatorState death = AddState(stateMachine, "Death", clips["Bachelor_Death"]);
            stateMachine.defaultState = idle;

            AddBool(controller, "IsMoving");
            AddTrigger(controller, "NormalAttack");
            AddTrigger(controller, "ChargeReady");
            AddBool(controller, "Charge");
            AddBool(controller, "Stun");
            AddTrigger(controller, "Recover");
            AddTrigger(controller, "Death");

            // 이동 전이는 Idle/Walk 사이에서만 처리한다.
            // Any State에서 이동 전이를 만들면 공격 중에도 Idle/Walk가 끼어들어
            // 공격 애니메이션이 중간에 잘릴 수 있다.
            AddDirectTransition(idle, walk, "IsMoving", AnimatorConditionMode.If);
            AddDirectTransition(walk, idle, "IsMoving", AnimatorConditionMode.IfNot);

            AddAnyStateTransition(stateMachine, normalAttack, "NormalAttack", AnimatorConditionMode.If);
            AddAnyStateTransition(stateMachine, chargeReady, "ChargeReady", AnimatorConditionMode.If);
            AddAnyStateTransition(stateMachine, charge, "Charge", AnimatorConditionMode.If);
            AddAnyStateTransition(stateMachine, stun, "Stun", AnimatorConditionMode.If);
            AddAnyStateTransition(stateMachine, recover, "Recover", AnimatorConditionMode.If);
            AddAnyStateTransition(stateMachine, death, "Death", AnimatorConditionMode.If);

            AddExitTimeTransition(normalAttack, idle);
            AddExitTimeTransition(chargeReady, idle);
            AddDirectTransition(charge, idle, "Charge", AnimatorConditionMode.IfNot);
            AddDirectTransition(stun, idle, "Stun", AnimatorConditionMode.IfNot);
            AddExitTimeTransition(recover, idle);

            return controller;
        }

        private static AnimatorController BuildSnailBrideController(
            IReadOnlyDictionary<string, AnimationClip> phaseOne,
            IReadOnlyDictionary<string, AnimationClip> phaseTwo)
        {
            string path = OutputRoot + "/SnailBrideAnimator.controller";
            AnimatorController controller = CreateFreshController(path);
            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;

            AnimatorState p1Idle = AddState(stateMachine, "P1_Idle", phaseOne["SnailBride_P1_Idle"]);
            AddState(stateMachine, "P1_Protect", phaseOne["SnailBride_P1_Protect"]);
            AddState(stateMachine, "P1_HandReady", phaseOne["SnailBride_P1_HandReady"]);
            AddState(stateMachine, "P1_HandActivate", phaseOne["SnailBride_P1_HandActivate"]);
            AddState(stateMachine, "P1_HandSignal", phaseOne["SnailBride_P1_HandSignal"]);
            AnimatorState oneSkill = AddState(stateMachine, "P1_HandSkill", phaseOne["SnailBride_P1_HandSkill"]);

            AnimatorState p2Idle = AddState(stateMachine, "P2_Idle", phaseTwo["SnailBride_P2_Idle"]);
            AnimatorState p2Walk = AddState(stateMachine, "P2_Walk", phaseTwo["SnailBride_P2_Walk"]);
            AnimatorState transform = AddState(stateMachine, "P2_Transform", phaseTwo["SnailBride_P2_Transform"]);
            AddState(stateMachine, "P2_SpinPrepare", phaseTwo["SnailBride_P2_SpinPrepare"]);
            AddState(stateMachine, "P2_RushLoop", phaseTwo["SnailBride_P2_RushLoop"]);
            AddState(stateMachine, "P2_RushPrepare", phaseTwo["SnailBride_P2_RushPrepare"]);
            AddState(stateMachine, "P2_RushRecover", phaseTwo["SnailBride_P2_RushRecover"]);
            AddState(stateMachine, "P2_SpinLoop", phaseTwo["SnailBride_P2_SpinLoop"]);
            AnimatorState rollSkill = AddState(stateMachine, "P2_RollSkill", phaseTwo["SnailBride_P2_RollSkill"]);
            AnimatorState spinSkill = AddState(stateMachine, "P2_SpinSkill", phaseTwo["SnailBride_P2_SpinSkill"]);
            stateMachine.defaultState = p1Idle;

            AddBool(controller, "IDLE");
            AddBool(controller, "ONESKILL");
            AddBool(controller, "TWOSKILL");
            AddBool(controller, "THREESKILL");
            AddBool(controller, "FOURSKILL");
            AddBool(controller, "FIVESKILL");
            AddBool(controller, "Phase2");

            AddAnyStateTransition(stateMachine, p1Idle, "IDLE", AnimatorConditionMode.If, "Phase2", AnimatorConditionMode.IfNot);
            AddAnyStateTransition(stateMachine, p2Idle, "IDLE", AnimatorConditionMode.If, "Phase2", AnimatorConditionMode.If);
            AddAnyStateTransition(stateMachine, oneSkill, "ONESKILL", AnimatorConditionMode.If);
            AddAnyStateTransition(stateMachine, rollSkill, "TWOSKILL", AnimatorConditionMode.If);
            AddAnyStateTransition(stateMachine, spinSkill, "THREESKILL", AnimatorConditionMode.If);
            AddAnyStateTransition(stateMachine, transform, "FOURSKILL", AnimatorConditionMode.If);
            AddAnyStateTransition(stateMachine, p2Walk, "FIVESKILL", AnimatorConditionMode.If);

            return controller;
        }

        private static void BuildDustController(AnimationClip dustClip)
        {
            AnimatorController controller = CreateFreshController(OutputRoot + "/Phase2/SnailBrideDust.controller");
            AnimatorState state = AddState(controller.layers[0].stateMachine, "SpinDust", dustClip);
            controller.layers[0].stateMachine.defaultState = state;
        }

        private static void BuildCutsceneController(AnimationClip cutsceneClip)
        {
            AnimatorController controller = CreateFreshController(OutputRoot + "/Cutscene/SnailBrideCutscene.controller");
            AnimatorState state = AddState(controller.layers[0].stateMachine, "Cutscene", cutsceneClip);
            controller.layers[0].stateMachine.defaultState = state;
        }

        private static void ConfigurePrefab(
            RuntimeAnimatorController bachelorController,
            RuntimeAnimatorController snailController,
            IReadOnlyDictionary<string, Sprite> bachelorSprites,
            IReadOnlyDictionary<string, Sprite> phaseOneSprites)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                root.transform.localScale = Vector3.one * CombatCharacterScale;
                ConfigureVisual(root, snailController, phaseOneSprites["realbossw-Sheet (1)_0"], 10);

                SnailBrideAnimation animation = root.GetComponent<SnailBrideAnimation>();
                if (animation != null)
                {
                    SerializedObject serializedAnimation = new SerializedObject(animation);
                    serializedAnimation.FindProperty("_idleHash").intValue = Animator.StringToHash("IDLE");
                    serializedAnimation.FindProperty("_oneSkillHash").intValue = Animator.StringToHash("ONESKILL");
                    serializedAnimation.FindProperty("_twoSkillHash").intValue = Animator.StringToHash("TWOSKILL");
                    serializedAnimation.FindProperty("_threeSkillHash").intValue = Animator.StringToHash("THREESKILL");
                    serializedAnimation.FindProperty("_fourSkillHash").intValue = Animator.StringToHash("FOURSKILL");
                    serializedAnimation.FindProperty("_fiveSkillHash").intValue = Animator.StringToHash("FIVESKILL");
                    serializedAnimation.FindProperty("_secondPhaseHash").intValue = Animator.StringToHash("Phase2");
                    serializedAnimation.ApplyModifiedPropertiesWithoutUndo();
                }

                foreach (Bachelor bachelor in root.GetComponentsInChildren<Bachelor>(true))
                {
                    ConfigureVisual(bachelor.gameObject, bachelorController, bachelorSprites["chongak-Sheet_0"], 9);
                    if (bachelor.GetComponent<BachelorAnimation>() == null)
                        bachelor.gameObject.AddComponent<BachelorAnimation>();

                    bachelor.transform.localPosition = bachelor.name switch
                    {
                        "Bachelor" => new Vector3(-3.3f, 1f, 0f),
                        "Bachelor (1)" => new Vector3(0f, 1.1f, 0f),
                        "Bachelor (2)" => new Vector3(3.3f, 1f, 0f),
                        _ => bachelor.transform.localPosition
                    };
                }

                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void ConfigureVisual(
            GameObject target,
            RuntimeAnimatorController controller,
            Sprite initialSprite,
            int sortingOrder)
        {
            SpriteRenderer renderer = target.GetComponent<SpriteRenderer>();
            if (renderer == null)
                renderer = target.AddComponent<SpriteRenderer>();

            renderer.sprite = initialSprite;
            renderer.sortingOrder = sortingOrder;

            Animator animator = target.GetComponent<Animator>();
            if (animator == null)
                animator = target.AddComponent<Animator>();

            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
        }

        private static AnimationClip CreateClip(
            string path,
            IReadOnlyList<Sprite> sprites,
            float frameRate,
            bool loop)
        {
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            bool isNew = clip == null;
            if (isNew)
                clip = new AnimationClip();

            clip.frameRate = frameRate;
            EditorCurveBinding binding = new EditorCurveBinding
            {
                path = string.Empty,
                type = typeof(SpriteRenderer),
                propertyName = "m_Sprite"
            };

            ObjectReferenceKeyframe[] keyframes = sprites
                .Select((sprite, index) => new ObjectReferenceKeyframe
                {
                    time = index / frameRate,
                    value = sprite
                })
                .ToArray();

            AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            if (isNew)
                AssetDatabase.CreateAsset(clip, path);
            else
                EditorUtility.SetDirty(clip);

            return clip;
        }

        private static AnimatorController CreateFreshController(string path)
        {
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (controller != null)
                AssetDatabase.DeleteAsset(path);

            // Animator 상태와 전이는 숨겨진 서브 에셋이므로 배열만 비우면
            // 파일 안에 남는다. 완전 재생성해 중복 상태가 쌓이지 않게 한다.
            return AnimatorController.CreateAnimatorControllerAtPath(path);
        }

        private static AnimatorState AddState(
            AnimatorStateMachine stateMachine,
            string stateName,
            Motion motion)
        {
            AnimatorState state = stateMachine.AddState(stateName);
            state.motion = motion;
            state.writeDefaultValues = false;
            return state;
        }

        private static void AddBool(AnimatorController controller, string name)
        {
            controller.AddParameter(name, AnimatorControllerParameterType.Bool);
        }

        private static void AddTrigger(AnimatorController controller, string name)
        {
            controller.AddParameter(name, AnimatorControllerParameterType.Trigger);
        }

        private static void AddAnyStateTransition(
            AnimatorStateMachine stateMachine,
            AnimatorState destination,
            string parameter,
            AnimatorConditionMode mode,
            string secondParameter = null,
            AnimatorConditionMode secondMode = AnimatorConditionMode.If)
        {
            AnimatorStateTransition transition = stateMachine.AddAnyStateTransition(destination);
            transition.hasExitTime = false;
            transition.hasFixedDuration = true;
            transition.duration = 0.05f;
            transition.canTransitionToSelf = false;
            transition.AddCondition(mode, 0f, parameter);

            if (!string.IsNullOrWhiteSpace(secondParameter))
                transition.AddCondition(secondMode, 0f, secondParameter);
        }

        private static void AddDirectTransition(
            AnimatorState source,
            AnimatorState destination,
            string parameter,
            AnimatorConditionMode mode)
        {
            AnimatorStateTransition transition = source.AddTransition(destination);
            transition.hasExitTime = false;
            transition.hasFixedDuration = true;
            transition.duration = 0.05f;
            transition.canTransitionToSelf = false;
            transition.AddCondition(mode, 0f, parameter);
        }

        private static void AddExitTimeTransition(
            AnimatorState source,
            AnimatorState destination)
        {
            AnimatorStateTransition transition = source.AddTransition(destination);
            transition.hasExitTime = true;
            transition.exitTime = 1f;
            transition.hasFixedDuration = true;
            transition.duration = 0.05f;
        }

        private static List<Sprite> Frames(
            IReadOnlyDictionary<string, Sprite> sprites,
            string prefix,
            int first,
            int last)
        {
            List<Sprite> result = new List<Sprite>();
            for (int index = first; index <= last; index++)
            {
                string name = prefix + "_" + index;
                if (!sprites.TryGetValue(name, out Sprite sprite))
                    throw new InvalidOperationException($"Sprite '{name}' was not found.");

                result.Add(sprite);
            }

            return result;
        }

        private static Dictionary<string, Sprite> LoadSprites(string path)
        {
            Dictionary<string, Sprite> sprites = AssetDatabase.LoadAllAssetsAtPath(path)
                .OfType<Sprite>()
                .ToDictionary(sprite => sprite.name, sprite => sprite);

            if (sprites.Count == 0)
                throw new InvalidOperationException($"No sliced sprites were found at '{path}'.");

            return sprites;
        }

        private static void EnsureFolders()
        {
            Directory.CreateDirectory(OutputRoot + "/Bachelor");
            Directory.CreateDirectory(OutputRoot + "/Phase1");
            Directory.CreateDirectory(OutputRoot + "/Phase2");
            Directory.CreateDirectory(OutputRoot + "/Cutscene");
            AssetDatabase.Refresh();
        }
    }
}
#endif
