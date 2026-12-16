using System.Collections;
using System.Collections.Generic;
using Chahn._00.Scripts.BattleHUD;
using Tyu.Scripts.Modules;
using Tyu.Scripts.Boss.RedbeanMouse;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Serialization;
using UnityEngine.UI;
using WSH._01.Scripts.SnailBride.Bachelor;
using WSH._01.Scripts.BootsLotusBoss;
using SnailBrideController = WSH._01.Scripts.SnailBride.SnailBride;

namespace Chahn._00.Scripts.BattleFeedback
{
    
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed partial class BossCombatPresentation : MonoBehaviour //보스 전투 연출 (AI 코드임)
    {
        private enum CameraMode
        {
            Approach,
            IntroCinematic,
            Combat,
            PostCombat
        }

        [Header("Scene References")]
        [Tooltip("기존 AbstractBoss 기반 보스를 위한 참조입니다. 카메라 타깃과 체력 모듈이 비어 있을 때 자동 폴백으로 사용합니다.")]
        [SerializeField] private AbstractBoss boss;
        [Tooltip("카메라가 플레이어와 함께 화면에 담을 보스입니다. 비어 있으면 boss의 Transform을 자동으로 사용합니다.")]
        [SerializeField] private Transform cameraBossTarget;
        [Tooltip("보스 피격 흔들림과 히트스톱을 발생시킬 체력 모듈입니다. 비어 있으면 boss.healthMd를 자동으로 사용합니다.")]
        [SerializeField] private HealthModule bossDamageSource;
        [Tooltip("플레이어의 몸 전체를 카메라 안에 담는 데 사용할 렌더러입니다. 비어 있으면 플레이어 자식에서 자동으로 찾습니다.")]
        [SerializeField] private Renderer playerFramingRenderer;

        [Header("Battle Intro")]
        [SerializeField] private bool playBattleIntro = true;
        [SerializeField] private BossIntroCutIn bossIntroCutIn;
        [Tooltip("컷인 시작 시 보스가 오른쪽에 보이도록 카메라를 옮기는 시간입니다.")]
        [SerializeField, Min(0f)] private float cutInCameraShiftDuration = 0.24f;
        [Tooltip("컷인 종료 후 카메라가 원래 확대 위치로 부드럽게 돌아오는 시간입니다.")]
        [SerializeField, Min(0f)] private float cutInCameraReturnDuration = 0.38f;
        [Tooltip("우렁각시 컷인에서만 적용할 추가 확대 배율입니다. 작을수록 더 확대됩니다.")]
        [SerializeField, Range(0.5f, 1f)] private float snailBrideCutInZoomMultiplier = 0.78f;
        [Tooltip("전투 카메라 구도가 완성된 뒤 화면 중앙에 떨어지는 보스명 스프라이트입니다.")]
        [SerializeField] private Sprite battleStartTitleSprite;
        [SerializeField, Min(0.01f)] private float battleStartTitleFallDuration = 0.38f;
        [SerializeField, Min(0f)] private float battleStartTitleHoldDuration = 1f;
        [SerializeField, Min(0.1f)] private float battleStartTitleScale = 2.5f;
        [SerializeField, Min(0f)] private float battleStartTitleFallHeight = 420f;
        [SerializeField, Min(0f)] private float battleStartImpactShakeDuration = 0.32f;
        [SerializeField, Min(0f)] private float battleStartImpactShakeStrength = 0.28f;
        [Tooltip("전투 씬에 처음 들어왔을 때 플레이어가 화면에서 보일 위치를 조절합니다. Y가 클수록 카메라가 위로 올라가 플레이어는 화면 아래쪽에 보입니다.")]
        [SerializeField] private Vector2 stageEntryCameraOffset = new(0f, 1.5f);
        [Tooltip("인트로에서 플레이어를 고정하기 전에 재생할 Animator State 이름입니다.")]
        [SerializeField] private string playerIdleAnimationState = "IDLE Blend Tree";
        [Tooltip("플레이어 이동 애니메이션을 해제할 Animator Bool 이름입니다.")]
        [SerializeField] private string playerMovingAnimationBool = "IsMoving";
        [Tooltip("연출이 끝날 때까지 멈춰 둘 보스 전투 스크립트입니다. 비어 있으면 boss를 사용합니다.")]
        [SerializeField] private MonoBehaviour bossCombatBehaviour;
        [Tooltip("다인 보스에서 인트로 동안 함께 멈춰 둘 전투 스크립트입니다.")]
        [SerializeField] private MonoBehaviour[] introAdditionalCombatBehaviours;
        [Tooltip("인트로 동안 지정한 Idle State만 재생할 보조 캐릭터 Animator입니다.")]
        [SerializeField] private Animator[] introAdditionalIdleAnimators;
        [Tooltip("보조 캐릭터 Animator에서 재생할 Idle State 이름입니다.")]
        [SerializeField] private string introAdditionalIdleAnimationState = "Idle";
        [Tooltip("전투 시작 시 보조 캐릭터의 걷기 애니메이션을 다시 켤 Bool 이름입니다.")]
        [SerializeField] private string introAdditionalMovingAnimationBool = "IsMoving";
        [Tooltip("보스가 화면 가장자리에 처음 걸쳤는지 판정할 렌더러입니다. 비어 있으면 보스 자식에서 가져옵니다.")]
        [SerializeField] private Renderer bossRevealRenderer;
        [Tooltip("공개 연출에서 재생할 보스 Animator입니다. 비어 있으면 보스 자식에서 가져옵니다.")]
        [SerializeField] private Animator bossAnimator;
        // Animator State 이름입니다. 이 상태에 1_Sleeve_Sweep.anim 클립이 연결되어 있습니다.
        [SerializeField] private string bossPreviewAnimationState = "03_Sleeve_Sweep";
        [Tooltip("연출 공격 State가 즉시 Exit되지 않도록 연출 중에만 켤 Animator Bool입니다. 비워두면 사용하지 않습니다.")]
        [SerializeField] private string bossPreviewAnimationBool = "SleeveAttack";
        [Tooltip("미리보기 공격 중에도 현재 값을 유지할 상태용 Bool입니다. 이동/공격 Bool은 임시로 꺼서 Any State 전이 충돌을 막습니다.")]
        [SerializeField] private string[] bossPreviewPreservedBools = { "Initialized", "Phase2" };
        [SerializeField] private string bossApproachAnimationState;
        [SerializeField] private string bossFollowUpPreviewState;
        [SerializeField] private string bossPreCombatAnimationState;
        [SerializeField] private Animator secondaryIntroAnimator;
        [SerializeField] private SpriteRenderer secondaryIntroRenderer;
        [SerializeField] private string secondaryIntroApproachState;
        [SerializeField] private string secondaryIntroPreviewState;
        [SerializeField] private string secondaryIntroCombatStartState;
        [SerializeField] private string pairedBossDeathState;
        [SerializeField] private bool frameNearestBossDuringCombat;
        [SerializeField, Min(0.1f)] private float dualBossCameraPanSpeed = 9f;
        private BootsLotusMovement dualBossMovement;
        private BootsLotusAttack dualBossAttacks;
        private Transform dualBossWarningMarker;
        private Transform pondHandWarningMarker;
        [SerializeField] private string bossIdleAnimationState = "01_Idle";
        [SerializeField] private Vector2 bossFocusOffset = new(0f, 0.25f);
        [SerializeField, Min(0.1f)] private float bossFocusZoom = 3.2f;
        [Tooltip("보스 확대 중에도 머리와 발끝이 잘리지 않도록 확보하는 여백입니다.")]
        [SerializeField, Min(0f)] private float bossFocusPadding = 0.35f;
        [SerializeField, Min(0f)] private float bossFocusDuration = 0.65f;
        [Tooltip("보스 확대가 끝난 뒤 공격 애니메이션을 시작하기 전 대기 시간입니다.")]
        [SerializeField, Min(0f)] private float beforeBossAnimationDelay = 1f;
        [Tooltip("보스 공격 애니메이션이 끝난 뒤 원래 플레이어 카메라로 돌아가기 전 대기 시간입니다.")]
        [SerializeField, Min(0f)] private float afterBossAnimationDelay = 1f;
        [Tooltip("애니메이터 설정 문제로 연출이 영원히 멈추지 않게 하는 최대 대기 시간입니다.")]
        [SerializeField, Min(0.1f)] private float bossAnimationMaximumWait = 5f;
        [Tooltip("보스 연출이 끝난 뒤 플레이어 화면으로 돌아왔을 때 사용할 Orthographic Size입니다. 값이 작을수록 확대됩니다.")]
        [SerializeField, Min(0.1f)] private float playerReturnZoom = 5f;
        [SerializeField, Min(0f)] private float returnToPlayerDuration = 0.55f;
        [SerializeField, Min(0f)] private float beforeCombatDelay = 1f;
        [SerializeField, Min(0f)] private float combatFramingDuration = 0.75f;

        [Header("Combat Camera Framing")]
        [SerializeField, Range(0f, 1f)] private float bossScreenWeight = 0.28f;
        [Tooltip("자동 계산 대신 아래 Orthographic Size를 전투 카메라에 그대로 사용합니다. 값이 작을수록 확대됩니다.")]
        [SerializeField] private bool useManualCombatZoom = true;
        [Tooltip("수동 전투 카메라 크기입니다. 플레이어와 보스가 모두 보이는 범위에서 직접 조절하세요.")]
        [SerializeField, Min(0.1f)] private float manualCombatZoom = 5f;
        [SerializeField, Min(0.01f)] private float followSharpness = 6.5f;
        [FormerlySerializedAs("inputLookAhead")]
        [Tooltip("현재 이동 속도로부터 몇 초 앞의 위치를 카메라가 예상할지 결정합니다.")]
        [SerializeField, Min(0f)] private float movementLookAheadTime = 0.15f;
        [Tooltip("돌진이나 순간이동 때문에 카메라가 과하게 튀는 것을 막는 최대 예측 거리입니다.")]
        [SerializeField, Min(0f)] private float maximumMovementLookAhead = 0.85f;
        [Tooltip("플레이어와 모든 보스가 화면 가장자리에 붙지 않도록 확보하는 여백입니다.")]
        [SerializeField, Min(0f)] private float framingPadding = 0.8f;
        [Tooltip("플레이어와 보스를 기준으로 계산한 중심에서 카메라 위치를 직접 위아래·좌우로 조절합니다.")]
        [SerializeField] private Vector2 combatFramingOffset = new(0f, -0.75f);
        [SerializeField, Min(0.1f)] private float minimumZoom = 4.8f;
        [SerializeField, Min(0.1f)] private float maximumZoom = 6.4f;
        [SerializeField, Min(0f)] private float zoomPerDistance = 0.22f;
        [SerializeField, Min(0.01f)] private float zoomSharpness = 4.5f;
        [Tooltip("작은 거리 변화마다 화면 크기가 흔들리지 않도록 무시할 Orthographic Size 차이입니다.")]
        [SerializeField, Min(0f)] private float zoomDeadZone = 0.12f;
        [Tooltip("대상이 가까워졌을 때 다시 확대되는 속도입니다. 축소 속도보다 낮게 두면 화면이 안정적입니다.")]
        [SerializeField, Min(0.01f)] private float zoomInSharpness = 2.8f;
        [Tooltip("대상이 멀어져 화면 밖으로 나가려 할 때 축소되는 속도입니다.")]
        [SerializeField, Min(0.01f)] private float zoomOutSharpness = 6.5f;
        [Tooltip("수동 줌을 사용하더라도 플레이어와 보스의 몸 전체가 잘리지 않는 최소 크기를 보장합니다.")]
        [SerializeField] private bool keepCombatantsFullyVisible = true;

        [Header("Combat Readability")]
        [Tooltip("플레이어와 보스를 발 위치의 Y값으로 정렬합니다. 화면 아래쪽 캐릭터가 앞에 표시됩니다.")]
        [SerializeField] private bool sortCombatantsByVerticalPosition = true;
        [Tooltip("플레이어와 보스가 함께 사용할 Sorting Layer입니다.")]
        [SerializeField] private string combatantSortingLayerName = "Agent";
        [Tooltip("Y 위치 차이를 Sorting Order로 변환하는 정밀도입니다. 100이면 0.01 유닛 차이까지 구분합니다.")]
        [SerializeField, Min(1f)] private float combatantSortingPrecision = 100f;
        [Tooltip("플레이어의 앞뒤 정렬 기준 Y 위치를 보정합니다. 음수일수록 플레이어가 더 오래 앞에 표시됩니다.")]
        [SerializeField] private float playerSortingYOffset;
        [Tooltip("보스의 앞뒤 정렬 기준 Y 위치를 보정합니다. 음수일수록 보스가 더 오래 앞에 표시됩니다.")]
        [SerializeField] private float bossSortingYOffset;
        [Tooltip("플레이어가 우렁각시와 거의 겹칠 때 플레이어를 우렁각시 뒤에 표시합니다.")]
        [SerializeField] private bool putPlayerBehindSnailBrideWhenClose = true;
        [Tooltip("플레이어와 우렁각시 사이의 거리가 이 값 이하가 되면 플레이어를 뒤로 보냅니다. 월드 단위입니다.")]
        [SerializeField, Min(0f)] private float snailBrideBehindDistance = 1.5f;
        [Tooltip("근접 상태에서 플레이어를 우렁각시보다 몇 Sorting Order 뒤에 표시할지 정합니다.")]
        [SerializeField, Min(1)] private int snailBrideBehindSortingGap = 1;
        [SerializeField] private SpriteRenderer[] additionalCombatantRenderers = System.Array.Empty<SpriteRenderer>();
        [Tooltip("전투 캐릭터가 복잡한 바닥 타일에 묻히지 않도록 발밑에 부드러운 그림자를 만듭니다.")]
        [SerializeField] private bool createCharacterShadows = true;
        [SerializeField] private Color characterShadowColor = new(0f, 0f, 0f, 0.42f);
        [Tooltip("원본 캐릭터 실루엣을 바닥 방향으로 얼마나 눌러 투영할지 결정합니다.")]
        [SerializeField, Range(0.1f, 1f)] private float shadowProjectionScale = 0.45f;
        [Tooltip("그림자가 캐릭터 발에서 오른쪽으로 뻗는 기울기입니다. 음수로 바꾸면 왼쪽으로 뻗습니다.")]
        [SerializeField, Range(-2f, 2f)] private float shadowProjectionSkew = 0.55f;
        [Tooltip("플레이어 그림자를 발 쪽으로 올리는 월드 좌표 보정값입니다. 값이 클수록 그림자가 발에 가까워집니다.")]
        [SerializeField] private float playerShadowVerticalOffset = 0.35f;
        [SerializeField] private float bossShadowVerticalOffset = 0.28f;
        [SerializeField] private float secondaryBossShadowVerticalOffset = 0.28f;
        [SerializeField] private float waterShadowVerticalOffset = -0.12f;
        [SerializeField] private int shadowSortingOrderOffset = -1;

        [Header("Impact")]
        [SerializeField, Min(0f)] private float attackShakeStrength = 0.10f;
        [SerializeField, Min(0f)] private float attackShakeDuration = 0.10f;
        [SerializeField, Min(0f)] private float damagedShakeStrength = 0.24f;
        [SerializeField, Min(0f)] private float damagedShakeDuration = 0.20f;
        [Tooltip("첫 피격 이후 반복되는 카메라 흔들림의 강도 배율입니다.")]
        [SerializeField, Range(0f, 1f)] private float repeatedDamagedShakeStrengthMultiplier = 1f;
        [Tooltip("첫 피격 이후 반복되는 카메라 흔들림의 지속시간 배율입니다.")]
        [SerializeField, Range(0f, 1f)] private float repeatedDamagedShakeDurationMultiplier = 1f;
        [Tooltip("여러 적의 동시 공격으로 피격 흔들림이 계속 연장되는 것을 막는 최소 간격입니다.")]
        [SerializeField, Min(0f)] private float damagedShakeCooldown;
        [Tooltip("플레이어가 피격될 때 캐릭터 모양을 잠깐 흰색으로 표시합니다.")]
        [SerializeField] private bool enablePlayerDamageFlash = true;
        [Tooltip("Optional sprite shown over the player on damage. Leave empty for the animated silhouette.")]
        [SerializeField] private Sprite playerDamageFlashSprite;

        [Header("Slash")]
        [Tooltip("플레이어 공격 시 파티클 없이 LineRenderer 베기 궤적만 표시합니다.")]
        [SerializeField] private bool enableSlashVfx = true;
        [SerializeField] private Color slashInnerColor = new(1f, 0.96f, 0.86f, 1f);
        [SerializeField] private Color slashOuterColor = new(0.95f, 0.04f, 0.08f, 1f);
        [SerializeField] private Color secondSlashInnerColor = new(0.74f, 0.98f, 1f, 1f);
        [SerializeField] private Color secondSlashOuterColor = new(0.16f, 0.49f, 1f, 1f);
        [SerializeField, Min(0.01f)] private float firstSlashDuration = 0.24f;
        [SerializeField, Min(0.01f)] private float secondSlashDuration = 0.17f;
        [Tooltip("픽셀 참격 프레임(1타). 비어 있으면 LineRenderer 궤적을 쓴다.")]
        [SerializeField] private Sprite[] slashFrames;
        [Tooltip("픽셀 참격 프레임(2타 가로 베기).")]
        [SerializeField] private Sprite[] secondSlashFrames;
        [Tooltip("대각선 방향 픽셀 참격 프레임(1타).")]
        [SerializeField] private Sprite[] diagonalSlashFrames;
        [Tooltip("대각선 방향 픽셀 참격 프레임(2타).")]
        [SerializeField] private Sprite[] diagonalSecondSlashFrames;
        [SerializeField, Min(1f)] private float finishingSlashScale = 1.9f;
        private int basicSlashFrame = -1;
        private int basicSlashCombo;

        [Header("Boss Recovery Feedback")]
        [FormerlySerializedAs("enableRedbeanRecoveryFeedback")]
        [SerializeField] private bool enableBossRecoveryFeedback;
        [SerializeField] private Color recoveryAccent = new(1f, 0.16f, 0.34f);

        [Header("Snail Bride Combat")]
        [SerializeField] private SnailBrideController snailBride;
        [SerializeField] private PlayableDirector snailBridePhaseTwoCutscenePrefab;
        [Tooltip("Seconds after the last bachelor dies before the camera starts moving toward Snail Bride.")]
        [SerializeField, Min(0f)] private float snailBrideFocusDelay = 0.5f;
        [Tooltip("Seconds the camera holds on Snail Bride after zooming in.")]
        [SerializeField, Min(0f)] private float snailBrideFocusHoldDuration = 0.65f;
        [SerializeField] private Color bachelorSlashColor = new(0.62f, 0.62f, 0.62f, 1f);
        private RedbeanCutsceneFlow snailBrideCutsceneFlow;
        private Coroutine snailBrideFocusRoutine;
        private bool snailBrideFocusShown;
        [SerializeField, Range(0f, 0.2f)] private float dashInputBuffer;
        [SerializeField, Min(0f)] private float recoveryHitShakeMultiplier = 1.5f;

        private Vector3 previousShakeOffset;
        private RedbeanController redbean;

        private bool IsBossInRecovery => redbean != null && redbean.IsInRecovery ||
                                         snailBride != null && snailBride.IsInRecovery ||
                                         dualBossAttacks != null && dualBossAttacks.RecoveryTarget != null;
        private BossRecoveryFeedback recoveryFeedback;

        private Camera combatCamera;
        private Player player;
        private HealthModule bossHealth;
        private Material effectMaterial;
        private Coroutine bindRoutine;
        private Coroutine defeatFreeze;
        private float defeatPreviousTimeScale;
        private Input defeatLockedInput;
        private SpriteRenderer defeatPrimarySprite;
        private SpriteRenderer defeatSecondarySprite;
        private Color defeatPrimaryColor;
        private Color defeatSecondaryColor;
        private bool defeatFlashBlack;
        private float originalFixedDeltaTime;
        private float shakeEndRealtime;
        private float shakeStrength;
        private float shakeDuration;
        private float nextDamagedShakeRealtime;
        private bool hasPlayedDamagedShake;
        private float cameraZ;
        private bool subscribed;
        private bool playerWasEnabledBeforeIntro;
        private bool bossBehaviourWasEnabledBeforeIntro;
        private Animator playerAnimator;
        private float playerAnimatorSpeedBeforeIntro = 1f;
        private bool playerAnimatorFrozenForIntro;
        private bool playerLockedForIntro;
        private bool bossSuspendedForIntro;
        private bool externalCameraControl;
        private bool[] additionalBehaviourEnabledBeforeIntro;
        private bool previewAnimatorIsolated;
        private CameraMode cameraMode;
        private bool battleIntroCompleted;
        public bool IsBattleIntroComplete => !playBattleIntro || battleIntroCompleted;
        public bool IsExternalCameraControlled => externalCameraControl;
        public bool IsBattleHudReady => IsBattleIntroComplete && !IsExternalCameraControlled;
        public bool IsPlayingDefeatSlice => defeatFreeze != null;
        private Coroutine battleIntroRoutine;
        private GameObject battleStartTitleOverlay;
        private Vector3 battleStartImpactCameraPosition;
        private bool battleStartImpactShaking;
        private Vector3 approachCameraOffset;
        private float stageEntryCameraZoom;
        private readonly Dictionary<Transform, Vector2> previousTargetPositions = new();
        private readonly Dictionary<int, bool> previewAnimatorBoolSnapshot = new();
        private static readonly int ShadowPivotYId = Shader.PropertyToID("_ShadowPivotY");
        private static readonly int ShadowProjectionScaleId = Shader.PropertyToID("_ShadowProjectionScale");
        private static readonly int ShadowProjectionSkewId = Shader.PropertyToID("_ShadowProjectionSkew");
        private MaterialPropertyBlock shadowPropertyBlock;
        private Material characterShadowMaterial;
        private SpriteRenderer playerShadowRenderer;
        private SpriteRenderer bossShadowRenderer;
        private LotusBoss lotusShadowSource;
        private readonly List<(SpriteRenderer Source, SpriteRenderer Shadow)> lotusShadows = new();
        [SerializeField] private Bachelor[] bachelors = System.Array.Empty<Bachelor>();
        private readonly Dictionary<BachelorHealth, (System.Action Damage, System.Action Death)> bachelorDamageHandlers = new();
        private Bounds defeatedBachelorBounds;
        private float bachelorDefeatFocusUntil;
        private readonly Dictionary<Bachelor, Renderer> bachelorFramingRenderers = new();
        private BachelorNormalAttack[] bachelorNormalAttacks = System.Array.Empty<BachelorNormalAttack>();
        private BachelorWithLive[] bachelorCharges = System.Array.Empty<BachelorWithLive>();
        private readonly List<(SpriteRenderer Source, SpriteRenderer Shadow, float LocalGroundY)> bachelorShadows = new();
        [SerializeField, Min(0f)] private float openingBachelorShakeWindow = 3f;
        [SerializeField, Min(0f)] private float openingBachelorShakeStrength = 0.26f;
        [SerializeField, Min(0.1f)] private float openingBachelorPulseInterval = 0.42f;
        private bool openingBachelorRushSeen;
        private float openingBachelorShakeStartedAt;
        private SpriteRenderer playerDamageFlashRenderer;
        private Coroutine playerDamageFlashRoutine;
        private int combatantSortingLayerId;

        private void Awake()
        {
            combatCamera = GetComponent<Camera>();
            if (bossIntroCutIn == null)
                bossIntroCutIn = GetComponent<BossIntroCutIn>();
            stageEntryCameraZoom = combatCamera.orthographicSize;
            cameraZ = transform.position.z;
            originalFixedDeltaTime = Time.fixedDeltaTime;
            shadowPropertyBlock = new MaterialPropertyBlock();
            combatantSortingLayerId = SortingLayer.NameToID(combatantSortingLayerName);

            Shader spriteShader = Shader.Find("Sprites/Default");
            if (spriteShader != null)
                effectMaterial = new Material(spriteShader) { name = "Runtime Slash Material" };

            Shader shadowShader = Shader.Find("Chehy/Character Silhouette Shadow");
            if (shadowShader != null)
                characterShadowMaterial = new Material(shadowShader) { name = "Runtime Character Silhouette Shadow Material" };

            ResolveIntroReferences();
            if (bossAnimator != null)
            {
                BootsLotus dualBoss = bossAnimator.GetComponentInParent<BootsLotus>();
                if (dualBoss != null)
                {
                    dualBossMovement = dualBoss.GetComponentInChildren<BootsLotusMovement>();
                    dualBossAttacks = dualBoss.GetComponentInChildren<BootsLotusAttack>();
                }
            }
            redbean = enableBossRecoveryFeedback ? boss as RedbeanController : null;
            if ((redbean != null || snailBride != null || dualBossAttacks != null) && effectMaterial != null)
                recoveryFeedback = new BossRecoveryFeedback(transform, effectMaterial, combatantSortingLayerId, recoveryAccent);
            if (dualBossAttacks != null && effectMaterial != null)
            {
                dualBossWarningMarker = CreateAttackWarning("Boss Attack Warning");
                pondHandWarningMarker = CreateAttackWarning("Pond Hand Attack Warning");
            }
            cameraMode = playBattleIntro ? CameraMode.Approach : CameraMode.Combat;

            if (playBattleIntro && bossCombatBehaviour != null)
            {
                bossBehaviourWasEnabledBeforeIntro = bossCombatBehaviour.enabled;
                bossCombatBehaviour.enabled = false;
                bossSuspendedForIntro = true;
            }

            SuspendAdditionalCombatBehavioursForIntro();
        }

        private void Start()
        {
            if (playBattleIntro && !string.IsNullOrWhiteSpace(bossApproachAnimationState))
                TryPlayBossAnimation(bossApproachAnimationState, out _, out _);

            if (playBattleIntro && secondaryIntroAnimator != null)
                TryPlayIntroAnimation(secondaryIntroAnimator, secondaryIntroApproachState, out _, out _);
        }

        private void OnEnable()
        {
            recoveryFeedback?.Clear();
            openingBachelorRushSeen = false;

            hasPlayedDamagedShake = false;
            nextDamagedShakeRealtime = 0f;
            previousTargetPositions.Clear();
            bachelorFramingRenderers.Clear();
            bindRoutine = StartCoroutine(BindWhenReady());
        }

        /// <summary>
        /// 전투 씬 진입 시 플레이어가 스폰 지점에 배치된 직후 호출합니다.
        /// 기존 인트로가 시작되기 전 카메라를 플레이어 시작 구도로 옮겨,
        /// 씬에 저장된 카메라 위치가 잠깐 보이는 현상을 막습니다.
        /// </summary>
        public void PrepareStageEntry(Transform playerTransform)
        {
            if (playerTransform == null)
                return;

            cameraZ = transform.position.z;
            combatCamera.orthographicSize = stageEntryCameraZoom;
            transform.position = new Vector3(
                playerTransform.position.x + stageEntryCameraOffset.x,
                playerTransform.position.y + stageEntryCameraOffset.y,
                cameraZ);

            // BindWhenReady에서 이 위치를 기준으로 다시 계산하므로
            // 인트로 전 Approach 모드도 같은 화면 구도를 유지합니다.
            approachCameraOffset = new Vector3(
                stageEntryCameraOffset.x,
                stageEntryCameraOffset.y,
                0f);
            previousTargetPositions.Clear();
        }

        private IEnumerator BindWhenReady()
        {
            while (GameSession.Instance == null || GameSession.Instance.player == null)
                yield return null;

            player = GameSession.Instance.player;

            if (playerFramingRenderer == null)
                playerFramingRenderer = player.GetComponentInChildren<SpriteRenderer>(true);

            while (!player.gameObject.activeInHierarchy ||
                   player.InputCompo == null ||
                   !HasActiveBossCameraTarget() ||
                   !IsBossDamageSourceReady())
            {
                yield return null;
            }

            bossHealth = ResolveBossHealth();
            CreatePlayerDamageFlash();
            Player dashingPlayer = player;
            DashAfterimageTrail.Attach(
                playerFramingRenderer as SpriteRenderer,
                () => dashingPlayer != null &&
                      dashingPlayer.DashCompo != null &&
                      dashingPlayer.DashCompo.IsDashing);
            if (snailBride != null)
            {
                snailBride.PlayPhaseTwoCutscene += PlaySnailBridePhaseTwoCutscene;
                if (bachelors.Length == 0)
                    bachelors = snailBride.GetComponentsInChildren<Bachelor>(true);
                bachelorCharges = snailBride.GetComponentsInChildren<BachelorWithLive>(true);
                bachelorNormalAttacks = snailBride.GetComponentsInChildren<BachelorNormalAttack>(true);
                foreach (Bachelor bachelor in bachelors)
                {
                    if (bachelor == null)
                        continue;

                    bachelor.CommandRushStarted += HandleBachelorRush;
                    bachelorFramingRenderers[bachelor] =
                        bachelor.GetComponentInChildren<SpriteRenderer>(true);
                    BachelorHealth health = bachelor.GetComponentInChildren<BachelorHealth>(true);
                    if (health != null)
                    {
                        SpriteRenderer renderer = bachelor.GetComponentInChildren<SpriteRenderer>(true);
                        System.Action onDamaged = () => HandleBachelorDamaged(renderer);
                        System.Action onDeath = () => FocusDefeatedBachelor(bachelor, renderer);
                        health.OnDamaged += onDamaged;
                        health.OnDeath += onDeath;
                        bachelorDamageHandlers.Add(health, (onDamaged, onDeath));
                    }
                }
                foreach (BachelorWithLive charge in bachelorCharges)
                {
                    charge.ChargeStarted += HandleBachelorRush;
                    charge.AttackReleased += HandleBachelorAttackReleased;
                }
                foreach (BachelorNormalAttack attack in bachelorNormalAttacks)
                    attack.AttackReleased += HandleBachelorAttackReleased;
            }
            CreateCharacterShadows();
            approachCameraOffset = transform.position - player.transform.position;
            approachCameraOffset.z = cameraZ;

            player.OnBasicAttackStarted += HandleBasicAttack;
            player.OnParrySucceeded += HandleParrySucceeded;
            player.AnimationCompo.OnFirstAttackImpact += HandleFirstAttackImpact;
            if (snailBride != null)
                player.SetDashBufferDuration(dashInputBuffer);
            player.OnDamaged += HandlePlayerDamaged;
            if (bossHealth != null)
                bossHealth.OnDamaged += HandleBossDamaged;
            subscribed = true;
            bindRoutine = null;

            if (!playBattleIntro)
                EnableCombatants();
        }

        private void LateUpdate()
        {
            if (defeatFreeze != null)
            {
                ApplyDefeatFlash();
                return;
            }

            if (player == null)
                return;

            UpdateCombatantSorting();
            UpdateCharacterShadows();
            UpdatePlayerDamageFlashRenderer();

            float unscaledDelta = Time.unscaledDeltaTime;
            if (unscaledDelta <= 0f)
                return;

            // Timeline/Cinemachine 컷씬이 재생되는 동안에는 전투 카메라가 위치와 줌을 덮어쓰지 않습니다.
            if (externalCameraControl)
                return;

            switch (cameraMode)
            {
                case CameraMode.Approach:
                    FollowPlayer(unscaledDelta, approachCameraOffset, stageEntryCameraZoom);
                    TryStartBattleIntro();
                    break;

                case CameraMode.PostCombat:
                    FollowPlayer(unscaledDelta, Vector3.zero, stageEntryCameraZoom);
                    break;

                case CameraMode.Combat:
                    FollowCombat(unscaledDelta);
                    UpdateDualBossWarnings();
                    if (!snailBrideFocusShown && snailBride != null &&
                        snailBride.IsWaitingForPhaseTwo && player._currentHp > 0f)
                    {
                        snailBrideFocusShown = true;
                        snailBrideFocusRoutine = StartCoroutine(FocusSnailBrideAfterBachelors());
                    }
                    if (recoveryFeedback != null)
                        recoveryFeedback.Tick(IsBossInRecovery && player._currentHp > 0f,
                            GetRecoveryPoint(), unscaledDelta);
                    break;
            }
        }

        public void SetExternalCameraControl(bool value)
        {
            externalCameraControl = value;
            previousShakeOffset = Vector3.zero;
            if (value)
            {
                recoveryFeedback?.Clear();
                SetAttackWarning(dualBossWarningMarker, null);
                SetAttackWarning(pondHandWarningMarker, null);
            }
        }

        private Transform CreateAttackWarning(string markerName)
        {
            Transform marker = new GameObject(markerName).transform;
            marker.SetParent(transform, false);
            AddStroke(0.10f, 0.40f, 0.085f);
            AddStroke(0f, 0.04f, 0.10f);
            marker.gameObject.SetActive(false);
            return marker;

            void AddStroke(float bottom, float top, float width)
            {
                LineRenderer line = new GameObject("Stroke").AddComponent<LineRenderer>();
                line.transform.SetParent(marker, false);
                line.useWorldSpace = false;
                line.sharedMaterial = effectMaterial;
                line.sortingLayerID = combatantSortingLayerId;
                line.sortingOrder = 12004;
                line.startColor = line.endColor = new Color(1f, 0.7f, 0.14f);
                line.positionCount = 2;
                line.SetPosition(0, Vector3.up * bottom);
                line.SetPosition(1, Vector3.up * top);
                line.widthMultiplier = width;
                line.numCapVertices = 2;
            }
        }

        private void UpdateDualBossWarnings()
        {
            if (dualBossAttacks == null)
                return;

            bool show = player._currentHp > 0f && bossHealth != null && bossHealth._currentHp > 0f;
            BLPondHand pondHand = dualBossAttacks.pondHand;
            Transform bossWarningTarget = show ? dualBossAttacks.WarningTarget : null;
            Renderer warningRenderer = secondaryIntroAnimator != null &&
                                       bossWarningTarget == secondaryIntroAnimator.transform
                ? secondaryIntroRenderer
                : bossRevealRenderer;
            SetAttackWarning(dualBossWarningMarker, bossWarningTarget, warningRenderer);
            SetAttackWarning(pondHandWarningMarker, show && pondHand != null && pondHand.IsWarning
                ? pondHand.transform : null);
        }

        private static void SetAttackWarning(Transform marker, Transform target, Renderer renderer = null)
        {
            if (marker == null)
                return;

            marker.gameObject.SetActive(target != null);
            if (target != null)
            {
                marker.position = target.position + Vector3.up * 1.4f;
                if (renderer != null)
                {
                    Bounds bounds = renderer.bounds;
                    marker.position = new Vector3(bounds.center.x, bounds.max.y + 0.15f, target.position.z);
                }
            }
        }

        private bool PlaySnailBridePhaseTwoCutscene(System.Action onCompleted)
        {
            if (snailBridePhaseTwoCutscenePrefab == null || player == null || player._currentHp <= 0f)
                return false;

            CancelSnailBrideFocus();
            if (snailBrideCutsceneFlow == null)
                snailBrideCutsceneFlow = gameObject.AddComponent<RedbeanCutsceneFlow>();

            return snailBrideCutsceneFlow.PlayPhaseTwo(snailBridePhaseTwoCutscenePrefab,
                player.transform, snailBride.transform, bossRevealRenderer, onCompleted);
        }

        private IEnumerator FocusSnailBrideAfterBachelors()
        {
            // Let the boss process phase two before taking over the camera, even with zero delay.
            yield return snailBrideFocusDelay > 0f
                ? new WaitForSecondsRealtime(snailBrideFocusDelay)
                : null;
            if (snailBride == null || !snailBride.IsWaitingForPhaseTwo ||
                player == null || player._currentHp <= 0f || externalCameraControl)
            {
                snailBrideFocusRoutine = null;
                yield break;
            }

            cameraMode = CameraMode.IntroCinematic;
            recoveryFeedback?.Clear();
            FreezePlayerForIntro();

            Vector3 returnPosition = transform.position;
            float returnZoom = combatCamera.orthographicSize;
            Transform target = snailBride.transform;
            GetFramingBounds(target, bossRevealRenderer, target.position,
                out Vector2 minimum, out Vector2 maximum);
            Vector2 center = (minimum + maximum) * 0.5f;
            Vector2 extent = (maximum - minimum) * 0.5f;
            float requiredZoom = Mathf.Max(extent.y,
                extent.x / Mathf.Max(0.01f, combatCamera.aspect)) + bossFocusPadding;
            float focusZoom = Mathf.Max(requiredZoom, returnZoom * 0.7f);

            yield return MoveCameraUnscaled(new Vector3(center.x, center.y, cameraZ), focusZoom, 0.3f);
            if (snailBrideFocusHoldDuration > 0f)
                yield return new WaitForSecondsRealtime(snailBrideFocusHoldDuration);
            yield return MoveCameraUnscaled(returnPosition, returnZoom, 0.35f);

            snailBrideFocusRoutine = null;
            cameraMode = CameraMode.Combat;
            EnablePlayerControl();
        }

        private void CancelSnailBrideFocus()
        {
            if (snailBrideFocusRoutine == null)
                return;

            StopCoroutine(snailBrideFocusRoutine);
            snailBrideFocusRoutine = null;
            if (cameraMode == CameraMode.IntroCinematic)
            {
                cameraMode = CameraMode.Combat;
                EnablePlayerControl();
            }
        }

        private void FollowPlayer(float unscaledDelta, Vector3 offset, float zoom)
        {
            float positionBlend = 1f - Mathf.Exp(-followSharpness * unscaledDelta);
            Vector3 playerPosition = player.transform.position;
            Vector3 desiredPosition = playerPosition + offset;
            desiredPosition.z = cameraZ;

            transform.position = Vector3.Lerp(transform.position, desiredPosition, positionBlend);
            combatCamera.orthographicSize = Mathf.Lerp(
                combatCamera.orthographicSize,
                zoom,
                1f - Mathf.Exp(-zoomSharpness * unscaledDelta));
        }

        private void FollowCombat(float unscaledDelta)
        {
            if (!TryCalculateCombatFraming(unscaledDelta, true,
                    out Vector3 desiredPosition, out float desiredZoom, out Bounds targetBounds))
                return;

            if (Time.unscaledTime < bachelorDefeatFocusUntil)
            {
                Bounds framing = defeatedBachelorBounds;
                GetFramingBounds(player.transform, playerFramingRenderer, player.transform.position,
                    out Vector2 minimum, out Vector2 maximum);
                framing.Encapsulate((Vector3)minimum);
                framing.Encapsulate((Vector3)maximum);
                float fit = Mathf.Max(framing.extents.y, framing.extents.x / combatCamera.aspect);
                desiredPosition = new Vector3(framing.center.x, framing.center.y, cameraZ);
                desiredZoom = Mathf.Max(fit + 0.4f, combatCamera.orthographicSize * 0.88f,
                    desiredZoom * 0.88f);
            }

            float positionBlend = 1f - Mathf.Exp(-followSharpness * unscaledDelta);
            float currentZoom = combatCamera.orthographicSize;
            if (Mathf.Abs(desiredZoom - currentZoom) <= zoomDeadZone)
                desiredZoom = currentZoom;

            float activeZoomSharpness = desiredZoom > currentZoom
                ? zoomOutSharpness
                : zoomInSharpness;
            float zoomBlend = 1f - Mathf.Exp(-activeZoomSharpness * unscaledDelta);
            Vector3 previousFollowPosition = transform.position - previousShakeOffset;
            Vector3 followedPosition = Vector3.Lerp(previousFollowPosition, desiredPosition, positionBlend);
            float zoom = Mathf.Lerp(currentZoom, desiredZoom, zoomBlend);
            if (frameNearestBossDuringCombat)
            {
                zoom = Mathf.Min(maximumZoom, zoom);
                float horizontalSlack = Mathf.Max(0f, zoom * combatCamera.aspect - targetBounds.extents.x);
                float verticalSlack = Mathf.Max(0f, zoom - targetBounds.extents.y);
                Vector3 framedPosition = new(
                    targetBounds.center.x + Mathf.Clamp(followedPosition.x - targetBounds.center.x,
                        -horizontalSlack, horizontalSlack),
                    targetBounds.center.y + Mathf.Clamp(followedPosition.y - targetBounds.center.y,
                        -verticalSlack, verticalSlack),
                    followedPosition.z);
                followedPosition = Vector3.MoveTowards(previousFollowPosition, framedPosition,
                    dualBossCameraPanSpeed * unscaledDelta);
            }
            previousShakeOffset = Vector3.zero;

            if (Time.realtimeSinceStartup < shakeEndRealtime)
            {
                float remaining = Mathf.InverseLerp(shakeEndRealtime, shakeEndRealtime - shakeDuration,
                    Time.realtimeSinceStartup);
                float falloff = Mathf.Clamp01(remaining);
                if (snailBride != null)
                {
                    float phase = (1f - falloff) * shakeDuration * 93f;
                    previousShakeOffset = new Vector3(Mathf.Sin(phase), Mathf.Sin(phase * 0.73f) * 0.68f, 0f)
                                          * (shakeStrength * falloff * falloff);
                    followedPosition += previousShakeOffset;
                }
                else
                {
                    Vector2 offset = Random.insideUnitCircle * shakeStrength * falloff;
                    Vector3 shakeOffset = new(offset.x, offset.y, 0f);
                    followedPosition += shakeOffset;
                    if (frameNearestBossDuringCombat)
                        previousShakeOffset = shakeOffset;
                }
            }

            Vector3 openingShakeOffset = GetOpeningBachelorShakeOffset(Time.realtimeSinceStartup);
            previousShakeOffset += openingShakeOffset;
            transform.position = followedPosition + openingShakeOffset;
            combatCamera.orthographicSize = zoom;
        }

        private bool TryCalculateCombatFraming(float unscaledDelta, bool predictMovement,
            out Vector3 desiredPosition, out float desiredZoom, out Bounds targetBounds,
            bool includeSecondaryIntroTarget = false)
        {
            desiredPosition = transform.position;
            desiredZoom = combatCamera.orthographicSize;
            targetBounds = default;
            bool useDualBossFraming = frameNearestBossDuringCombat && cameraMode == CameraMode.Combat;
            if (useDualBossFraming)
                predictMovement = false;

            Vector2 playerPosition = predictMovement
                ? PredictTargetPosition(player.transform, unscaledDelta)
                : player.transform.position;

            GetFramingBounds(player.transform, playerFramingRenderer, playerPosition,
                out Vector2 playerMinimum, out Vector2 playerMaximum);

            // 우렁각시 1페이즈에서는 살아 있는 총각들이 실제 전투 상대다.
            // 총각이 한 명이라도 살아 있으면 우렁각시는 프레이밍에서 제외하고,
            // 모든 총각이 사망한 뒤에만 우렁각시를 다시 카메라 기준으로 사용한다.
            Vector2 bossMinimum = default;
            Vector2 bossMaximum = default;
            bool framingLivingBachelors = snailBride != null &&
                                           TryGetLivingBachelorFramingBounds(
                                               unscaledDelta,
                                               predictMovement,
                                               out bossMinimum,
                                               out bossMaximum);

            if (!framingLivingBachelors)
            {
                Transform resolvedBossTarget = GetCameraBossTarget();
                Renderer resolvedBossRenderer = bossRevealRenderer;
                if (!IsValidCameraTarget(resolvedBossTarget))
                    return false;

                if (useDualBossFraming && secondaryIntroAnimator != null &&
                    IsValidCameraTarget(secondaryIntroAnimator.transform))
                {
                    Transform secondaryTarget = secondaryIntroAnimator.transform;
                    Vector2 playerWorldPosition = player.transform.position;
                    float primaryDistance = Vector2.Distance(playerWorldPosition, resolvedBossTarget.position);
                    float secondaryDistance = Vector2.Distance(playerWorldPosition, secondaryTarget.position);
                    if (secondaryDistance < primaryDistance)
                    {
                        resolvedBossTarget = secondaryTarget;
                        resolvedBossRenderer = secondaryIntroRenderer;
                    }
                }

                Vector2 bossPosition = predictMovement
                    ? PredictTargetPosition(resolvedBossTarget, unscaledDelta)
                    : resolvedBossTarget.position;
                GetFramingBounds(resolvedBossTarget, resolvedBossRenderer, bossPosition,
                    out bossMinimum, out bossMaximum);

                if (useDualBossFraming && dualBossMovement != null)
                    BlendUpcomingBossAppearance(ref bossMinimum, ref bossMaximum);
            }

            if (includeSecondaryIntroTarget && secondaryIntroAnimator != null &&
                IsValidCameraTarget(secondaryIntroAnimator.transform))
            {
                Transform secondaryTarget = secondaryIntroAnimator.transform;
                GetFramingBounds(secondaryTarget, secondaryIntroRenderer, secondaryTarget.position,
                    out Vector2 secondaryMinimum, out Vector2 secondaryMaximum);
                bossMinimum = Vector2.Min(bossMinimum, secondaryMinimum);
                bossMaximum = Vector2.Max(bossMaximum, secondaryMaximum);
            }

            Vector2 minimumTargetPosition = Vector2.Min(playerMinimum, bossMinimum);
            Vector2 maximumTargetPosition = Vector2.Max(playerMaximum, bossMaximum);
            targetBounds.SetMinMax(minimumTargetPosition, maximumTargetPosition);
            Vector2 playerCenter = (playerMinimum + playerMaximum) * 0.5f;
            Vector2 bossCenter = (bossMinimum + bossMaximum) * 0.5f;
            Vector2 framingPoint = Vector2.Lerp(playerCenter, bossCenter, bossScreenWeight)
                                   + combatFramingOffset;
            if (useDualBossFraming)
                framingPoint = targetBounds.center;

            desiredPosition = new Vector3(framingPoint.x, framingPoint.y, cameraZ);

            float horizontalRadius = Mathf.Max(
                Mathf.Abs(framingPoint.x - minimumTargetPosition.x),
                Mathf.Abs(maximumTargetPosition.x - framingPoint.x));
            float verticalRadius = Mathf.Max(
                Mathf.Abs(framingPoint.y - minimumTargetPosition.y),
                Mathf.Abs(maximumTargetPosition.y - framingPoint.y));

            float aspect = Mathf.Max(0.01f, combatCamera.aspect);
            float requiredZoom = Mathf.Max(verticalRadius, horizontalRadius / aspect) + framingPadding;
            float targetSpread = Mathf.Max(
                maximumTargetPosition.y - minimumTargetPosition.y,
                (maximumTargetPosition.x - minimumTargetPosition.x) / aspect);
            float distanceZoom = minimumZoom + targetSpread * zoomPerDistance;
            float preferredZoom = Mathf.Clamp(distanceZoom, minimumZoom, maximumZoom);

            if (useDualBossFraming)
            {
                desiredZoom = Mathf.Clamp(requiredZoom, minimumZoom, maximumZoom);
            }
            else if (useManualCombatZoom)
            {
                float safeManualZoom = keepCombatantsFullyVisible
                    ? Mathf.Max(manualCombatZoom, requiredZoom)
                    : manualCombatZoom;
                desiredZoom = Mathf.Clamp(safeManualZoom, minimumZoom, maximumZoom);
            }
            else
            {
                // 자동 모드에서는 두 대상의 실제 Renderer Bounds가 잘리지 않는 크기를 우선한다.
                // 두 대상이 아주 멀어져도 Inspector의 Maximum Zoom보다 더 축소되지 않게 제한한다.
                desiredZoom = Mathf.Clamp(
                    Mathf.Max(requiredZoom, preferredZoom),
                    minimumZoom,
                    maximumZoom);
            }
            if (includeSecondaryIntroTarget)
                desiredZoom = Mathf.Max(desiredZoom, requiredZoom);
            return true;
        }

        private bool TryGetLivingBachelorFramingBounds(
            float unscaledDelta,
            bool predictMovement,
            out Vector2 minimum,
            out Vector2 maximum)
        {
            minimum = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
            maximum = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
            bool foundLivingBachelor = false;

            foreach (Bachelor bachelor in bachelors)
            {
                if (bachelor == null || !bachelor.IsAlive)
                    continue;

                Transform bachelorTransform = bachelor.transform;
                Vector2 bachelorPosition = predictMovement
                    ? PredictTargetPosition(bachelorTransform, unscaledDelta)
                    : bachelorTransform.position;

                bachelorFramingRenderers.TryGetValue(bachelor, out Renderer renderer);
                if (renderer == null)
                {
                    renderer = bachelor.GetComponentInChildren<SpriteRenderer>(true);
                    bachelorFramingRenderers[bachelor] = renderer;
                }

                GetFramingBounds(bachelorTransform, renderer, bachelorPosition,
                    out Vector2 bachelorMinimum, out Vector2 bachelorMaximum);
                minimum = Vector2.Min(minimum, bachelorMinimum);
                maximum = Vector2.Max(maximum, bachelorMaximum);
                foundLivingBachelor = true;
            }

            return foundLivingBachelor;
        }

        private void CreateCharacterShadows()
        {
            ClearCharacterShadows();

            if (!createCharacterShadows || player == null)
                return;

            playerShadowRenderer = CreateShadowRenderer("Player Combat Shadow", playerFramingRenderer);
            bossShadowRenderer = CreateShadowRenderer("Boss Combat Shadow", bossRevealRenderer);
            if (secondaryIntroRenderer != null &&
                secondaryIntroRenderer.TryGetComponent(out lotusShadowSource))
            {
                AddLotusShadow(secondaryIntroRenderer);
                lotusShadowSource.WaterEffectCreated += AddLotusShadow;
            }
            foreach (Bachelor bachelor in bachelors)
            {
                if (bachelor == null)
                    continue;

                SpriteRenderer source = bachelor.GetComponentInChildren<SpriteRenderer>(true);
                if (source == null || source.sprite == null)
                    continue;

                SpriteRenderer shadow = new GameObject(bachelor.name + " Ground Shadow").AddComponent<SpriteRenderer>();
                shadow.sprite = source.sprite;
                shadow.color = characterShadowColor;
                shadow.flipY = true;
                if (effectMaterial != null)
                    shadow.sharedMaterial = effectMaterial;

                Transform shadowTransform = shadow.transform;
                Vector3 sourceScale = source.transform.lossyScale;
                float projectedHeight = Mathf.Abs(sourceScale.y) * shadowProjectionScale;
                float groundY = source.bounds.min.y + bossShadowVerticalOffset;
                // Keep the reflected sprite's feet at groundY as its height is compressed.
                float pivotY = groundY + shadow.sprite.bounds.min.y * projectedHeight;
                shadowTransform.position = new Vector3(source.transform.position.x, pivotY, source.transform.position.z);
                shadowTransform.localScale = new Vector3(Mathf.Abs(sourceScale.x), projectedHeight, 1f);
                shadowTransform.SetParent(bachelor.transform, true);
                float localGroundY = shadowTransform.localPosition.y -
                    shadow.sprite.bounds.min.y * shadowTransform.localScale.y;
                bachelorShadows.Add((source, shadow, localGroundY));
            }
            UpdateCharacterShadows();
        }

        private void UpdateCombatantSorting()
        {
            if (!sortCombatantsByVerticalPosition)
                return;

            ApplyVerticalSorting(playerFramingRenderer, player.transform,
                player.transform.position.y - player.transform.position.y + playerSortingYOffset);
            ApplyVerticalSorting(bossRevealRenderer, GetCameraBossTarget(), bossSortingYOffset);
            KeepWaterAnimationBehindPlayer(bossRevealRenderer, bossAnimator);

            foreach (SpriteRenderer renderer in additionalCombatantRenderers)
            {
                if (renderer == null)
                    continue;

                ApplyVerticalSorting(renderer, renderer.transform, bossSortingYOffset);
                if (renderer == secondaryIntroRenderer)
                    KeepWaterAnimationBehindPlayer(renderer, secondaryIntroAnimator);
            }

            ApplySnailBrideProximitySorting();
        }

        private void KeepWaterAnimationBehindPlayer(Renderer renderer, Animator animator)
        {
            if (renderer == null || playerFramingRenderer == null || !IsPlayingWaterAnimation(animator))
                return;

            renderer.sortingOrder = Mathf.Min(renderer.sortingOrder, playerFramingRenderer.sortingOrder - 1);
        }

        private static bool IsPlayingWaterAnimation(Animator animator) =>
            animator != null && animator.isInitialized && animator.layerCount > 0 &&
            (IsWaterAnimation(animator.GetCurrentAnimatorStateInfo(0)) ||
             (animator.IsInTransition(0) && IsWaterAnimation(animator.GetNextAnimatorStateInfo(0))));

        private static bool IsWaterAnimation(AnimatorStateInfo state)
        {
            return state.IsTag("WaterSurface") ||
                   (state.IsTag("EmergingFromWater") && state.normalizedTime < 1f);
        }

        private void ApplySnailBrideProximitySorting()
        {
            if (!putPlayerBehindSnailBrideWhenClose ||
                snailBride == null ||
                playerFramingRenderer == null ||
                bossRevealRenderer == null ||
                !snailBride.gameObject.activeInHierarchy ||
                !bossRevealRenderer.gameObject.activeInHierarchy)
                return;

            float distanceSquared = ((Vector2)player.transform.position -
                                     (Vector2)snailBride.transform.position).sqrMagnitude;
            float thresholdSquared = snailBrideBehindDistance * snailBrideBehindDistance;
            if (distanceSquared > thresholdSquared || playerFramingRenderer.sortingOrder >= bossRevealRenderer.sortingOrder)
                return;

            // 거리 안에서는 Y 위치와 관계없이 플레이어를 우렁각시보다 확실히 뒤에 둔다.
            playerFramingRenderer.sortingLayerID = bossRevealRenderer.sortingLayerID;
            playerFramingRenderer.sortingOrder = bossRevealRenderer.sortingOrder -
                                                  Mathf.Max(1, snailBrideBehindSortingGap);
        }

        private void ApplyVerticalSorting(Renderer targetRenderer, Transform characterRoot, float sortingYOffset)
        {
            if (targetRenderer == null || characterRoot == null)
                return;

            targetRenderer.sortingLayerID = combatantSortingLayerId;
            targetRenderer.sortingOrder = -Mathf.RoundToInt(
                (characterRoot.position.y + sortingYOffset) * combatantSortingPrecision);
        }

        private SpriteRenderer CreateShadowRenderer(string objectName, Renderer targetRenderer)
        {
            if (targetRenderer is not SpriteRenderer targetSpriteRenderer || characterShadowMaterial == null)
                return null;

            GameObject shadowObject = new(objectName);
            SpriteRenderer shadowRenderer = shadowObject.AddComponent<SpriteRenderer>();
            shadowRenderer.sharedMaterial = characterShadowMaterial;
            shadowRenderer.color = characterShadowColor;
            shadowRenderer.sortingLayerID = targetSpriteRenderer.sortingLayerID;
            shadowRenderer.sortingOrder = targetSpriteRenderer.sortingOrder + shadowSortingOrderOffset;

            return shadowRenderer;
        }

        private void UpdateCharacterShadows()
        {
            PositionShadow(playerShadowRenderer, playerFramingRenderer,
                playerShadowVerticalOffset);
            PositionShadow(bossShadowRenderer, bossRevealRenderer,
                dualBossAttacks != null && IsPlayingWaterAnimation(bossAnimator)
                    ? waterShadowVerticalOffset
                    : bossShadowVerticalOffset);
            for (int i = lotusShadows.Count - 1; i >= 0; i--)
            {
                var (source, shadow) = lotusShadows[i];
                if (source == null)
                {
                    DestroyRuntimeObject(shadow != null ? shadow.gameObject : null);
                    lotusShadows.RemoveAt(i);
                    continue;
                }

                PositionLotusShadow(source, shadow);
            }

            foreach (var (source, shadow, localGroundY) in bachelorShadows)
            {
                if (shadow == null)
                    continue;

                shadow.enabled = source != null &&
                                 source.gameObject.activeInHierarchy && source.enabled && source.sprite != null;
                if (!shadow.enabled)
                    continue;

                if (shadow.sprite != source.sprite)
                {
                    shadow.sprite = source.sprite;
                    Transform shadowTransform = shadow.transform;
                    Vector3 localPosition = shadowTransform.localPosition;
                    localPosition.y = localGroundY + shadow.sprite.bounds.min.y * shadowTransform.localScale.y;
                    shadowTransform.localPosition = localPosition;
                }

                shadow.sortingLayerID = source.sortingLayerID;
                shadow.sortingOrder = source.sortingOrder + shadowSortingOrderOffset;
                shadow.maskInteraction = source.maskInteraction;
            }
        }

        private void AddLotusShadow(SpriteRenderer source)
        {
            SpriteRenderer shadow = CreateShadowRenderer(source.name + " Combat Shadow", source);
            if (shadow == null)
                return;

            lotusShadows.Add((source, shadow));
            PositionLotusShadow(source, shadow);
        }

        private void PositionLotusShadow(SpriteRenderer source, SpriteRenderer shadow)
        {
            float verticalOffset = source == secondaryIntroRenderer && !IsPlayingWaterAnimation(secondaryIntroAnimator)
                ? secondaryBossShadowVerticalOffset
                : waterShadowVerticalOffset;
            PositionShadow(shadow, source, verticalOffset);
        }

        private void PositionShadow(SpriteRenderer shadowRenderer, Renderer targetRenderer,
            float verticalOffset)
        {
            if (shadowRenderer == null || targetRenderer is not SpriteRenderer targetSpriteRenderer)
                return;

            bool shouldShow = targetSpriteRenderer.gameObject.activeInHierarchy &&
                              targetSpriteRenderer.enabled && targetSpriteRenderer.sprite != null;
            shadowRenderer.enabled = shouldShow;
            if (!shouldShow)
                return;

            shadowRenderer.sprite = targetSpriteRenderer.sprite;
            Color tint = characterShadowColor;
            tint.a *= targetSpriteRenderer.color.a;
            shadowRenderer.color = tint;
            shadowRenderer.sortingLayerID = targetSpriteRenderer.sortingLayerID;
            shadowRenderer.sortingOrder = targetSpriteRenderer.sortingOrder + shadowSortingOrderOffset;
            shadowRenderer.maskInteraction = targetSpriteRenderer.maskInteraction;

            Transform sourceTransform = targetSpriteRenderer.transform;
            Vector3 sourceScale = sourceTransform.lossyScale;
            shadowRenderer.flipX = targetSpriteRenderer.flipX ^ (sourceScale.x < 0f);
            shadowRenderer.flipY = targetSpriteRenderer.flipY ^ (sourceScale.y < 0f);
            shadowRenderer.transform.SetPositionAndRotation(
                sourceTransform.position + Vector3.up * verticalOffset,
                sourceTransform.rotation);
            shadowRenderer.transform.localScale = new Vector3(
                Mathf.Abs(sourceScale.x),
                Mathf.Abs(sourceScale.y),
                Mathf.Abs(sourceScale.z));

            shadowPropertyBlock.Clear();
            shadowPropertyBlock.SetFloat(ShadowPivotYId, targetSpriteRenderer.sprite.bounds.min.y);
            shadowPropertyBlock.SetFloat(ShadowProjectionScaleId, -Mathf.Abs(shadowProjectionScale));
            shadowPropertyBlock.SetFloat(ShadowProjectionSkewId, shadowProjectionSkew);
            shadowRenderer.SetPropertyBlock(shadowPropertyBlock);
        }

        private void ClearCharacterShadows()
        {
            DestroyRuntimeObject(playerShadowRenderer != null ? playerShadowRenderer.gameObject : null);
            DestroyRuntimeObject(bossShadowRenderer != null ? bossShadowRenderer.gameObject : null);

            playerShadowRenderer = null;
            bossShadowRenderer = null;
            if (lotusShadowSource != null)
                lotusShadowSource.WaterEffectCreated -= AddLotusShadow;
            lotusShadowSource = null;
            foreach (var (_, shadow) in lotusShadows)
                DestroyRuntimeObject(shadow != null ? shadow.gameObject : null);
            lotusShadows.Clear();

            foreach (var (_, shadow, _) in bachelorShadows)
                DestroyRuntimeObject(shadow != null ? shadow.gameObject : null);
            bachelorShadows.Clear();
        }

        private void CreatePlayerDamageFlash()
        {
            ClearPlayerDamageFlash();

            if (!enablePlayerDamageFlash ||
                playerFramingRenderer is not SpriteRenderer ||
                (playerDamageFlashSprite == null && characterShadowMaterial == null))
            {
                return;
            }

            GameObject flashObject = new("Player Damage Flash");
            playerDamageFlashRenderer = flashObject.AddComponent<SpriteRenderer>();
            playerDamageFlashRenderer.enabled = false;
            UpdatePlayerDamageFlashRenderer();
        }

        private void UpdatePlayerDamageFlashRenderer()
        {
            if (playerDamageFlashRenderer == null ||
                playerFramingRenderer is not SpriteRenderer sourceRenderer)
            {
                return;
            }

            bool hasCustomSprite = playerDamageFlashSprite != null;
            playerDamageFlashRenderer.sprite = hasCustomSprite ? playerDamageFlashSprite : sourceRenderer.sprite;
            Material flashMaterial = hasCustomSprite
                ? (effectMaterial != null ? effectMaterial : sourceRenderer.sharedMaterial)
                : characterShadowMaterial;
            if (playerDamageFlashRenderer.sharedMaterial != flashMaterial)
                playerDamageFlashRenderer.sharedMaterial = flashMaterial;
            playerDamageFlashRenderer.color = new Color(1f, 1f, 1f, playerDamageFlashRenderer.color.a);
            playerDamageFlashRenderer.sortingLayerID = sourceRenderer.sortingLayerID;
            playerDamageFlashRenderer.sortingOrder = sourceRenderer.sortingOrder + 1;
            playerDamageFlashRenderer.maskInteraction = sourceRenderer.maskInteraction;
            playerDamageFlashRenderer.flipX = sourceRenderer.flipX;
            playerDamageFlashRenderer.flipY = sourceRenderer.flipY;
            playerDamageFlashRenderer.drawMode = hasCustomSprite ? SpriteDrawMode.Simple : sourceRenderer.drawMode;
            if (!hasCustomSprite)
                playerDamageFlashRenderer.size = sourceRenderer.size;
            playerDamageFlashRenderer.spriteSortPoint = sourceRenderer.spriteSortPoint;

            Transform sourceTransform = sourceRenderer.transform;
            playerDamageFlashRenderer.transform.SetPositionAndRotation(
                sourceTransform.position, sourceTransform.rotation);
            playerDamageFlashRenderer.transform.localScale = sourceTransform.lossyScale;

            if (hasCustomSprite)
            {
                playerDamageFlashRenderer.SetPropertyBlock(null);
                return;
            }

            shadowPropertyBlock.Clear();
            shadowPropertyBlock.SetFloat(ShadowPivotYId,
                sourceRenderer.sprite != null ? sourceRenderer.sprite.bounds.min.y : 0f);
            shadowPropertyBlock.SetFloat(ShadowProjectionScaleId, 1f);
            shadowPropertyBlock.SetFloat(ShadowProjectionSkewId, 0f);
            playerDamageFlashRenderer.SetPropertyBlock(shadowPropertyBlock);
        }

        private void PlayPlayerDamageFlash()
        {
            if (!enablePlayerDamageFlash || playerDamageFlashRenderer == null)
                return;

            if (playerDamageFlashRoutine != null)
                StopCoroutine(playerDamageFlashRoutine);

            playerDamageFlashRoutine = StartCoroutine(PlayerDamageFlashRoutine());
        }

        private IEnumerator PlayerDamageFlashRoutine()
        {
            UpdatePlayerDamageFlashRenderer();
            playerDamageFlashRenderer.color = Color.white;
            playerDamageFlashRenderer.enabled = true;
            for (float elapsed = 0f; elapsed < 0.3f && playerDamageFlashRenderer != null;
                 elapsed += Time.unscaledDeltaTime)
            {
                yield return null;
                if (playerDamageFlashRenderer != null)
                    playerDamageFlashRenderer.color = new Color(1f, 1f, 1f, 1f - elapsed / 0.3f);
            }

            if (playerDamageFlashRenderer != null)
                playerDamageFlashRenderer.enabled = false;
            playerDamageFlashRoutine = null;
        }

        private void ClearPlayerDamageFlash()
        {
            if (playerDamageFlashRoutine != null)
            {
                StopCoroutine(playerDamageFlashRoutine);
                playerDamageFlashRoutine = null;
            }

            DestroyRuntimeObject(playerDamageFlashRenderer != null
                ? playerDamageFlashRenderer.gameObject
                : null);
            playerDamageFlashRenderer = null;
        }

        private static void DestroyRuntimeObject(Object target)
        {
            if (target != null)
                Destroy(target);
        }

        private void BlendUpcomingBossAppearance(ref Vector2 minimum, ref Vector2 maximum)
        {
            Transform primary = GetCameraBossTarget();
            Transform secondary = secondaryIntroAnimator != null ? secondaryIntroAnimator.transform : null;
            dualBossMovement.TryGetAppearancePreview(primary, out Vector2 primaryPosition, out float primaryProgress);
            Vector2 playerPosition = player.transform.position;
            Transform target = primary;
            Renderer renderer = bossRevealRenderer;
            Vector2 position = primaryPosition;
            float progress = primaryProgress;

            if (IsValidCameraTarget(secondary))
            {
                dualBossMovement.TryGetAppearancePreview(secondary, out Vector2 secondaryPosition, out float secondaryProgress);
                progress = Mathf.Max(progress, secondaryProgress);
                if ((secondaryPosition - playerPosition).sqrMagnitude < (primaryPosition - playerPosition).sqrMagnitude)
                {
                    target = secondary;
                    renderer = secondaryIntroRenderer;
                    position = secondaryPosition;
                }
            }

            if (progress <= 0f)
                return;

            GetFramingBounds(target, renderer, position, out Vector2 upcomingMinimum, out Vector2 upcomingMaximum);
            minimum = Vector2.Lerp(minimum, upcomingMinimum, progress);
            maximum = Vector2.Lerp(maximum, upcomingMaximum, progress);
        }

        private static void GetFramingBounds(Transform target, Renderer targetRenderer,
            Vector2 predictedRootPosition, out Vector2 minimum, out Vector2 maximum)
        {
            if (targetRenderer == null || !targetRenderer.gameObject.activeInHierarchy)
            {
                minimum = predictedRootPosition;
                maximum = predictedRootPosition;
                return;
            }

            Bounds rendererBounds = targetRenderer.bounds;
            Vector2 predictionOffset = predictedRootPosition - (Vector2)target.position;
            minimum = (Vector2)rendererBounds.min + predictionOffset;
            maximum = (Vector2)rendererBounds.max + predictionOffset;
        }

        private bool IsValidCameraTarget(Transform target)
        {
            return target != null && target.gameObject.activeInHierarchy;
        }

        private void ResolveIntroReferences()
        {
            if (bossCombatBehaviour == null && boss != null)
                bossCombatBehaviour = boss;

            Transform target = GetCameraBossTarget();
            if (target == null)
                return;

            if (bossAnimator == null)
                bossAnimator = target.GetComponentInChildren<Animator>(true);

            if (bossRevealRenderer == null)
                bossRevealRenderer = target.GetComponentInChildren<SpriteRenderer>(true);
        }

        private void TryStartBattleIntro()
        {
            if (!playBattleIntro || battleIntroRoutine != null || !IsBossBeginningToAppear())
                return;

            cameraMode = CameraMode.IntroCinematic;
            battleIntroRoutine = StartCoroutine(BattleIntroRoutine());
        }

        private bool IsBossBeginningToAppear()
        {
            if (bossRevealRenderer == null)
            {
                Transform target = GetCameraBossTarget();
                if (target == null)
                    return false;

                Vector3 viewportPoint = combatCamera.WorldToViewportPoint(target.position);
                return viewportPoint.z > 0f &&
                       viewportPoint.x >= 0f && viewportPoint.x <= 1f &&
                       viewportPoint.y >= 0f && viewportPoint.y <= 1f;
            }

            Bounds bounds = bossRevealRenderer.bounds;
            Vector3 bottomLeft = combatCamera.WorldToViewportPoint(
                new Vector3(bounds.min.x, bounds.min.y, bounds.center.z));
            Vector3 topRight = combatCamera.WorldToViewportPoint(
                new Vector3(bounds.max.x, bounds.max.y, bounds.center.z));

            if (bottomLeft.z <= 0f && topRight.z <= 0f)
                return false;

            float minimumX = Mathf.Min(bottomLeft.x, topRight.x);
            float maximumX = Mathf.Max(bottomLeft.x, topRight.x);
            float minimumY = Mathf.Min(bottomLeft.y, topRight.y);
            float maximumY = Mathf.Max(bottomLeft.y, topRight.y);

            return maximumX >= 0f && minimumX <= 1f &&
                   maximumY >= 0f && minimumY <= 1f;
        }

        private IEnumerator BattleIntroRoutine()
        {
            FreezePlayerForIntro();

            Vector3 cameraPositionBeforeFocus = transform.position;
            Transform bossTarget = GetCameraBossTarget();

            GetFramingBounds(bossTarget, bossRevealRenderer, bossTarget.position,
                out Vector2 bossMinimum, out Vector2 bossMaximum);
            Vector2 focusPoint = (bossMinimum + bossMaximum) * 0.5f + bossFocusOffset;
            Vector3 focusPosition = new(focusPoint.x, focusPoint.y, cameraZ);
            float focusHorizontalRadius = (bossMaximum.x - bossMinimum.x) * 0.5f;
            float focusVerticalRadius = (bossMaximum.y - bossMinimum.y) * 0.5f;
            float focusRequiredZoom = Mathf.Max(
                focusVerticalRadius,
                focusHorizontalRadius / Mathf.Max(0.01f, combatCamera.aspect)) + bossFocusPadding;
            float safeBossFocusZoom = Mathf.Max(bossFocusZoom, focusRequiredZoom);
            yield return MoveCameraUnscaled(focusPosition, safeBossFocusZoom, bossFocusDuration);

            // 장화홍련 이외의 보스는 카메라 확대 직후 컷인을 먼저 보여준다.
            if (dualBossAttacks == null)
                yield return PlayBossIntroCutInCamera();

            PlayAdditionalIntroIdleAnimations();
            bool hasPreCombatAnimation = !string.IsNullOrWhiteSpace(bossPreCombatAnimationState);
            bool playedDualBossSubmergeAfterPreview = false;

            if (beforeBossAnimationDelay > 0f)
                yield return new WaitForSecondsRealtime(beforeBossAnimationDelay);

            if (IsolateBossPreviewAnimator())
            {
                yield return PlayIntroAnimationAndWait(bossAnimator, bossPreviewAnimationState);
                if (!string.IsNullOrEmpty(bossFollowUpPreviewState))
                {
                    yield return new WaitForSecondsRealtime(0.18f);
                    yield return PlayIntroAnimationAndWait(bossAnimator, bossFollowUpPreviewState);
                }
            }

            // 장화홍련전은 장화 등장 애니메이션을 먼저 보여준 뒤 컷인을 재생한다.
            if (dualBossAttacks != null)
                yield return PlayBossIntroCutInCamera();

            // 장화홍련전에서는 장화 등장과 컷인이 끝난 직후 장화의 입수 애니메이션을 재생한다.
            if (dualBossAttacks != null && hasPreCombatAnimation)
            {
                yield return PlayIntroAnimationAndWait(bossAnimator, bossPreCombatAnimationState);
                RestoreBossPreviewAnimatorBools();
                TryPlayBossAnimation(bossIdleAnimationState, out _, out _);
                playedDualBossSubmergeAfterPreview = true;
            }

            if (secondaryIntroAnimator != null && !string.IsNullOrEmpty(secondaryIntroPreviewState))
            {
                yield return new WaitForSecondsRealtime(0.25f);
                Transform secondaryTarget = secondaryIntroAnimator.transform;
                GetFramingBounds(secondaryTarget, secondaryIntroRenderer, secondaryTarget.position,
                    out Vector2 secondaryMin, out Vector2 secondaryMax);
                Vector2 secondaryCenter = (secondaryMin + secondaryMax) * 0.5f + bossFocusOffset;
                Vector3 secondaryFocus = new(secondaryCenter.x, secondaryCenter.y, cameraZ);
                yield return MoveCameraUnscaled(secondaryFocus, bossFocusZoom, bossFocusDuration);
                yield return PlayIntroAnimationAndWait(secondaryIntroAnimator, secondaryIntroPreviewState);
            }

            if (afterBossAnimationDelay > 0f)
                yield return new WaitForSecondsRealtime(afterBossAnimationDelay);

            // 공격 Bool을 유지하면 비루프 공격 State가 마지막 프레임에서 멈춘다.
            // 플레이어 화면으로 복귀하고 잠시 대기하는 동안까지 이 자세를 그대로 보여준다.
            if (!hasPreCombatAnimation)
            {
                yield return MoveCameraUnscaled(
                    cameraPositionBeforeFocus,
                    playerReturnZoom,
                    returnToPlayerDuration);

                if (beforeCombatDelay > 0f)
                    yield return new WaitForSecondsRealtime(beforeCombatDelay);
            }

            // 플레이어 화면에 머무는 동안에는 공격 마지막 프레임을 유지한다.
            // 전투 프레이밍이 시작되기 직전에 Idle로 전환해, 보스가 다시 보일 때는 Idle 상태가 되게 한다.
            if (!hasPreCombatAnimation)
            {
                RestoreBossPreviewAnimatorBools();
                TryPlayBossAnimation(bossIdleAnimationState, out _, out _);
            }

            if (TryCalculateCombatFraming(Mathf.Max(Time.unscaledDeltaTime, 0.0001f), false,
                    out Vector3 combatPosition, out float combatZoom, out _, hasPreCombatAnimation))
            {
                yield return MoveCameraUnscaled(combatPosition, combatZoom, combatFramingDuration);
            }

            // 모든 보스는 전투 카메라 확대와 컷인 UI가 끝난 다음 인트로 애니메이션을 재생한다.
            if (hasPreCombatAnimation && !playedDualBossSubmergeAfterPreview)
            {
                yield return PlayIntroAnimationAndWait(bossAnimator, bossPreCombatAnimationState);
                RestoreBossPreviewAnimatorBools();
                TryPlayBossAnimation(bossIdleAnimationState, out _, out _);
            }

            previousTargetPositions.Clear();
            EnablePlayerControl();

            // Player.OnEnable에서 입력 이벤트 구독이 복구된 다음에만 적 AI를 시작한다.
            // 같은 프레임에 모두 켜면 적 Update가 먼저 실행되어 선공할 수 있다.
            yield return null;
            while (!IsPlayerControlReady())
                yield return null;

            TryPlayIntroAnimation(secondaryIntroAnimator, secondaryIntroCombatStartState, out _, out _);
            EnableEnemyCombatants();
            cameraMode = CameraMode.Combat;
            battleIntroCompleted = true;
            battleIntroRoutine = null;
        }

        private IEnumerator PlayBossIntroCutInCamera()
        {
            if (bossIntroCutIn == null || !bossIntroCutIn.Play())
                yield break;

            Vector3 cameraPositionBeforeCutIn = transform.position;
            float cameraZoomBeforeCutIn = combatCamera.orthographicSize;
            float visibleWorldWidth = cameraZoomBeforeCutIn * 2f * combatCamera.aspect;
            Vector3 cutInCameraPosition = cameraPositionBeforeCutIn +
                                          Vector3.left * (visibleWorldWidth * bossIntroCutIn.BossScreenOffset);
            float cutInCameraZoom = snailBride != null
                ? cameraZoomBeforeCutIn * snailBrideCutInZoomMultiplier
                : cameraZoomBeforeCutIn;

            yield return MoveCameraUnscaled(
                cutInCameraPosition,
                cutInCameraZoom,
                cutInCameraShiftDuration);

            while (bossIntroCutIn.IsPlaying)
                yield return null;

            yield return MoveCameraUnscaled(
                cameraPositionBeforeCutIn,
                cameraZoomBeforeCutIn,
                cutInCameraReturnDuration);
        }

        private IEnumerator PlayBattleStartTitle()
        {
            if (battleStartTitleSprite == null)
                yield break;

            battleStartTitleOverlay = new GameObject(
                "Battle Start Title Overlay",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler));

            Canvas canvas = battleStartTitleOverlay.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue;

            CanvasScaler scaler = battleStartTitleOverlay.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            GameObject imageObject = new("Boss Name", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            imageObject.transform.SetParent(battleStartTitleOverlay.transform, false);
            Image image = imageObject.GetComponent<Image>();
            image.sprite = battleStartTitleSprite;
            image.preserveAspect = true;
            image.raycastTarget = false;

            RectTransform imageRect = image.rectTransform;
            imageRect.anchorMin = imageRect.anchorMax = new Vector2(0.5f, 0.5f);
            imageRect.pivot = new Vector2(0.5f, 0.5f);
            imageRect.sizeDelta = battleStartTitleSprite.rect.size * battleStartTitleScale;

            float fallDuration = Mathf.Max(0.01f, battleStartTitleFallDuration);
            Vector2 startPosition = Vector2.up * battleStartTitleFallHeight;
            for (float elapsed = 0f; elapsed < fallDuration; elapsed += Time.unscaledDeltaTime)
            {
                float progress = Mathf.Clamp01(elapsed / fallDuration);
                float accelerated = progress * progress * progress;
                imageRect.anchoredPosition = Vector2.LerpUnclamped(startPosition, Vector2.zero, accelerated);
                yield return null;
            }

            imageRect.anchoredPosition = Vector2.zero;
            battleStartImpactCameraPosition = transform.position;
            battleStartImpactShaking = true;

            float holdDuration = Mathf.Max(0f, battleStartTitleHoldDuration);
            for (float elapsed = 0f; elapsed < holdDuration; elapsed += Time.unscaledDeltaTime)
            {
                if (elapsed < battleStartImpactShakeDuration && battleStartImpactShakeStrength > 0f)
                {
                    float falloff = 1f - Mathf.Clamp01(elapsed / Mathf.Max(0.01f, battleStartImpactShakeDuration));
                    Vector2 offset = Random.insideUnitCircle * (battleStartImpactShakeStrength * falloff);
                    transform.position = battleStartImpactCameraPosition + new Vector3(offset.x, offset.y, 0f);
                }
                else
                {
                    transform.position = battleStartImpactCameraPosition;
                }

                yield return null;
            }

            ClearBattleStartTitle();
        }

        private void ClearBattleStartTitle()
        {
            if (battleStartImpactShaking)
            {
                transform.position = battleStartImpactCameraPosition;
                battleStartImpactShaking = false;
            }

            if (battleStartTitleOverlay != null)
            {
                Destroy(battleStartTitleOverlay);
                battleStartTitleOverlay = null;
            }
        }

        private void FocusDefeatedBachelor(Bachelor bachelor, Renderer renderer)
        {
            if (cameraMode != CameraMode.Combat || externalCameraControl)
                return;

            GetFramingBounds(bachelor.transform, renderer, bachelor.transform.position,
                out Vector2 minimum, out Vector2 maximum);
            Bounds framing = new();
            framing.SetMinMax(minimum, maximum);
            if (Time.unscaledTime < bachelorDefeatFocusUntil)
                framing.Encapsulate(defeatedBachelorBounds);
            defeatedBachelorBounds = framing;
            bachelorDefeatFocusUntil = Time.unscaledTime + 0.32f;
        }

        public IEnumerator FocusDefeatedBoss()
        {
            CancelSnailBrideFocus();
            cameraMode = CameraMode.IntroCinematic;
            recoveryFeedback?.Clear();
            SetAttackWarning(dualBossWarningMarker, null);
            SetAttackWarning(pondHandWarningMarker, null);

            if (TryGetDefeatedBossFraming(null, out Vector3 center, out float fit))
                yield return MoveCameraUnscaled(center, Mathf.Max(bossFocusZoom, fit), 0.4f);
        }

        private bool TryGetDefeatedBossFraming(SpriteRenderer overrideSprite, out Vector3 position, out float fit)
        {
            position = transform.position;
            fit = combatCamera.orthographicSize;
            Transform target = overrideSprite != null ? overrideSprite.transform : GetCameraBossTarget();
            if (target == null)
                return false;

            Renderer renderer = overrideSprite != null ? overrideSprite : bossRevealRenderer;
            GetFramingBounds(target, renderer, target.position, out Vector2 minimum, out Vector2 maximum);
            if (!string.IsNullOrWhiteSpace(pairedBossDeathState) &&
                secondaryIntroAnimator != null && IsValidCameraTarget(secondaryIntroAnimator.transform))
            {
                Transform secondTarget = secondaryIntroAnimator.transform;
                GetFramingBounds(secondTarget, secondaryIntroRenderer, secondTarget.position,
                    out Vector2 secondMinimum, out Vector2 secondMaximum);
                minimum = Vector2.Min(minimum, secondMinimum);
                maximum = Vector2.Max(maximum, secondMaximum);
            }
            Vector2 center = (minimum + maximum) * 0.5f;
            Vector2 extent = (maximum - minimum) * 0.5f;
            fit = Mathf.Max(extent.y, extent.x / Mathf.Max(0.01f, combatCamera.aspect)) + bossFocusPadding;
            position = new Vector3(center.x, center.y, cameraZ);
            return true;
        }

        public Coroutine StartDefeatFreeze(SpriteRenderer overrideSprite = null)
        {
            if (defeatFreeze == null)
                defeatFreeze = StartCoroutine(FreezeDefeat(overrideSprite));
            return defeatFreeze;
        }

        private IEnumerator FreezeDefeat(SpriteRenderer overrideSprite)
        {
            const float duration = 1f;
            CancelSnailBrideFocus();
            defeatPreviousTimeScale = Time.timeScale;

            defeatLockedInput = player != null ? player.InputCompo : null;
            defeatLockedInput?.SetPanelOpen(this, true);
            Time.timeScale = 0f;

            defeatPrimarySprite = overrideSprite != null ? overrideSprite : bossRevealRenderer as SpriteRenderer;
            defeatSecondarySprite = !string.IsNullOrWhiteSpace(pairedBossDeathState) ? secondaryIntroRenderer : null;
            defeatPrimaryColor = defeatPrimarySprite != null ? defeatPrimarySprite.color : Color.white;
            defeatSecondaryColor = defeatSecondarySprite != null ? defeatSecondarySprite.color : Color.white;
            defeatFlashBlack = true;
            ApplyDefeatFlash();

            BattleHUDController hud = FindAnyObjectByType<BattleHUDController>();
            float initialFill = hud != null ? hud.BeginBossDefeatDrain() : 0f;
            Vector3 startingPosition = transform.position;
            float startingZoom = combatCamera.orthographicSize;
            bool frameBoss = TryGetDefeatedBossFraming(overrideSprite, out Vector3 focusPosition, out float fit)
                && !externalCameraControl;
            float focusZoom = Mathf.Max(startingZoom * 0.85f, fit);
            double start = Time.realtimeSinceStartupAsDouble;
            float progress = 0f;
            while (progress < 1f)
            {
                yield return null;
                progress = Mathf.Clamp01((float)((Time.realtimeSinceStartupAsDouble - start) / duration));
                defeatFlashBlack = Mathf.Repeat(progress * 3f, 1f) < 0.5f;
                if (frameBoss && !externalCameraControl)
                {
                    float focusProgress = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(progress / 0.28f));
                    transform.position = Vector3.Lerp(startingPosition, focusPosition, focusProgress);
                    combatCamera.orthographicSize = Mathf.Lerp(startingZoom, focusZoom, focusProgress);
                }
                if (hud != null)
                    hud.SetBossDefeatFill(Mathf.Lerp(initialFill, 0f, progress));
            }
            RestoreDefeatFreeze();
        }

