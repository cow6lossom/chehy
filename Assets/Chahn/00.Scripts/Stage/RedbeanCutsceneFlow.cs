using System;
using System.Collections;
using Chahn._00.Scripts.BattleFeedback;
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
    private Action completionCallback;
    private Player lockedPlayer;
    private Transform bossVisual;
    private BossCombatPresentation combatPresentation;
    private CinemachineBrain cinemachineBrain;
    private CinemachineCamera cutsceneCamera;
    private CanvasGroup fadeGroup;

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

    public bool PlayPhaseTwo(Transform playerTransform, Action onCompleted)
    {
        return Play(phaseTwoCutscenePrefab, playerTransform, onCompleted, true);
    }

    public bool PlayDeath(Transform playerTransform, Action onCompleted)
    {
        // 페이즈 전환 도중 치명타가 들어온 경우에는 사망 컷씬이 우선으로
        if (cutsceneRoutine != null || activeDirector != null)
            CancelCurrentCutscene();

        return Play(deathCutscenePrefab, playerTransform, onCompleted, false);
    }

    private bool Play(
        PlayableDirector directorPrefab,
        Transform playerTransform,
        Action onCompleted,
        bool restoreBoss)
    {
        if (cutsceneRoutine != null || activeDirector != null)
            return false;

        if (directorPrefab == null)
        {
            Debug.LogWarning("팥쥐 컷씬 프리팹이 연결되지 않았습니다.", this);
            return false;
        }

        LockPlayer(playerTransform);
        ResolveSceneReferences();
        completionCallback = onCompleted;
        restoreBossAfterCutscene = restoreBoss;
        cutsceneRoutine = StartCoroutine(PlaySequence(directorPrefab));
        return true;
    }

    private IEnumerator PlaySequence(PlayableDirector directorPrefab)
    {
        EnsureFadeOverlay();

        // 먼저 검게 가린 뒤 실제 전투 캐릭터를 숨겨 전환 순간이 보이지 않게 함
        yield return FadeTo(1f, fadeInDuration);
        SetPlayerActive(false);
        SetBossVisualActive(false);

        PrepareCutsceneCamera();
        CreateAndPlayDirector(directorPrefab);

        // 검은 화면을 걷어 Timeline의 패널/카메라 연출을 보여 준다
        yield return FadeTo(0f, fadeOutDuration);
        yield return WaitForDirector(activeDirector);

        // 컷씬과 전투 화면이 교체되는 순간도 검은 화면 뒤에서 처리
        yield return FadeTo(1f, fadeInDuration);
        CleanupDirector();
        RestoreCombatCamera();
        SetPlayerActive(true);

        if (restoreBossAfterCutscene)
            SetBossVisualActive(true);

        // 재활성화된 오브젝트의 OnEnable이 끝난 다음 화면을 공개
        yield return null;
        yield return FadeTo(0f, fadeOutDuration);

        Action completed = completionCallback;
        completionCallback = null;
        cutsceneRoutine = null;
        UnlockPlayer();
        completed?.Invoke();
    }

    private void ResolveSceneReferences()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
            return;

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
        combatPresentation?.SetExternalCameraControl(false);

        if (cinemachineBrain == null)
            return;

        cinemachineBrain.enabled = brainWasEnabled;

        if (!brainWasAdded)
            cinemachineBrain.DefaultBlend = savedBrainDefaultBlend;

        if (brainWasAdded)
            Destroy(cinemachineBrain);

        cinemachineBrain = null;
        brainWasAdded = false;
    }

    private void CreateAndPlayDirector(PlayableDirector directorPrefab)
    {
        // Timeline 프리팹의 원점을 보스가 서 있던 위치에 맞춘다.
        // 컷씬 동안 숨기는 대상은 렌더 오브젝트뿐이므로 보스 루트 위치는 그대로 유지된다.
        AbstractBoss ownerBoss = GetComponentInParent<AbstractBoss>();
        Transform spawnTransform = ownerBoss != null
            ? ownerBoss.transform
            : transform;

        activeDirector = Instantiate(
            directorPrefab,
            spawnTransform.position,
            spawnTransform.rotation);
        activeDirector.gameObject.SetActive(false);

        cutsceneCamera = activeDirector.GetComponentInChildren<CinemachineCamera>(true);
        if (cutsceneCamera != null)
            cutsceneCamera.Priority = cutsceneCameraPriority;

        activeDirector.gameObject.SetActive(true);
        activeDirector.time = 0d;
        activeDirector.Evaluate();
        activeDirector.Play();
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
        if (activeDirector != null)
        {
            activeDirector.Stop();
            Destroy(activeDirector.gameObject);
        }

        activeDirector = null;
        cutsceneCamera = null;
    }

    private void EnsureFadeOverlay()
    {
        if (fadeGroup != null)
            return;

        GameObject canvasObject = new("Redbean Cutscene Fade");
        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = fadeSortingOrder;
        canvasObject.AddComponent<CanvasScaler>();

        fadeGroup = canvasObject.AddComponent<CanvasGroup>();
        fadeGroup.alpha = 0f;
        fadeGroup.blocksRaycasts = true;
        fadeGroup.interactable = false;

        GameObject imageObject = new("Black Image", typeof(RectTransform));
        imageObject.transform.SetParent(canvasObject.transform, false);

        RectTransform rectTransform = imageObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;

        Image image = imageObject.AddComponent<Image>();
        image.color = fadeColor;
        image.raycastTarget = true;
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
        if (bossVisual != null)
            bossVisual.gameObject.SetActive(active && bossVisualWasActive);
    }

    private void CancelCurrentCutscene()
    {
        if (cutsceneRoutine != null)
        {
            StopCoroutine(cutsceneRoutine);
            cutsceneRoutine = null;
        }

        completionCallback = null;
        CleanupDirector();
        RestoreCombatCamera();
        SetPlayerActive(true);

        if (restoreBossAfterCutscene)
            SetBossVisualActive(true);

        if (fadeGroup != null)
            fadeGroup.alpha = 0f;

        UnlockPlayer();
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

        state.SetState(false, false, false, false);

        if (lockedPlayer.MoveCompo != null)
        {
            lockedPlayer.MoveCompo.SetMoveDir(Vector2.zero);
            lockedPlayer.MoveCompo.StopMove();
        }
    }

    private void UnlockPlayer()
    {
        if (lockedPlayer != null && lockedPlayer.ActionState != null)
        {
            lockedPlayer.ActionState.SetState(
                savedCanMove,
                savedCanAttack,
                savedCanDash,
                savedCanUseSkill);
        }

        lockedPlayer = null;
    }

    private void OnDestroy()
    {
        CancelCurrentCutscene();
    }
}
