using System.Collections;
using Chahn._00.Scripts.BattleFeedback;
using UnityEngine;

public class PlayerDeathFlowController : MonoBehaviour
{
    private static readonly int DeadState = Animator.StringToHash("Base Layer.Dead");
    private static readonly int DeathTrigger = Animator.StringToHash("Death");
    [Header("Pre-Death Presentation")]
    [SerializeField, Min(0f)] private float slashRevealDuration = 0.12f;
    [SerializeField, Min(0f)] private float slashHoldDuration = 0.22f;
    [SerializeField, Min(0.1f)] private float slashLengthMultiplier = 1.7f;
    [SerializeField, Min(0.01f)] private float slashOuterWidth = 0.22f;
    [SerializeField, Min(0.01f)] private float slashCoreWidth = 0.075f;
    [SerializeField] private Color slashOuterColor = new(0.45f, 0f, 0.02f, 0.9f);
    [SerializeField] private Color slashCoreColor = new(1f, 0.08f, 0.04f, 1f);

    [Header("Death Transition")]
    [SerializeField, Min(0f)] private float deathAnimationHoldDuration = 0.35f;
    [SerializeField, Min(0f)] private float deathDropDistance = 0.22f;
    [SerializeField, Min(0f)] private float deathDropDuration = 0.2f;
    [SerializeField, Min(0f)] private float fadeInDuration = 0.5f;
    [SerializeField, Min(0f)] private float fadeOutDuration = 0.5f;
    [SerializeField] private string gameOverSceneName = "EndingScene(6)";

    private Player player;
    private bool isProcessingDeath;
    private Animator playerAnimator;
    private float savedAnimatorSpeed = 1f;
    private SpriteRenderer[] playerRenderers;
    private Color[] savedRendererColors;
    private GameObject slashRoot;
    private LineRenderer slashOuter;
    private LineRenderer slashCore;
    private Material slashMaterial;
    private Transform droppedVisual;
    private Vector3 visualRestPosition;

    public void Initialize(Player targetPlayer)
    {
        if (player != null)
            player.OnDeath -= HandlePlayerDeath;

        player = targetPlayer;

        if (player != null)
            player.OnDeath += HandlePlayerDeath;
        else
            Debug.LogError("PlayerDeathFlowController에 전달된 Player가 없습니다.", this);
    }

    private void OnDestroy()
    {
        if (player != null)
            player.OnDeath -= HandlePlayerDeath;

        RestorePlayerDeathPresentation();
        RestoreDroppedVisual();
    }

    private void HandlePlayerDeath()
    {
        if (isProcessingDeath)
            return;

        isProcessingDeath = true;

        PreparePlayerDeathPresentation();
        StartCoroutine(PlayDeathAndLoadEnding());
    }

    private IEnumerator PlayDeathAndLoadEnding()
    {
        yield return PlayDeathSlash();
        Animator deathAnimator = playerAnimator;
        RestorePlayerDeathPresentation();

        yield return PlayDeathAnimation(deathAnimator);
        if (deathAnimator != null && player != null && deathAnimator.transform != player.transform)
            yield return DropPlayerVisual(deathAnimator.transform);

        // 사망 포즈가 너무 빨리 가려지지 않도록 잠시 보여 준 뒤 검게 전환합니다.
        yield return new WaitForSecondsRealtime(deathAnimationHoldDuration);
        
        SceneFadeTransition.LoadScene(
            gameOverSceneName,
            fadeInDuration,
            fadeOutDuration,
            () =>
            {
                RestoreDroppedVisual();
                GameSession.Instance?.ResetRun();
            });
    }

    private static IEnumerator PlayDeathAnimation(Animator animator)
    {
        if (animator == null || !animator.isActiveAndEnabled || !animator.HasState(0, DeadState))
            yield break;

        AnimatorUpdateMode previousMode = animator.updateMode;
        float previousSpeed = animator.speed;
        animator.updateMode = AnimatorUpdateMode.UnscaledTime;
        animator.speed = 1f;
        animator.ResetTrigger(DeathTrigger);
        animator.Play(DeadState, 0, 0f);
        animator.Update(0f);

        const float minimumDuration = 0.36f;
        float length = animator.GetCurrentAnimatorStateInfo(0).length;
        animator.speed = Mathf.Clamp(length / minimumDuration, 0.01f, 1f);
        float timeout = Time.realtimeSinceStartup + Mathf.Max(2f, length + 0.5f);
        try
        {
            while (animator != null && animator.isActiveAndEnabled && Time.realtimeSinceStartup < timeout)
            {
                AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
                if (state.fullPathHash == DeadState && state.normalizedTime >= 1f)
                    break;

                yield return null;
            }
        }
        finally
        {
            if (animator != null)
            {
                animator.speed = previousSpeed;
                animator.updateMode = previousMode;
            }
        }
    }

    private IEnumerator DropPlayerVisual(Transform visual)
    {
        droppedVisual = visual;
        visualRestPosition = visual.localPosition;
        Vector3 offset = visual.parent.InverseTransformVector(Vector3.down * deathDropDistance);
        for (float elapsed = 0f; elapsed < deathDropDuration; elapsed += Time.unscaledDeltaTime)
        {
            if (visual == null)
                yield break;

            float progress = elapsed / deathDropDuration;
            visual.localPosition = visualRestPosition + offset * (progress * progress);
            yield return null;
        }

        if (visual != null)
            visual.localPosition = visualRestPosition + offset;
    }

    private void RestoreDroppedVisual()
    {
        if (droppedVisual != null)
            droppedVisual.localPosition = visualRestPosition;
        droppedVisual = null;
    }