        private void ApplyDefeatFlash()
        {
            ApplyDefeatFlash(defeatPrimarySprite, defeatPrimaryColor);
            ApplyDefeatFlash(defeatSecondarySprite, defeatSecondaryColor);
        }

        private void ApplyDefeatFlash(SpriteRenderer sprite, Color original)
        {
            if (sprite != null)
                sprite.color = defeatFlashBlack ? new Color(0f, 0f, 0f, original.a) : original;
        }

        private void RestoreDefeatFreeze()
        {
            if (defeatPrimarySprite != null)
                defeatPrimarySprite.color = defeatPrimaryColor;
            if (defeatSecondarySprite != null)
                defeatSecondarySprite.color = defeatSecondaryColor;
            defeatLockedInput?.SetPanelOpen(this, false);
            defeatLockedInput = null;
            Time.timeScale = defeatPreviousTimeScale;
            Time.fixedDeltaTime = originalFixedDeltaTime * defeatPreviousTimeScale;
            defeatFreeze = null;
        }

        public IEnumerator PlayBossDefeat()
        {
            if (dualBossMovement != null)
                dualBossMovement.StopForDefeat();

            if (bossCombatBehaviour != null)
            {
                foreach (MonoBehaviour behaviour in bossCombatBehaviour.GetComponentsInChildren<MonoBehaviour>())
                    behaviour.StopAllCoroutines();
                bossCombatBehaviour.enabled = false;
            }

            Coroutine focus = StartCoroutine(FocusDefeatedBoss());
            float deathEndTime = Time.time;
            if (!string.IsNullOrWhiteSpace(pairedBossDeathState))
            {
                float primaryDuration = StartBossDeathAnimation(bossAnimator);
                float secondaryDuration = StartBossDeathAnimation(secondaryIntroAnimator);
                deathEndTime += Mathf.Max(primaryDuration, secondaryDuration);
            }

            if (focus != null)
                yield return focus;

            float remainingDeathTime = deathEndTime - Time.time;
            if (remainingDeathTime > 0f)
                yield return new WaitForSeconds(remainingDeathTime);

            SpriteRenderer primary = bossRevealRenderer as SpriteRenderer;
            Color primaryColor = primary != null ? primary.color : Color.white;
            Color secondaryColor = secondaryIntroRenderer != null ? secondaryIntroRenderer.color : Color.white;
            const float duration = 0.55f;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                float alpha = 1f - Mathf.SmoothStep(0f, 1f, elapsed / duration);
                FadeDefeatedSprite(primary, primaryColor, alpha);
                FadeDefeatedSprite(secondaryIntroRenderer, secondaryColor, alpha);
                yield return null;
            }

