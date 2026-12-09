using System;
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

    private void Awake()
    {
        text.fontSize = 0;
        uiparent.SetActive(false);
    }

    private void OnEnable()
    {
        if (stage != null)
            stage.GameWinHandler += HandleStageCleared;
    }

    private void OnDisable()
    {
        if (stage != null)
            stage.GameWinHandler -= HandleStageCleared;
    }

    private void Update()
    {
        if(canInteract && RangePlayer())
        {
            ShowTheSelectStage();
        }
        else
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
        text.fontSize = 4;

        if (Keyboard.current == null)
            return;

        isinteraction = Keyboard.current.fKey.wasPressedThisFrame;
        if (isinteraction)
        {
            if (bossProgress == null)
                return;
            
            if (bossProgress.AreAllBossesDefeated)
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
        animator.SetTrigger(interactClipHash);
        
    }

    private void HandleStageCleared()
    {
        canInteract = true;
    }

    public void SetBossSelection()
    {
        uiparent.SetActive(true);
    }
    
}
