using System;
using System.Collections;
using Chahn._00.Scripts.BattleFeedback;
using Chahn._00.Scripts.BattleHUD;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public sealed class RedbeanCutsceneFlow : MonoBehaviour
{
    [Header("Cutscene Prefabs")]
    [SerializeField] private PlayableDirector phaseTwoCutscenePrefab;
    [SerializeField] private PlayableDirector deathCutscenePrefab;

    [Header("Fade")]
    [SerializeField, Min(0f)] private float fadeInDuration = 0.35f;
    [SerializeField, Min(0f)] private float fadeOutDuration = 0.35f;
    [SerializeField] private Color fadeColor = Color.black;
    [SerializeField] private int fadeSortingOrder = 32767;

    [Header("Cutscene Camera")]
    [SerializeField] private int cutsceneCameraPriority = 100;

    private PlayableDirector activeDirector;
    private Coroutine cutsceneRoutine;
    private bool sequenceActive;
    private Action completionCallback;
    private Action prepareCombatCallback;
    private Player lockedPlayer;
    private Transform bossVisual;
    private Transform cutsceneOrigin;
    private Renderer bossRenderer;
    private bool bossRendererWasEnabled;
    private BossCombatPresentation combatPresentation;
    private Camera combatCamera;
    private Pose savedCombatCameraPose;
    private bool hasSavedCombatCamera;
    private bool savedOrthographic;
    private float savedOrthographicSize;
    private float savedFieldOfView;
    private float savedNearClipPlane;
    private float savedFarClipPlane;
    private CinemachineBrain cinemachineBrain;
    private CinemachineCamera cutsceneCamera;
    private CanvasGroup fadeGroup;
    private Canvas hiddenBattleHud;

    private bool savedCanMove;
    private bool savedCanAttack;
    private bool savedCanDash;
    private bool savedCanUseSkill;
    private bool playerWasActive;
    private bool bossVisualWasActive;
    private bool brainWasEnabled;
    private bool brainWasAdded;
    private CinemachineBlendDefinition savedBrainDefaultBlend;
    private bool restoreBossAfterCutscene;
    private bool resumeCombatAfterCutscene;
    private bool deathCutsceneStarted;
    private bool completeBeforeReveal;

    public bool PlayPhaseTwo(Transform playerTransform, Action prepareCombat, Action onCompleted)
    {
        return Play(phaseTwoCutscenePrefab, playerTransform, onCompleted, true, true, prepareCombat: prepareCombat);
    }

    public bool PlayPhaseTwo(PlayableDirector directorPrefab, Transform playerTransform,
        Transform origin, Renderer renderer, Action onCompleted)
    {
        return Play(directorPrefab, playerTransform, onCompleted, true, true, origin, renderer, completeBeforeReveal: true);
    }

    public bool PlayDeath(Transform playerTransform, Action onCompleted)
    {
        if (deathCutsceneStarted)
            return true;

        // 페이즈 전환 도중 치명타가 들어온 경우에는 사망 컷씬이 우선으로
        if (sequenceActive)
            CancelCurrentCutscene();

        deathCutsceneStarted = Play(deathCutscenePrefab, playerTransform, onCompleted, false, false);
        return deathCutsceneStarted;
    }

    private bool Play(
        PlayableDirector directorPrefab,
        Transform playerTransform,
        Action onCompleted,
        bool restoreBoss,
        bool resumeCombat,
        Transform origin = null,
        Renderer renderer = null,
        bool completeBeforeReveal = false, Action prepareCombat = null)
    {
        if (sequenceActive)
            return false;

        if (directorPrefab == null)
        {
            Debug.LogWarning("팥쥐 컷씬 프리팹이 연결되지 않았습니다.", this);
            return false;
        }

        cutsceneOrigin = origin;
        bossRenderer = renderer;
        bossRendererWasEnabled = renderer != null && renderer.enabled;
        completionCallback = onCompleted;
        prepareCombatCallback = prepareCombat;
        this.completeBeforeReveal = completeBeforeReveal;
        restoreBossAfterCutscene = restoreBoss;
        resumeCombatAfterCutscene = resumeCombat;
        sequenceActive = true;
        cutsceneRoutine = StartCoroutine(RunSequence(directorPrefab, playerTransform));
        return true;
    }

    private IEnumerator RunSequence(PlayableDirector directorPrefab, Transform playerTransform)
    {
        try
        {
            LockPlayer(playerTransform);
            ResolveSceneReferences();
            IEnumerator sequence = PlaySequence(directorPrefab);
            while (sequence.MoveNext())
                yield return sequence.Current;
        }
        finally
        {
            FinishSequence();
        }
    }

    private IEnumerator PlaySequence(PlayableDirector directorPrefab)
    {
        HideBattleHud();

        if (resumeCombatAfterCutscene)
        {
            CreateFadeOverlay(fadeColor, 0f);
            yield return FadeTo(1f, fadeInDuration);
        }

        SetPlayerActive(false);
        SetBossVisualActive(false);

        if (!resumeCombatAfterCutscene)
        {
            CreateFadeOverlay(Color.black, 1f);
            yield return new WaitForSecondsRealtime(0.5f);
        }

        CreateDirector(directorPrefab);

        PrepareCutsceneCamera();
        activeDirector.gameObject.SetActive(true);
        activeDirector.time = 0d;
        if (resumeCombatAfterCutscene)
            activeDirector.Evaluate();
        activeDirector.Play();

        yield return FadeTo(0f, fadeOutDuration);

        yield return WaitForDirector(activeDirector);

        // 컷씬과 전투 화면이 교체되는 순간도 검은 화면 뒤에서 처리
        yield return FadeTo(1f, fadeInDuration);
        CleanupDirector();
        RestoreCombatCamera();
        SetPlayerActive(true);

        if (restoreBossAfterCutscene)
            SetBossVisualActive(true);

        Action prepare = prepareCombatCallback;
        prepareCombatCallback = null;
        prepare?.Invoke();

        if (completeBeforeReveal)
        {
            Action prepareCombat = completionCallback;
            completionCallback = null;
            prepareCombat?.Invoke();
        }

        // 재활성화된 오브젝트의 OnEnable이 끝난 다음 화면을 공개
        yield return null;
        yield return FadeTo(0f, fadeOutDuration);

    }

    private void ResolveSceneReferences()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
            return;

        combatCamera = mainCamera;
        combatPresentation = mainCamera.GetComponent<BossCombatPresentation>();
        cinemachineBrain = mainCamera.GetComponent<CinemachineBrain>();

        if (cinemachineBrain == null)
        {
            cinemachineBrain = mainCamera.gameObject.AddComponent<CinemachineBrain>();
            brainWasAdded = true;
            brainWasEnabled = false;
        }
        else
        {
            brainWasAdded = false;
            brainWasEnabled = cinemachineBrain.enabled;
            savedBrainDefaultBlend = cinemachineBrain.DefaultBlend;
        }
    }

    private void PrepareCutsceneCamera()
    {
        if (combatCamera != null)
        {
            Transform cameraTransform = combatCamera.transform;
            savedCombatCameraPose = new Pose(cameraTransform.position, cameraTransform.rotation);
            savedOrthographic = combatCamera.orthographic;
            savedOrthographicSize = combatCamera.orthographicSize;
            savedFieldOfView = combatCamera.fieldOfView;
            savedNearClipPlane = combatCamera.nearClipPlane;
            savedFarClipPlane = combatCamera.farClipPlane;
            hasSavedCombatCamera = true;
        }

        combatPresentation?.SetExternalCameraControl(true);

        if (cinemachineBrain == null)
            return;

        cinemachineBrain.enabled = true;
        cinemachineBrain.DefaultBlend = new CinemachineBlendDefinition(
            CinemachineBlendDefinition.Styles.Cut,
            0f);
    }

    private void RestoreCombatCamera()
    {
        if (cinemachineBrain != null)
        {
            cinemachineBrain.enabled = false;
            if (brainWasAdded)
            {
                Destroy(cinemachineBrain);
            }
            else
            {
                cinemachineBrain.DefaultBlend = savedBrainDefaultBlend;
                cinemachineBrain.enabled = brainWasEnabled;
            }
        }

        if (hasSavedCombatCamera && combatCamera != null)
        {
            combatCamera.transform.SetPositionAndRotation(
                savedCombatCameraPose.position, savedCombatCameraPose.rotation);
            combatCamera.orthographic = savedOrthographic;
            combatCamera.orthographicSize = savedOrthographicSize;
            combatCamera.fieldOfView = savedFieldOfView;
            combatCamera.nearClipPlane = savedNearClipPlane;
            combatCamera.farClipPlane = savedFarClipPlane;
            combatPresentation?.SetExternalCameraControl(false);
        }

        hasSavedCombatCamera = false;
        cinemachineBrain = null;
        brainWasAdded = false;
    }

    private void CreateDirector(PlayableDirector directorPrefab)
    {
        // Timeline 프리팹의 원점을 보스가 서 있던 위치에 맞춘다.
        // 컷씬 동안 숨기는 대상은 렌더 오브젝트뿐이므로 보스 루트 위치는 그대로 유지된다.
        AbstractBoss ownerBoss = GetComponentInParent<AbstractBoss>();
        Transform spawnTransform = cutsceneOrigin != null ? cutsceneOrigin : ownerBoss != null
            ? ownerBoss.transform
            : transform;

        GameObject stagingRoot = new("Inactive Cutscene Staging");
        stagingRoot.SetActive(false);
        activeDirector = Instantiate(
            directorPrefab,
            spawnTransform.position,
            spawnTransform.rotation,
            stagingRoot.transform);
        activeDirector.gameObject.SetActive(false);
        activeDirector.transform.SetParent(null, true);
        Destroy(stagingRoot);
        activeDirector.playOnAwake = false;

        cutsceneCamera = activeDirector.GetComponentInChildren<CinemachineCamera>(true);
        if (cutsceneCamera != null)
            cutsceneCamera.Priority = cutsceneCameraPriority;
    }

    private static IEnumerator WaitForDirector(PlayableDirector director)
    {
        if (director == null)
            yield break;

        float elapsed = 0f;
        float maximumWait = Mathf.Max(0.05f, (float)director.duration + 0.1f);

        // Hold로 끝나는 Timeline도 duration이 지나면 다음 흐름으로 넘어감
        while (director != null &&
               director.state == PlayState.Playing &&
               elapsed < maximumWait)
        {
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
    }

    private void CleanupDirector()
    {
        if (cutsceneCamera != null)
        {
            cutsceneCamera.Priority = -1000;
            cutsceneCamera.gameObject.SetActive(false);
        }
        if (activeDirector != null)
        {
            activeDirector.Stop();
            activeDirector.gameObject.SetActive(false);
            Destroy(activeDirector.gameObject);
        }

        activeDirector = null;
        cutsceneCamera = null;
    }

    private void HideBattleHud()
    {
        BattleHUDController hud = FindAnyObjectByType<BattleHUDController>();
        if (hud == null || !hud.TryGetComponent(out Canvas canvas) || !canvas.enabled)
            return;

        hiddenBattleHud = canvas;
        hiddenBattleHud.enabled = false;
    }

    private void RestoreBattleHud()
    {
        if (hiddenBattleHud != null)
            hiddenBattleHud.enabled = true;
        hiddenBattleHud = null;
    }

    private void CreateFadeOverlay(Color color, float opacity)
    {
        GameObject canvasObject = new("Cutscene Fade");

        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = fadeSortingOrder;
        canvasObject.AddComponent<CanvasScaler>();

        fadeGroup = canvasObject.AddComponent<CanvasGroup>();
        fadeGroup.alpha = opacity;
        fadeGroup.blocksRaycasts = true;
        fadeGroup.interactable = false;

        GameObject imageObject = new("Cutscene Black Panel", typeof(RectTransform));
        imageObject.transform.SetParent(canvasObject.transform, false);

        RectTransform rectTransform = imageObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;

        Image image = imageObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = true;
    }

    private void DestroyFadeOverlay()
    {
        if (fadeGroup == null)
            return;

        fadeGroup.gameObject.SetActive(false);
        Destroy(fadeGroup.gameObject);
        fadeGroup = null;
    }

    private IEnumerator FadeTo(float targetAlpha, float duration)
    {
        if (fadeGroup == null)
            yield break;

        float startAlpha = fadeGroup.alpha;
        if (duration <= 0f)
        {
            fadeGroup.alpha = targetAlpha;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            fadeGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                Mathf.Clamp01(elapsed / duration));
            yield return null;
        }

        fadeGroup.alpha = targetAlpha;
    }

    private void SetPlayerActive(bool active)
    {
        if (lockedPlayer != null)
            lockedPlayer.gameObject.SetActive(active && playerWasActive);
    }

    private void SetBossVisualActive(bool active)
    {
        if (bossRenderer != null)
            bossRenderer.enabled = active && bossRendererWasEnabled;

        if (bossVisual != null)
            bossVisual.gameObject.SetActive(active && bossVisualWasActive);
    }

    private void CancelCurrentCutscene()
    {
        completionCallback = null;
        prepareCombatCallback = null;
        if (cutsceneRoutine != null)
            StopCoroutine(cutsceneRoutine);

        FinishSequence();
    }

    private void FinishSequence()
    {
        if (!sequenceActive)
            return;

        sequenceActive = false;
        cutsceneRoutine = null;
        Action prepare = prepareCombatCallback;
        Action completed = completionCallback;
        prepareCombatCallback = null;
        completionCallback = null;
        try
        {
            CleanupDirector();
            RestoreCombatCamera();
            if (restoreBossAfterCutscene)
                SetBossVisualActive(true);
            prepare?.Invoke();
        }
        finally
        {
            try
            {
                SetPlayerActive(true);
            }
            finally
            {
                UnlockPlayer();
            }
            DestroyFadeOverlay();
            ClearBossPresentationOverrides();
            RestoreBattleHud();
            completed?.Invoke();
        }
    }

    private void ClearBossPresentationOverrides()
    {
        cutsceneOrigin = null;
        bossRenderer = null;
    }

    private void LockPlayer(Transform playerTransform)
    {
        lockedPlayer = playerTransform != null
            ? playerTransform.GetComponentInParent<Player>()
            : null;

        playerWasActive = lockedPlayer != null && lockedPlayer.gameObject.activeSelf;

        AbstractBoss ownerBoss = GetComponentInParent<AbstractBoss>();
        bossVisual = ownerBoss != null && ownerBoss.renderMd != null
            ? ownerBoss.renderMd.transform
            : null;
        // RedbeanController.BeginCutscene()이 이 메서드보다 먼저 렌더 오브젝트를 숨깁니다.
        // 따라서 현재 activeSelf가 아니라, 전투 중인 보스 비주얼이 존재했는지를 복원 기준으로 삼습니다.
        bossVisualWasActive = bossVisual != null;

        if (lockedPlayer == null || lockedPlayer.ActionState == null)
            return;

        PlayerActionState state = lockedPlayer.ActionState;
        savedCanMove = state.CanMove;
        savedCanAttack = state.CanAttack;
        savedCanDash = state.CanDash;
        savedCanUseSkill = state.CanUseSkill;

        lockedPlayer.SkillCompo?.CancelSkill();
        if (lockedPlayer.DashCompo != null && lockedPlayer.DashCompo.IsDashing)
            lockedPlayer.DashCompo.CancelDash();

        state.SetState(false, false, false, false);
        lockedPlayer.InputCompo?.SetPanelOpen(this, true);

        if (lockedPlayer.MoveCompo != null)
        {
            lockedPlayer.MoveCompo.EndSKillMove();
            lockedPlayer.MoveCompo.SetMoveDir(Vector2.zero);
            lockedPlayer.MoveCompo.StopMove();
        }
    }

    private void UnlockPlayer()
    {
        if (lockedPlayer != null && lockedPlayer.ActionState != null && lockedPlayer._currentHp > 0f)
        {
            if (resumeCombatAfterCutscene)
            {
                // 2페이즈 컷씬 도중 Player.OnDisable과 피격/스킬 해제가 상태를 바꿀 수 있습니다.
                // 전투 재개 시점에는 저장 당시의 일시적인 false 값을 복원하지 않고 정상 전투 상태로 돌립니다.
                lockedPlayer.ActionState.ResetState();
            }
            else
            {
                lockedPlayer.ActionState.SetState(
                    savedCanMove,
                    savedCanAttack,
                    savedCanDash,
                    savedCanUseSkill);
            }
        }

        if (lockedPlayer != null)
            lockedPlayer.InputCompo?.SetPanelOpen(this, false);

        if (lockedPlayer != null && lockedPlayer.ActionState != null && lockedPlayer._currentHp > 0f)
        {
            // 컷씬 시작 때 이동 방향을 0으로 지웠으므로 현재 입력을 다시 Movement에 전달합니다.
            // 키를 계속 누르고 있어 새 InputAction 콜백이 발생하지 않는 경우에도 즉시 이동할 수 있습니다.
            if (lockedPlayer.MoveCompo != null && lockedPlayer.InputCompo != null)
            {
                Vector2 moveDirection = lockedPlayer.ActionState.CanMove
                    ? lockedPlayer.InputCompo.Dir
                    : Vector2.zero;

                lockedPlayer.MoveCompo.SetMoveDir(moveDirection);
                lockedPlayer.AnimationCompo?.ResumeLocomotion(
                    moveDirection,
                    lockedPlayer.InputCompo.LastDir);
            }
        }

        lockedPlayer = null;
        resumeCombatAfterCutscene = false;
    }

    private void OnDisable()
    {
        CancelCurrentCutscene();
    }
}
