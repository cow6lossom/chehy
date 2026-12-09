using System;
using System.Collections.Generic;
using System.Security;
using Chahn._00.Scripts.Shop;
using Key._00.Scripts.Skill;
using Tyu.Scripts.Boss.FSM;
using Tyu.Scripts.Modules;
using Tyu.Scripts.SO;
using UnityEngine;

namespace Tyu.Scripts.Boss.RedbeanMouse
{
    public class RedbeanController : AbstractBoss, IStateMachine
    {
        [SerializeField] private DealTimeAnimListSO dealTimeList;
        [SerializeField] private List<AttackSettingSO> firAttacks;
        [SerializeField] private List<AttackSettingSO> secAttacks;
        [SerializeField] private List<AttackMoveSO> attackMoves;
        [SerializeField] private RedBeanLotusMaker lotusMaker;
        [SerializeField] private ShopFlowController shopFlowController;
        [SerializeField] private Stage stage;
        [SerializeField] private RedbeanMouseHairpin hairpin;
        [SerializeField] private FlowerHairpin flowerHairpin;
        [SerializeField] private ItemInteractable itemPrefab;
        [SerializeField] private RedbeanCutsceneFlow cutsceneFlow;

        private BossStateMachine _behaviourStateMachine;
        public GetNoneCoolAttackModule GetNoneCoolAttack { get; private set; }
        public PatternCoolTimeChecker CoolTimeChecker { get; private set; }
        public float lastAtkTime { get; private set; }
        public float dealTime { get; private set; }
        public bool _isSecPhase { get; private set; }
        public bool hasLotusDealTime { get; private set; }
        public event Action OnChaseEnter;
        private bool isInitialized;
        private bool isCutscenePlaying;
        private bool isDead;
        private bool isDeathFlowCompleted;
        
        public bool IsInRecovery => isActiveAndEnabled && !isCutscenePlaying && !isDead &&
                                    _behaviourStateMachine?.IsInRecovery == true;

        private ItemHandler playerItemHandler;
        
        public override void Initialize(Transform playerTrm)
        {
            if (isInitialized || playerTrm == null)
                return;

            isInitialized = true;
            base.Initialize(playerTrm);
            healthMd.Initialize(bossStat, this);
            moveMd.Speed = bossStat.FirSpeed;
            healthMd.OnSecondPhase += SecondPhase;
            CoolTimeChecker = new PatternCoolTimeChecker();
            _behaviourStateMachine = new BossStateMachine(this);
            _behaviourStateMachine.AddState(StateEnum.Idle, new RedbeanMouseIdle(_behaviourStateMachine, "Idle",
                renderMd, this));
            _behaviourStateMachine.AddState(StateEnum.Chase, new RedbeanMouseChaseState(_behaviourStateMachine, "Walk",
                renderMd, this, firAttacks, secAttacks));
            _behaviourStateMachine.AddState(StateEnum.SleeveAttack, new RedBeanMouseSoMaeSlash(_behaviourStateMachine, "SleeveAttack",
                this, renderMd, firAttacks));
            _behaviourStateMachine.AddState(StateEnum.Lotus1, new RedbeanMouseLotusOne(_behaviourStateMachine,  "Lotus1", renderMd, this, firAttacks, lotusMaker));
            _behaviourStateMachine.AddState(StateEnum.Lotus2, new RedBeanMouseLotusTwo(_behaviourStateMachine,  "Lotus2", renderMd, this, firAttacks, lotusMaker));
            
            _behaviourStateMachine.AddState(StateEnum.Stab, new RedbeanMouseManyStab(_behaviourStateMachine, "Jirugi", renderMd, this, secAttacks, attackMoves));
            _behaviourStateMachine.AddState(StateEnum.HairpinShoot, new RedbeanMouseHairpinState(_behaviourStateMachine, "HairpinShoot", renderMd, secAttacks, this,hairpin));
            var flowerAttack = secAttacks.Find(data => data != null && data.AttackType == AttackEnum.FlowerHairpin);
            if (flowerHairpin != null && flowerAttack != null)
            {
                _behaviourStateMachine.AddState(StateEnum.FlowerHairpin,
                    new RedbeanMouseFlowerHairpin(_behaviourStateMachine, "FlowerHairpin", renderMd, this, flowerAttack, flowerHairpin));
            }

            var dealTime = new DealTimeState(_behaviourStateMachine, renderMd, moveMd, dealTimeList);

            GetNoneCoolAttack = new GetNoneCoolAttackModule(CoolTimeChecker);
            renderMd.Initialize(this, transform);
            _behaviourStateMachine.Initialize(StateEnum.Idle);
            Debug.Log(3);
            healthMd.OnDeath += DeathEvent;
            renderMd.ChangeAnimBool(Animator.StringToHash("Initialized"),true);
            
            playerItemHandler = playerTrm.GetComponentInChildren<ItemHandler>(true);
        }

        [ContextMenu("GetDamage")]
        private void TestDamage() => GetDamage(1800);
        
        
        
        private void DeathEvent()
        {
            if (isDead)
                return;

            isDead = true;
            BeginCutscene();

            if (cutsceneFlow == null ||
                !cutsceneFlow.PlayDeath(TargetPlayer, CompleteDeath))
            {
                CompleteDeath();
            }
        }

        private void CompleteDeath()
        {
            if (isDeathFlowCompleted)
                return;

            isDeathFlowCompleted = true;
            isCutscenePlaying = false;
            DropItem();
            stage.Execute();
        }

        private void OnDestroy()
        {
            if (!isInitialized || healthMd == null)
                return;

            healthMd.OnSecondPhase -= SecondPhase;
            healthMd.OnDeath -= DeathEvent;
        }

        private void SecondPhase()
        {
            if (_isSecPhase || isDead)
                return;

            BeginCutscene();

            if (cutsceneFlow == null ||
                !cutsceneFlow.PlayPhaseTwo(TargetPlayer, CompleteSecondPhase))
            {
                CompleteSecondPhase();
            }
        }

        private void CompleteSecondPhase()
        {
            if (isDead)
                return;

            _isSecPhase = true;
            moveMd.Speed = bossStat.SecSpeed;
            renderMd.gameObject.SetActive(true);
            renderMd.PlayAnimation();
            renderMd.ChangeAnimBool(Animator.StringToHash("Phase2"),true);

            // 컷씬 직전 공격 상태가 남아 있으면 Animator만 Idle로 보인 채 FSM이 멈출 수 있습니다.
            // 2페이즈는 항상 Chase부터 다시 시작해 정상적으로 공격 조건을 검사하게 합니다.
            _behaviourStateMachine.ChangeState(StateEnum.Chase);
            isCutscenePlaying = false;
        }

        private void BeginCutscene()
        {
            isCutscenePlaying = true;
            moveMd.StopMove();
            renderMd.PauseAnimation();
            renderMd.gameObject.SetActive(false);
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
            if (isInitialized && !isCutscenePlaying && !isDead)
                _behaviourStateMachine.UpdateState();
        }

        public Vector2 GetDirToPlayer()
        {
            Debug.Log("used");
            return (TargetPlayer.position - transform.position).normalized;
        }

        public bool ChaseEnter()
        {
            OnChaseEnter?.Invoke();
            return OnChaseEnter != null;
        }
        
        public void DropItem()
        {
            if (itemPrefab == null || playerItemHandler == null) return;
       
            ItemInteractable droppedItem = Instantiate(itemPrefab, transform.position, Quaternion.identity);
       
            droppedItem.Initialize(playerItemHandler);
        }

    }

}
