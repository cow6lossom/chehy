using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;


public class lectern : MonoBehaviour
{
    [Min(1)]
    [SerializeField] private float detectRange;
    [SerializeField] private LayerMask isPlayer;

    [SerializeField] private TextMeshPro text;
    [SerializeField] private Animator animator;
    
    private int interactClipHash = Animator.StringToHash("Interact");
    
    public bool isinteraction { get; set; }

    [SerializeField] private GameObject uiparent;
    [SerializeField] private Stage stage;
    [SerializeField] private BossProgressSO bossProgress;
    private event Action onGameClear;
    
    private bool canInteract;
    private Coroutine openSelectionRoutine;

    public bool IsBossSelectionOpen => uiparent != null && uiparent.activeInHierarchy;
    public bool IsOpeningBossSelection => openSelectionRoutine != null;

    private void Awake()
    {
        if (animator == null)
            TryGetComponent(out animator);
        if (text != null)
            text.fontSize = 0;
        if (uiparent != null)
            uiparent.SetActive(false);
    }

    private void OnEnable()
    {
        if (stage != null)
        {
            canInteract = stage.IsCleared;
            stage.GameWinHandler += HandleStageCleared;
        }
    }

    private void OnDisable()
    {
        if (openSelectionRoutine != null)
        {
            StopCoroutine(openSelectionRoutine);
            openSelectionRoutine = null;
        }

        if (stage != null)
            stage.GameWinHandler -= HandleStageCleared;
    }

    private void Update()
    {
        Player player = GameSession.Instance != null ? GameSession.Instance.player : null;
        bool inputBlocked = player != null && player.InputCompo != null && player.InputCompo.IsPanelInputBlocked;
        if (canInteract && !inputBlocked && RangePlayer())
        {
            ShowTheSelectStage();
        }
        else if (text != null)
        {
            text.fontSize = 0;
        }
    }

    public bool RangePlayer()
    {
        Collider2D player = Physics2D.OverlapCircle(transform.position, detectRange,isPlayer);
        return player != null;
    }

    public void ShowTheSelectStage()
    {
        if (text != null)
            text.fontSize = 4;

        if (Keyboard.current == null)
            return;

        isinteraction = Keyboard.current.fKey.wasPressedThisFrame;
        if (isinteraction)
        {
            if (bossProgress != null && bossProgress.AreAllBossesDefeated && onGameClear != null)
            {
                onGameClear?.Invoke();
                return;
            }
            
            IsInteraction();
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange); 
    }
    
    
    public void IsInteraction()
    {
        if (uiparent == null || uiparent.activeSelf || openSelectionRoutine != null)
            return;

        if (animator != null && animator.isActiveAndEnabled && animator.runtimeAnimatorController != null)
        {
            animator.SetTrigger(interactClipHash);
            openSelectionRoutine = StartCoroutine(OpenSelectionAfterBookAnimation());
        }
        else
        {
            SetBossSelection();
        }
        
    }

    private IEnumerator OpenSelectionAfterBookAnimation()
    {
        yield return new WaitForSecondsRealtime(0.5f);
        openSelectionRoutine = null;
        SetBossSelection();
    }

    private void HandleStageCleared()
    {
        canInteract = true;
    }

    public void SetBossSelection()
    {
        if (uiparent == null)
            return;

        Transform canvasRoot = uiparent.transform.parent;
        if (canvasRoot != null && canvasRoot.TryGetComponent(out Canvas canvas))
            canvas.gameObject.SetActive(true);

        uiparent.SetActive(true);
    }
    
}