    private void PreparePlayerDeathPresentation()
    {
        if (player == null)
            return;

        playerAnimator = player.AnimationCompo != null
            ? player.AnimationCompo.GetComponent<Animator>()
            : player.GetComponentInChildren<Animator>(true);

        if (playerAnimator != null)
        {
            savedAnimatorSpeed = playerAnimator.speed > 0f ? playerAnimator.speed : 1f;
            // Player.PlayDeath()가 같은 프레임에 Trigger를 설정해도 아직 재생되지 않게 고정합니다.
            CombatActorHitStop.SetAnimationSpeed(playerAnimator, 0f);
        }

        playerRenderers = player.GetComponentsInChildren<SpriteRenderer>(true);
        savedRendererColors = new Color[playerRenderers.Length];

        for (int i = 0; i < playerRenderers.Length; i++)
        {
            SpriteRenderer spriteRenderer = playerRenderers[i];
            savedRendererColors[i] = spriteRenderer.color;

            Color black = Color.black;
            black.a = spriteRenderer.color.a;
            spriteRenderer.color = black;
        }

        CreateDeathSlash();
    }

    private void CreateDeathSlash()
    {
        if (playerRenderers == null || playerRenderers.Length == 0)
            return;

        SpriteRenderer mainRenderer = player.AnimationCompo != null
            ? player.AnimationCompo.GetComponent<SpriteRenderer>()
            : null;

        if (mainRenderer == null)
            mainRenderer = playerRenderers[0];

        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Unlit");

        if (shader == null)
            return;

        slashMaterial = new Material(shader);
        slashRoot = new GameObject("Player Death Chest Slash");

        slashOuter = CreateSlashLine(
            "Outer Red Glow",
            mainRenderer,
            slashOuterWidth,
            slashOuterColor,
            0);

        slashCore = CreateSlashLine(
            "Bright Red Core",
            mainRenderer,
            slashCoreWidth,
            slashCoreColor,
            1);
    }

    private LineRenderer CreateSlashLine(
        string objectName,
        SpriteRenderer mainRenderer,
        float width,
        Color color,
        int orderOffset)
    {
        GameObject lineObject = new(objectName);
        lineObject.transform.SetParent(slashRoot.transform, false);

        LineRenderer line = lineObject.AddComponent<LineRenderer>();
        line.sharedMaterial = slashMaterial;
        line.useWorldSpace = true;
        line.positionCount = 2;
        line.numCapVertices = 5;
        line.startWidth = width;
        line.endWidth = width * 0.35f;
        line.startColor = color;
        line.endColor = color;
        line.sortingLayerID = mainRenderer.sortingLayerID;
        line.sortingOrder = mainRenderer.sortingOrder + 20 + orderOffset;
        line.SetPosition(0, mainRenderer.bounds.center);
        line.SetPosition(1, mainRenderer.bounds.center);
        return line;
    }

    private IEnumerator PlayDeathSlash()
    {
        if (slashOuter == null || slashCore == null ||
            playerRenderers == null || playerRenderers.Length == 0)
        {
            yield return new WaitForSecondsRealtime(
                slashRevealDuration + slashHoldDuration);
            yield break;
        }

        SpriteRenderer mainRenderer = player.AnimationCompo != null
            ? player.AnimationCompo.GetComponent<SpriteRenderer>()
            : null;

        if (mainRenderer == null)
            mainRenderer = playerRenderers[0];

        Bounds bounds = mainRenderer.bounds;
        Vector3 chest = bounds.center + Vector3.up * bounds.extents.y * 0.18f;
        Vector3 slashDirection = new Vector3(1f, 0.28f, 0f).normalized;
        float length = Mathf.Max(bounds.size.x, bounds.size.y) * slashLengthMultiplier;

        float elapsed = 0f;
        while (elapsed < slashRevealDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = slashRevealDuration <= 0f
                ? 1f
                : Mathf.Clamp01(elapsed / slashRevealDuration);
            float easedProgress = 1f - Mathf.Pow(1f - progress, 3f);

            Vector3 halfSlash = slashDirection * length * 0.5f * easedProgress;
            SetSlashPositions(chest - halfSlash, chest + halfSlash);
            yield return null;
        }

        Vector3 fullHalfSlash = slashDirection * length * 0.5f;
        SetSlashPositions(chest - fullHalfSlash, chest + fullHalfSlash);

        yield return new WaitForSecondsRealtime(slashHoldDuration);
    }

    private void SetSlashPositions(Vector3 start, Vector3 end)
    {
        slashOuter.SetPosition(0, start);
        slashOuter.SetPosition(1, end);
        slashCore.SetPosition(0, start);
        slashCore.SetPosition(1, end);
    }

    private void RestorePlayerDeathPresentation()
    {
        if (playerRenderers != null && savedRendererColors != null)
        {
            int count = Mathf.Min(playerRenderers.Length, savedRendererColors.Length);
            for (int i = 0; i < count; i++)
            {
                if (playerRenderers[i] != null)
                    playerRenderers[i].color = savedRendererColors[i];
            }
        }

        if (playerAnimator != null)
        {
            CombatActorHitStop.SetAnimationSpeed(playerAnimator, savedAnimatorSpeed);
            // 같은 프레임에 예약된 Death Trigger가 즉시 Dead 상태로 전환되도록 평가합니다.
        }

        if (slashRoot != null)
            Destroy(slashRoot);

        if (slashMaterial != null)
            Destroy(slashMaterial);

        slashRoot = null;
        slashOuter = null;
        slashCore = null;
        slashMaterial = null;
        playerAnimator = null;
        playerRenderers = null;
        savedRendererColors = null;
    }
}