            if (bossCombatBehaviour != null)
                bossCombatBehaviour.gameObject.SetActive(false);
            else
                FadeDefeatedSprite(primary, primaryColor, 0f);
            ClearCharacterShadows();
        }

        private float StartBossDeathAnimation(Animator animator)
        {
            if (!TryPlayIntroAnimation(animator, pairedBossDeathState, out _, out _))
                return 0f;

            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
            return state.length / Mathf.Max(0.01f, Mathf.Abs(animator.speed * state.speed * state.speedMultiplier));
        }

        private static void FadeDefeatedSprite(SpriteRenderer sprite, Color color, float alpha)
        {
            if (sprite == null)
                return;

            color.a *= alpha;
            sprite.color = color;
        }

        public IEnumerator FrameShopLanding(Vector3 shopPosition)
        {
            cameraMode = CameraMode.IntroCinematic;
            Vector3 viewCenter = shopPosition + Vector3.up * 1.5f;
            viewCenter.z = cameraZ;
            yield return MoveCameraUnscaled(viewCenter, playerReturnZoom, 0.4f);
        }

        public void FollowFallingShop(Vector3 shopPosition, Vector3 initialOffset, float progress)
        {
            Vector3 cameraPosition = shopPosition + Vector3.Lerp(initialOffset, Vector3.zero, progress);
            cameraPosition.z = cameraZ;
            transform.position = cameraPosition;
        }

        public IEnumerator ReturnCameraToPlayer(Transform playerTarget)
        {
            Vector3 targetPosition = playerTarget != null ? playerTarget.position : transform.position;
            targetPosition.z = cameraZ;
            yield return MoveCameraUnscaled(targetPosition, stageEntryCameraZoom, 0.4f);

            cameraMode = CameraMode.PostCombat;
        }

        private IEnumerator MoveCameraUnscaled(Vector3 targetPosition, float targetZoom, float duration)
        {
            Vector3 startPosition = transform.position;
            float startZoom = combatCamera.orthographicSize;

            if (duration <= 0f)
            {
                transform.position = targetPosition;
                combatCamera.orthographicSize = targetZoom;
                yield break;
            }

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float progress = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
                transform.position = Vector3.LerpUnclamped(startPosition, targetPosition, progress);
                combatCamera.orthographicSize = Mathf.LerpUnclamped(startZoom, targetZoom, progress);
                yield return null;
            }

            transform.position = targetPosition;
            combatCamera.orthographicSize = targetZoom;
        }

        private IEnumerator PlayIntroAnimationAndWait(Animator animator, string stateName)
        {
            if (!TryPlayIntroAnimation(animator, stateName,
                    out int fullPathHash, out int shortNameHash))
                yield break;

            float elapsed = 0f;
            bool enteredPreviewState = false;

            while (elapsed < bossAnimationMaximumWait)
            {
                elapsed += Time.unscaledDeltaTime;
                AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
                bool isPreviewState = stateInfo.fullPathHash == fullPathHash ||
                                      stateInfo.shortNameHash == shortNameHash;

                if (isPreviewState)
                {
                    enteredPreviewState = true;
                    if (stateInfo.normalizedTime >= 1f && !animator.IsInTransition(0))
                        yield break;
                }
                else if (enteredPreviewState)
                {
                    yield break;
                }

                yield return null;
            }

            Debug.LogWarning($"보스 미리보기 애니메이션 '{stateName}' 종료를 제한 시간 안에 확인하지 못했습니다.", this);
        }

        private bool IsolateBossPreviewAnimator()
        {
            if (bossAnimator == null)
                return false;

            bool usesPreviewBool = !string.IsNullOrWhiteSpace(bossPreviewAnimationBool);
            int previewBoolHash = usesPreviewBool
                ? Animator.StringToHash(bossPreviewAnimationBool)
                : 0;

            if (usesPreviewBool)
            {
                bool hasBoolParameter = false;
                foreach (AnimatorControllerParameter parameter in bossAnimator.parameters)
                {
                    if (parameter.nameHash != previewBoolHash ||
                        parameter.type != AnimatorControllerParameterType.Bool)
                        continue;

                    hasBoolParameter = true;
                    break;
                }

                if (!hasBoolParameter)
                {
                    Debug.LogWarning(
                        $"Animator에 Bool 파라미터 '{bossPreviewAnimationBool}'가 없어 보스 연출 유지 기능을 사용할 수 없습니다.",
                        this);
                    return false;
                }
            }

            previewAnimatorBoolSnapshot.Clear();

            foreach (AnimatorControllerParameter parameter in bossAnimator.parameters)
            {
                if (parameter.type != AnimatorControllerParameterType.Bool)
                    continue;

                int parameterHash = parameter.nameHash;
                previewAnimatorBoolSnapshot[parameterHash] = bossAnimator.GetBool(parameterHash);

                if ((usesPreviewBool && parameterHash == previewBoolHash) ||
                    IsPreservedPreviewBool(parameter.name))
                    continue;

                // Idle/Walk/다른 공격 Bool을 끄면 Any State가 미리보기 State를 방해할 수 없습니다.
                bossAnimator.SetBool(parameterHash, false);
            }

            if (usesPreviewBool)
                bossAnimator.SetBool(previewBoolHash, true);

            previewAnimatorIsolated = true;
            return true;
        }

        private bool IsPreservedPreviewBool(string parameterName)
        {
            if (bossPreviewPreservedBools == null)
                return false;

            foreach (string preservedBool in bossPreviewPreservedBools)
            {
                if (string.Equals(parameterName, preservedBool, System.StringComparison.Ordinal))
                    return true;
            }

            return false;
        }

        private void RestoreBossPreviewAnimatorBools()
        {
            if (!previewAnimatorIsolated)
                return;

            if (bossAnimator != null)
            {
                foreach (KeyValuePair<int, bool> boolState in previewAnimatorBoolSnapshot)
                    bossAnimator.SetBool(boolState.Key, boolState.Value);
            }

            previewAnimatorBoolSnapshot.Clear();
            previewAnimatorIsolated = false;
        }

        private void SuspendAdditionalCombatBehavioursForIntro()
        {
            if (!playBattleIntro || introAdditionalCombatBehaviours == null)
                return;

            additionalBehaviourEnabledBeforeIntro =
                new bool[introAdditionalCombatBehaviours.Length];

            for (int i = 0; i < introAdditionalCombatBehaviours.Length; i++)
            {
                MonoBehaviour behaviour = introAdditionalCombatBehaviours[i];
                if (behaviour == null)
                    continue;

                additionalBehaviourEnabledBeforeIntro[i] = behaviour.enabled;
                behaviour.enabled = false;
            }
        }

        private void PlayAdditionalIntroIdleAnimations()
        {
            if (introAdditionalIdleAnimators == null ||
                string.IsNullOrWhiteSpace(introAdditionalIdleAnimationState))
                return;

            int fullPathHash = Animator.StringToHash(
                $"Base Layer.{introAdditionalIdleAnimationState}");
            int shortNameHash = Animator.StringToHash(
                introAdditionalIdleAnimationState);

            foreach (Animator animator in introAdditionalIdleAnimators)
            {
                if (animator == null)
                    continue;

                foreach (AnimatorControllerParameter parameter in animator.parameters)
                {
                    if (parameter.type == AnimatorControllerParameterType.Bool)
                        animator.SetBool(parameter.nameHash, false);
                    else if (parameter.type == AnimatorControllerParameterType.Trigger)
                        animator.ResetTrigger(parameter.nameHash);
                }

                if (animator.HasState(0, fullPathHash))
                    animator.Play(fullPathHash, 0, 0f);
                else if (animator.HasState(0, shortNameHash))
                    animator.Play(shortNameHash, 0, 0f);
                else
                    Debug.LogWarning(
                        $"보조 캐릭터 Animator에서 Idle State '{introAdditionalIdleAnimationState}'를 찾지 못했습니다.",
                        animator);

                animator.Update(0f);
            }
        }

        private bool TryPlayBossAnimation(string stateName, out int fullPathHash, out int shortNameHash)
            => TryPlayIntroAnimation(bossAnimator, stateName, out fullPathHash, out shortNameHash);

        private bool TryPlayIntroAnimation(Animator animator, string stateName,
            out int fullPathHash, out int shortNameHash)
        {
            fullPathHash = 0;
            shortNameHash = 0;

            if (animator == null || string.IsNullOrWhiteSpace(stateName))
                return false;

            fullPathHash = Animator.StringToHash($"Base Layer.{stateName}");
            shortNameHash = Animator.StringToHash(stateName);
            if (animator.HasState(0, fullPathHash))
            {
                // CrossFade 중에도 Any State 전이가 평가되므로, 격리된 Bool 상태에서 첫 프레임부터 직접 재생합니다.
                animator.Play(fullPathHash, 0, 0f);
                animator.Update(0f);
                return true;
            }

            if (animator.HasState(0, shortNameHash))
            {
                animator.Play(shortNameHash, 0, 0f);
                animator.Update(0f);
                return true;
            }

            Debug.LogWarning($"Animator에서 보스 연출 상태 '{stateName}'을 찾지 못했습니다.", this);
            return false;
        }

        private void FreezePlayerForIntro()
        {
            if (player == null || playerLockedForIntro)
                return;

            playerWasEnabledBeforeIntro = player.enabled;
            if (player.MoveCompo != null)
            {
                player.MoveCompo.SetMoveDir(Vector2.zero);
                player.MoveCompo.StopMove();
            }

            playerAnimator = player.GetComponentInChildren<Animator>(true);
            if (playerAnimator != null)
            {
                playerAnimatorSpeedBeforeIntro = playerAnimator.speed;
                PlayPlayerIdlePose();
                playerAnimator.speed = 0f;
                playerAnimatorFrozenForIntro = true;
            }

            player.enabled = false;
            playerLockedForIntro = true;
        }

        private void PlayPlayerIdlePose()
        {
            if (playerAnimator == null)
                return;

            if (!string.IsNullOrWhiteSpace(playerMovingAnimationBool))
            {
                int movingBoolHash = Animator.StringToHash(playerMovingAnimationBool);
                foreach (AnimatorControllerParameter parameter in playerAnimator.parameters)
                {
                    if (parameter.nameHash != movingBoolHash ||
                        parameter.type != AnimatorControllerParameterType.Bool)
                        continue;

                    playerAnimator.SetBool(movingBoolHash, false);
                    break;
                }
            }

            if (string.IsNullOrWhiteSpace(playerIdleAnimationState))
            {
                playerAnimator.Update(0f);
                return;
            }

            int fullPathHash = Animator.StringToHash($"Base Layer.{playerIdleAnimationState}");
            int shortNameHash = Animator.StringToHash(playerIdleAnimationState);

            if (playerAnimator.HasState(0, fullPathHash))
                playerAnimator.Play(fullPathHash, 0, 0f);
            else if (playerAnimator.HasState(0, shortNameHash))
                playerAnimator.Play(shortNameHash, 0, 0f);
            else
                Debug.LogWarning(
                    $"플레이어 Animator에서 Idle State '{playerIdleAnimationState}'를 찾지 못했습니다.",
                    this);

            // Idle 전환을 즉시 평가한 뒤 속도를 0으로 만들어 Idle 첫 프레임을 고정한다.
            playerAnimator.Update(0f);
        }

        private void EnableCombatants()
        {
            EnablePlayerControl();
            EnableEnemyCombatants();
        }

        private void EnablePlayerControl()
        {
            if (playerAnimatorFrozenForIntro)
            {
                if (playerAnimator != null)
                {
                    playerAnimator.speed = playerAnimatorSpeedBeforeIntro;
                }

                playerAnimatorFrozenForIntro = false;
                playerAnimator = null;
            }

            if (playerLockedForIntro && player != null)
            {
                player.enabled = playerWasEnabledBeforeIntro;
                playerLockedForIntro = false;
            }
        }

        private bool IsPlayerControlReady()
        {
            return player != null &&
                   player.gameObject.activeInHierarchy &&
                   player.enabled &&
                   player.InputCompo != null &&
                   player.InputCompo.isActiveAndEnabled;
        }

        private void EnableEnemyCombatants()
        {
            if (bossSuspendedForIntro && bossCombatBehaviour != null)
            {
                bossCombatBehaviour.enabled = bossBehaviourWasEnabledBeforeIntro;
                bossSuspendedForIntro = false;
            }

            if (introAdditionalCombatBehaviours != null &&
                additionalBehaviourEnabledBeforeIntro != null)
            {
                int count = Mathf.Min(
                    introAdditionalCombatBehaviours.Length,
                    additionalBehaviourEnabledBeforeIntro.Length);

                for (int i = 0; i < count; i++)
                {
                    if (introAdditionalCombatBehaviours[i] != null)
                    {
                        introAdditionalCombatBehaviours[i].enabled =
                            additionalBehaviourEnabledBeforeIntro[i];
                    }
                }

                additionalBehaviourEnabledBeforeIntro = null;
            }

            EnableAdditionalMovingAnimations();
        }

        private void EnableAdditionalMovingAnimations()
        {
            if (introAdditionalIdleAnimators == null ||
                string.IsNullOrWhiteSpace(introAdditionalMovingAnimationBool))
                return;

            int movingHash = Animator.StringToHash(introAdditionalMovingAnimationBool);
            foreach (Animator animator in introAdditionalIdleAnimators)
            {
                if (animator == null)
                    continue;

                foreach (AnimatorControllerParameter parameter in animator.parameters)
                {
                    if (parameter.nameHash == movingHash &&
                        parameter.type == AnimatorControllerParameterType.Bool)
                    {
                        animator.SetBool(movingHash, true);
                        break;
                    }
                }
            }
        }

        private bool HasActiveBossCameraTarget()
        {
            return IsValidCameraTarget(GetCameraBossTarget());
        }

        private Transform GetCameraBossTarget()
        {
            if (cameraBossTarget != null)
                return cameraBossTarget;

            if (boss != null)
                return boss.transform;

            return bossDamageSource != null ? bossDamageSource.transform : null;
        }

        private HealthModule ResolveBossHealth()
        {
            if (bossDamageSource != null)
                return bossDamageSource;

            return boss != null ? boss.healthMd : null;
        }

        private bool IsBossDamageSourceReady()
        {
            HealthModule health = ResolveBossHealth();

            // 체력 모듈을 연결하지 않은 경우에도 카메라 추적 기능은 사용할 수 있습니다.
            if (health == null)
                return boss == null && bossDamageSource == null;

            return true;
        }

        private Vector2 PredictTargetPosition(Transform target, float unscaledDelta)
        {
            Vector2 currentPosition = target.position;

            if (!previousTargetPositions.TryGetValue(target, out Vector2 previousPosition))
            {
                previousTargetPositions[target] = currentPosition;
                return currentPosition;
            }

            Vector2 velocity = (currentPosition - previousPosition) / unscaledDelta;
            Vector2 lookAhead = Vector2.ClampMagnitude(
                velocity * movementLookAheadTime,
                maximumMovementLookAhead);

            previousTargetPositions[target] = currentPosition;
            return currentPosition + lookAhead;
        }

        private void HandleBasicAttack(Vector2 direction, int combo)
        {
            basicSlashFrame = Time.frameCount;
            basicSlashCombo = combo;
            if (combo == 2)
                PlayBasicSlash(direction, true);
        }

        private void HandleFirstAttackImpact(Vector2 direction) => PlayBasicSlash(direction, false);

        private void PlayBasicSlash(Vector2 direction, bool horizontal)
        {
            if (!enableSlashVfx || player == null || externalCameraControl ||
                cameraMode == CameraMode.IntroCinematic ||
                (snailBride != null && cameraMode != CameraMode.Combat))
                return;

            Transform weapon = player.AttackCompo.transform;
            Vector2 slashDirection = direction.sqrMagnitude > 0.01f
                ? direction.normalized
                : (Vector2)weapon.right;

            Sprite[] straightFrames = horizontal ? secondSlashFrames : slashFrames;
            Sprite[] diagonalFrames = horizontal ? diagonalSecondSlashFrames : diagonalSlashFrames;
            if (straightFrames is { Length: > 0 })
            {
                StartCoroutine(PixelSlashVfx.Play(
                    weapon,
                    Vector3.zero,
                    slashDirection,
                    horizontal,
                    horizontal ? secondSlashDuration : firstSlashDuration,
                    straightFrames,
                    diagonalFrames,
                    combatantSortingLayerId,
                    12000,
                    horizontal ? "Player Horizontal Slash VFX" : "Player Vertical Slash VFX"));
                return;
            }

            StartCoroutine(PlaySlashArc(weapon.position, slashDirection, horizontal,
                horizontal ? secondSlashInnerColor : slashInnerColor,
                horizontal ? secondSlashOuterColor : slashOuterColor,
                horizontal ? "Player Horizontal Slash VFX" : "Player Vertical Slash VFX"));
        }

        private void HandleBachelorAttackReleased(Vector3 origin, Vector2 direction)
        {
            if (player == null || cameraMode != CameraMode.Combat || externalCameraControl)
                return;

            if (direction.sqrMagnitude <= 0.01f)
                direction = player.transform.position - origin;
            if (direction.sqrMagnitude <= 0.01f)
                direction = Vector2.right;

            StartCoroutine(PlaySlashArc(origin, direction.normalized, true,
                bachelorSlashColor, bachelorSlashColor, "Bachelor Slash VFX"));
        }

        private void HandleBachelorDamaged(SpriteRenderer renderer)
        {
            if (cameraMode != CameraMode.Combat || externalCameraControl || renderer == null)
                return;

            Bachelor bachelor = renderer.GetComponentInParent<Bachelor>();
            ShowEnemyImpact(bachelor != null ? bachelor.transform : renderer.transform, renderer, attackShakeStrength);
        }

        private void HandleBossDamaged()
        {
            if (player == null || cameraMode != CameraMode.Combat || externalCameraControl)
                return;

            Transform target = HealthModule.HitTarget;
            BootsBoss hitBoots = target != null ? target.GetComponent<BootsBoss>() : null;
            LotusBoss hitLotus = target != null ? target.GetComponent<LotusBoss>() : null;
            bool showBlood = true;

            // 장화홍련전 혈흔은 실제 장화/홍련을 물 위에서 타격했을 때만 표시한다.
            if (dualBossAttacks != null)
            {
                Transform hitDualBoss = hitBoots != null ? hitBoots.transform :
                    hitLotus != null ? hitLotus.transform : null;
                if (hitDualBoss == null)
                    return;

                showBlood = dualBossMovement != null && dualBossMovement.IsAboveWater(hitDualBoss);
            }

            SpriteRenderer sprite = hitBoots != null || hitLotus != null
                ? target.GetComponentInChildren<SpriteRenderer>() : bossRevealRenderer as SpriteRenderer;
            Transform actor = sprite != null && (sprite == secondaryIntroRenderer ||
                sprite.GetComponentInParent<BootsBoss>() != null)
                ? sprite.transform : GetCameraBossTarget();
            if (actor == null)
                return;

            bool recoveryHit = recoveryFeedback != null && bossHealth._currentHp > 0f &&
                recoveryFeedback.TryShatter(IsBossInRecovery, GetRecoveryPoint(),
                    actor.position - player.transform.position);
            ShowEnemyImpact(actor, sprite, attackShakeStrength * (recoveryHit ? recoveryHitShakeMultiplier : 1f),
                false, showBlood);
        }

        private void PlayFinishingSlash(Transform actor, SpriteRenderer sprite)
        {
            if (!enableSlashVfx || HealthModule.HitSource == null)
                return;

            Vector3 origin = sprite != null ? sprite.bounds.center : actor.position;
            Vector2 direction = ((Vector2)(origin - HealthModule.HitSource.position)).normalized;
            if (direction.sqrMagnitude < 0.001f)
                direction = Vector2.right;

            bool horizontal = basicSlashFrame == Time.frameCount && basicSlashCombo == 2;
            StartCoroutine(PlaySlashArc(transform, effectMaterial, combatantSortingLayerId, origin, direction,
                horizontal, horizontal ? secondSlashInnerColor : slashInnerColor,
                horizontal ? secondSlashOuterColor : slashOuterColor,
                0.45f, "Boss Finishing Slash VFX", finishingSlashScale, true));
        }
        private Vector3 GetRecoveryPoint()
        {
            Transform dualBossTarget = dualBossAttacks != null ? dualBossAttacks.RecoveryTarget : null;
            if (dualBossTarget != null)
            {
                Renderer renderer = secondaryIntroAnimator != null && dualBossTarget == secondaryIntroAnimator.transform
                    ? secondaryIntroRenderer : bossRevealRenderer;
                if (renderer != null)
                    return renderer.bounds.center + Vector3.up * (renderer.bounds.extents.y * 0.25f);

                return dualBossTarget.position + Vector3.up * 0.7f;
            }

            if (bossRevealRenderer == null)
                return redbean != null ? redbean.transform.position + Vector3.up * 0.7f : Vector3.zero;

            Bounds bounds = bossRevealRenderer.bounds;
            return bounds.center + Vector3.up * (bounds.extents.y * 0.25f);
        }

        private void HandlePlayerDamaged()
        {
            if (player == null || externalCameraControl)
                return;

            if (player._currentHp <= 0f)
            {
                PlayImpactSound(false);
                return;
            }

            Transform attacker = HealthModule.HitSource != null ? HealthModule.HitSource : GetCameraBossTarget();
            Vector2 source = attacker != null ? (Vector2)attacker.position : (Vector2)player.transform.position + Vector2.up;
            PauseActor(player.transform, playerFramingRenderer as SpriteRenderer, 0.08f, player.InputCompo);
            StartCoroutine(PlayPlayerImpact(player, source));
        }
        private bool TryGetBossCenter(out Vector2 bossCenter)
        {
            Transform target = GetCameraBossTarget();
            if (!IsValidCameraTarget(target))
            {
                bossCenter = Vector2.zero;
                return false;
            }

            bossCenter = target.position;
            return true;
        }

        private void HandleBachelorRush()
        {
            if (openingBachelorRushSeen || cameraMode != CameraMode.Combat ||
                externalCameraControl || openingBachelorShakeWindow <= 0f)
                return;

            openingBachelorRushSeen = true;
            openingBachelorShakeStartedAt = Time.realtimeSinceStartup;
        }

        private Vector3 GetOpeningBachelorShakeOffset(float now)
        {
            if (!openingBachelorRushSeen)
                return Vector3.zero;

            float elapsed = now - openingBachelorShakeStartedAt;
            float remaining = openingBachelorShakeWindow - elapsed;
            if (remaining <= 0f)
                return Vector3.zero;

            float beat = elapsed / openingBachelorPulseInterval;
            float phase = beat - Mathf.Floor(beat);
            float falloff = 1f - Mathf.SmoothStep(0f, 1f, phase);
            float fadeOut = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(remaining / 0.65f));
            float amplitude = openingBachelorShakeStrength * falloff * fadeOut;
            float lateral = Mathf.Sin(elapsed * 24f) * Mathf.Sin(phase * Mathf.PI * 2f) * 0.55f;
            float vertical = -Mathf.Sin(phase * Mathf.PI * 4f);
            return new Vector3(lateral, vertical, 0f) * amplitude;
        }

        private void AddShake(float strength, float duration)
        {
            if (snailBride != null)
            {
                float now = Time.realtimeSinceStartup;
                float activeStrength = now < shakeEndRealtime
                    ? shakeStrength * Mathf.Clamp01((shakeEndRealtime - now) / shakeDuration)
                    : 0f;
                if (strength < activeStrength && now + duration <= shakeEndRealtime)
                    return;

                shakeStrength = Mathf.Max(strength, activeStrength);
                shakeDuration = Mathf.Max(0.01f, duration);
                shakeEndRealtime = now + shakeDuration;
                return;
            }

            shakeStrength = Mathf.Max(shakeStrength, strength);
            shakeDuration = Mathf.Max(0.01f, duration);
            shakeEndRealtime = Mathf.Max(shakeEndRealtime, Time.realtimeSinceStartup + duration);
        }

        private IEnumerator PlaySlashArc(Vector3 center, Vector2 direction, bool horizontal,
            Color innerColor, Color outerColor, string effectName)
        {
            return PlaySlashArc(transform, effectMaterial, combatantSortingLayerId, center, direction,
                horizontal, innerColor, outerColor, horizontal ? secondSlashDuration : firstSlashDuration, effectName);
        }

        public static IEnumerator PlayPracticeBasicSlash(Transform owner, Material material, int sortingLayerId,
            Vector3 center, Vector2 direction, bool horizontal)
        {
            return PlaySlashArc(owner, material, sortingLayerId, center, direction, horizontal,
                horizontal ? new Color(0.74f, 0.98f, 1f, 1f) : new Color(1f, 0.96f, 0.86f, 1f),
                horizontal ? new Color(0.16f, 0.49f, 1f, 1f) : new Color(0.95f, 0.04f, 0.08f, 1f),
                horizontal ? 0.17f : 0.24f,
                horizontal ? "Player Horizontal Slash VFX" : "Player Vertical Slash VFX");
        }

        private static IEnumerator PlaySlashArc(Transform owner, Material material, int sortingLayerId,
            Vector3 center, Vector2 direction, bool horizontal, Color innerColor, Color outerColor,
            float lifetime, string effectName, float size = 1f, bool centerOnImpact = false)
        {
            GameObject slashObject = new(effectName);
            slashObject.transform.SetParent(owner, false);
            LineRenderer line = slashObject.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.positionCount = 15;
            line.sortingLayerID = sortingLayerId;
            line.sortingOrder = centerOnImpact ? 12002 : 12000;
            line.numCapVertices = 3;
            line.numCornerVertices = 2;
            line.widthCurve = new AnimationCurve(
                new Keyframe(0f, 0f),
                new Keyframe(0.2f, 1f),
                new Keyframe(0.8f, 0.7f),
                new Keyframe(1f, 0f));
            float width = 0.15f * size;
            line.widthMultiplier = width;

            if (material != null)
                line.sharedMaterial = material;

            Gradient gradient = new();
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(outerColor, 0f),
                    new GradientColorKey(innerColor, 0.48f),
                    new GradientColorKey(outerColor, 1f)
                },
                new[]
                {
                    new GradientAlphaKey(0f, 0f),
                    new GradientAlphaKey(innerColor.a, 0.12f),
                    new GradientAlphaKey(innerColor.a, 0.82f),
                    new GradientAlphaKey(0f, 1f)
                });
            line.colorGradient = gradient;

            Vector2 across = Vector2.Perpendicular(direction);
            bool facingFrontOrBack = Mathf.Abs(direction.y) >= Mathf.Abs(direction.x);
            bool sweepAlongAim = horizontal != facingFrontOrBack;
            Vector2 sweepAxis = sweepAlongAim ? (horizontal ? direction : -direction) : -across;
            Vector2 bowAxis = sweepAlongAim ? across : direction;

            float halfSpan = horizontal ? 0.78f : 0.74f;
            float bowDepth = horizontal ? 0.30f : 0.18f;
            float forwardOffset = sweepAlongAim ? halfSpan + 0.24f : 0.72f;
            Vector3 arcCenter = centerOnImpact ? center : center + (Vector3)(direction * forwardOffset);
            for (int i = 0; i < line.positionCount; i++)
            {
                float t = i / (line.positionCount - 1f);
                float length = Mathf.Lerp(-halfSpan, halfSpan, t);
                float bow = Mathf.Sin(t * Mathf.PI) * bowDepth;
                line.SetPosition(i, arcCenter + (Vector3)(sweepAxis * length + bowAxis * bow) * size);
            }

            float elapsed = 0f;
            while (elapsed < lifetime)
            {
                elapsed += Time.unscaledDeltaTime;
                line.widthMultiplier = Mathf.Lerp(width, 0f, elapsed / lifetime);
                yield return null;
            }

            Destroy(slashObject);
        }

        private void Unsubscribe()
        {
            if (!subscribed)
                return;

            if (player != null)
            {
                player.OnBasicAttackStarted -= HandleBasicAttack;
                player.OnParrySucceeded -= HandleParrySucceeded;
                if (player.AnimationCompo != null)
                    player.AnimationCompo.OnFirstAttackImpact -= HandleFirstAttackImpact;
                player.OnDamaged -= HandlePlayerDamaged;
                if (snailBride != null)
                    player.SetDashBufferDuration(0f);
            }

            if (bossHealth != null)
                bossHealth.OnDamaged -= HandleBossDamaged;
            if (snailBride != null)
                snailBride.PlayPhaseTwoCutscene -= PlaySnailBridePhaseTwoCutscene;

            foreach (Bachelor bachelor in bachelors)
                if (bachelor != null)
                    bachelor.CommandRushStarted -= HandleBachelorRush;
            foreach (BachelorWithLive charge in bachelorCharges)
                if (charge != null)
                {
                    charge.ChargeStarted -= HandleBachelorRush;
                    charge.AttackReleased -= HandleBachelorAttackReleased;
                }
            bachelorCharges = System.Array.Empty<BachelorWithLive>();
            foreach (BachelorNormalAttack attack in bachelorNormalAttacks)
                if (attack != null)
                    attack.AttackReleased -= HandleBachelorAttackReleased;
            bachelorNormalAttacks = System.Array.Empty<BachelorNormalAttack>();

            foreach (var entry in bachelorDamageHandlers)
                if (entry.Key != null)
                {
                    entry.Key.OnDamaged -= entry.Value.Damage;
                    entry.Key.OnDeath -= entry.Value.Death;
                }
            bachelorDamageHandlers.Clear();


            subscribed = false;
        }

        private void OnDisable()
        {
            if (defeatFreeze != null)
            {
                StopCoroutine(defeatFreeze);
                RestoreDefeatFreeze();
            }
            SetAttackWarning(dualBossWarningMarker, null);
            SetAttackWarning(pondHandWarningMarker, null);
            CancelSnailBrideFocus();
            if (bindRoutine != null)
                StopCoroutine(bindRoutine);

            if (battleIntroRoutine != null)
            {
                StopCoroutine(battleIntroRoutine);
                battleIntroRoutine = null;
            }

            ClearBattleStartTitle();

            RestoreBossPreviewAnimatorBools();
            EnableCombatants();
            recoveryFeedback?.Clear();
            ClearCharacterShadows();
            ClearPlayerDamageFlash();

            Unsubscribe();

        }

        private void OnDestroy()
        {
            ClearImpactAssets();
            Unsubscribe();
            ClearCharacterShadows();
            ClearPlayerDamageFlash();
            recoveryFeedback?.Dispose();
            if (effectMaterial != null)
                Destroy(effectMaterial);
            if (characterShadowMaterial != null)
                Destroy(characterShadowMaterial);
        }
    }
}


