using System.Collections;
using System.Collections.Generic;
using Tyu.Scripts;
using Tyu.Scripts.Boss;
using Tyu.Scripts.Boss.FSM;
using Tyu.Scripts.SO;
using UnityEngine;

public class WantedLegController : AbstractBoss, IStateMachine
{
    [SerializeField] private List<AttackSettingSO> firAttacks;
    [SerializeField] private List<AttackSettingSO> secAttacks;
    [SerializeField] private AttackMoveSO chargeAttackMove;
    [SerializeField] private AttackSettingSO roarAttack;
    [SerializeField] private BoxCollider2D roarAvailableArea;
             
    private BossStateMachine _behaviourStateMachine;
    public GetNoneCoolAttackModule GetNoneCoolAttack { get; private set; }
    public PatternCoolTimeChecker CoolTimeChecker { get; private set; }
    public float lastAtkTime { get; private set; }
    public float dealTime { get; private set; }
    public bool _isSecPhase { get; private set; }
    [SerializeField] private Transform player;

    [SerializeField] private float cryingHealthThreshold;
    [SerializeField] private float cryingDelay = 25f;
    
    
    private bool _isCryingTimerStarted;
    private float _cryingReadyTime;
    private bool _hasCryingStarted;
    public bool CanEnterPhase2 { get; private set; }
    public bool IsBattleStarted { get; private set; }
    public bool CanStartCrying => _isCryingTimerStarted && !_hasCryingStarted && !CanEnterPhase2 && _cryingReadyTime >= 0f && Time.time >= _cryingReadyTime;
    
    private WantedLegRecoveryState recoveryState;
    private PlayerMovment playerMovement;

    [Header("Curse")]
    [SerializeField] private float curseDuration = 3f;
    [SerializeField] private float curseMultiplier = 0.7f;
    private float originalSpeed;
    private bool isCurseActive;
    
    
     
    private void Start()=> Initialize(player);
             
    public override void Initialize(Transform playerTrm)
    {
        base.Initialize(playerTrm);
        playerMovement = TargetPlayer.gameObject.GetComponentInChildren<PlayerMovment>();
        moveMd.Init();
        healthMd.Initialize(bossStat, this);
        moveMd.Speed = bossStat.FirSpeed;
   
        healthMd.OnHpChanged += HandleHpChanged;
        
        IsBattleStarted = false;
        _behaviourStateMachine = new BossStateMachine(this);
        _behaviourStateMachine.AddState(StateEnum.Idle, new WantedLegIdleState(_behaviourStateMachine, "Idle",
            renderMd, this));
        _behaviourStateMachine.AddState(StateEnum.Chase, new WantedLegChaseState(_behaviourStateMachine, "Walk",
            renderMd, firAttacks, this));
        _behaviourStateMachine.AddState(StateEnum.Intro, new WantedLegIntroState(_behaviourStateMachine, "Intro",
            renderMd, this));

        AttackSettingSO chargeAttackData = firAttacks.Find(attack => attack.AttackType == AttackEnum.Charge);
        _behaviourStateMachine.AddState(StateEnum.Charge, new WantedLegChargeState(_behaviourStateMachine, "Charge",
            chargeAttackMove, chargeAttackData, renderMd, this));
        _behaviourStateMachine.AddState(StateEnum.Roar, new WantedLegRoarState(_behaviourStateMachine, "Roar", renderMd, roarAttack, this));
        _behaviourStateMachine.AddState(StateEnum.Crying, new WantedLegCryingState(_behaviourStateMachine, "Crying", renderMd, this));
        
        AttackSettingSO curseAttackData = firAttacks.Find(attack => attack.AttackType == AttackEnum.Curse);
        _behaviourStateMachine.AddState(StateEnum.Curse, new WantedLegCurseState(_behaviourStateMachine, "Curse", renderMd, curseAttackData, this));
        
         recoveryState = new WantedLegRecoveryState(_behaviourStateMachine, this);
        _behaviourStateMachine.AddState(StateEnum.DealTime, recoveryState);
        
        CoolTimeChecker = new PatternCoolTimeChecker(); //쿨타임 관리자 생성
        
        foreach (AttackSettingSO attack in firAttacks) //공격별 쿨타임 타이머 등록
        {
            CoolTimeChecker.AddCoolTimer(attack.AttackType, attack);
        }
        
        CoolTimeChecker.AddCoolTimer(AttackEnum.Roar, roarAttack);
        
        GetNoneCoolAttack = new GetNoneCoolAttackModule(CoolTimeChecker); //공격 선택 모듈 생성
        _behaviourStateMachine.Initialize(StateEnum.Intro);
     
        renderMd.Initialize(this, transform);
    }
    
     
    private void SecondPhase()
    {
        _behaviourStateMachine.ChangeState(StateEnum.Phase2);
    }
    
    public void EndTrigger()
    {
        _behaviourStateMachine.EndTrigger();
    }
     
    public void CallBackTrigger()
    {
        _behaviourStateMachine.CallbackTrigger();
    }
    
    private void Update()
    {
        _behaviourStateMachine.UpdateState();
    }
     
    public Vector2 GetDirDistanceToPlayer() 
    {
        return (TargetPlayer.position - transform.position);
    }

    public void CompleteIntro()
    {
        IsBattleStarted = true;
    }

    private void HandleHpChanged(float currentHp)
    {
        if (currentHp > cryingHealthThreshold)
            return;

        if (_isCryingTimerStarted)
            return;

        if (CanEnterPhase2)
            return;

        _isCryingTimerStarted = true;
        _cryingReadyTime = Time.time + cryingDelay; //25초 지났는지 확인하기 위함
    }

    public void MarkCryingStarted()
    {
        _hasCryingStarted = true;
    }

    public bool CanUseRoar()
    {
        if (roarAttack == null) return false;
        if (roarAvailableArea == null) return false;

        bool isInsideArea = roarAvailableArea.OverlapPoint(TargetPlayer.position);
        
        if (!isInsideArea) return false;

        return CoolTimeChecker.CheckCoolTime(roarAttack.AttackType);

    }

    public void StartRecovery(float duration)
    {
        recoveryState.SetRecovery(duration);
        _behaviourStateMachine.ChangeState(StateEnum.DealTime);
    }

    public void ApplyCurseToPlayer()
    {
        //플레이어의 이동속도를 3초 동안 30% 감소
        if (playerMovement == null) return;
        
        if (isCurseActive) return;
        isCurseActive = true;
        
        originalSpeed = playerMovement.Speed;
        playerMovement.Speed = originalSpeed * curseMultiplier;
        StartCoroutine(CurseRoutine());
    }

    private IEnumerator CurseRoutine()
    {
        yield return new WaitForSeconds(curseDuration);
        ResetCurseFromPlayer();
    }

    private void ResetCurseFromPlayer()
    {
        if (!isCurseActive) return;
        
        if (playerMovement == null) return;
        
        playerMovement.Speed = originalSpeed;
        isCurseActive = false;
    }

  
    
}
