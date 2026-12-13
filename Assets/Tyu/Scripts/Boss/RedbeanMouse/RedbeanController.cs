using System;
using System.Collections;
using System.Collections.Generic;
using System.Security;
using Chahn._00.Scripts.BattleFeedback;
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
        private static readonly int PhaseTwoParameter = Animator.StringToHash("Phase2");
        private static readonly int InitializedParameter = Animator.StringToHash("Initialized");
        private static readonly int PhaseTwoWalkState = Animator.StringToHash("Base Layer.2_Walk");
        private static readonly int WalkParameter = Animator.StringToHash("Walk");

        [SerializeField] private DealTimeAnimListSO dealTimeList;
        [SerializeField] private List<AttackSettingSO> firAttacks;
        [SerializeField] private List<AttackSettingSO> secAttacks;
        [SerializeField] private List<AttackMoveSO> attackMoves;
        [SerializeField] private RedBeanLotusMaker lotusMaker;
        [SerializeField] private ShopFlowController shopFlowController;
        [SerializeField] private Stage stage;
        [SerializeField] private RedbeanMouseHairpin hairpin;
        [SerializeField] private FlowerHairpinAttack flowerHairpin;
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
            renderMd.ChangeAnimBool(PhaseTwoParameter, false);
            _behaviourStateMachine.Initialize(StateEnum.Idle);
            healthMd.OnDeath += DeathEvent;
            renderMd.ChangeAnimBool(InitializedParameter, true);
            
            playerItemHandler = playerTrm.GetComponentInChildren<ItemHandler>(true);
        }

        [ContextMenu("GetDamage")]
        private void TestDamage() => GetDamage(1800);
        
        
        
        private void DeathEvent()
        {
            if (isDead)
                return;

            isDead = true;
            StartCoroutine(PlayDeathFlow());
        }

        private IEnumerator PlayDeathFlow()
        {
            if (Camera.main != null && Camera.main.TryGetComponent(out BossCombatPresentation presentation))
                yield return presentation.StartDefeatFreeze(renderMd.GetComponentInChildren<SpriteRenderer>());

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
            gameObject.SetActive(false);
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
            if (_isSecPhase || isDead || isCutscenePlaying)
                return;

            BeginCutscene();

            if (cutsceneFlow == null ||
                !cutsceneFlow.PlayPhaseTwo(TargetPlayer, PrepareSecondPhase, ResumeSecondPhase))
            {
                PrepareSecondPhase();
                ResumeSecondPhase();
            }
        }

        private void PrepareSecondPhase()
        {
            if (isDead)
                return;

            _isSecPhase = true;
            OnChaseEnter = null;
            moveMd.Speed = bossStat.SecSpeed;
            renderMd.gameObject.SetActive(true);
            renderMd.ChangeAnimBool(InitializedParameter, true);
            renderMd.ChangeAnimBool(PhaseTwoParameter, true);

            //컷씬 후 페이즈 2는 chaseState부터 시작한다
            renderMd.ChangeAnimBool(WalkParameter, true);
            // Apply the phase-two sprite while the cutscene overlay is still opaque.
            renderMd.ApplyAnimationPose(PhaseTwoWalkState);
        }

        private void ResumeSecondPhase()
        {
            if (isDead)
                return;

            _behaviourStateMachine.ChangeState(StateEnum.Chase);
            renderMd.PlayAnimation();
            isCutscenePlaying = false;
        }

        private void BeginCutscene()
        {
            isCutscenePlaying = true;
            // 공격 이동 Tween 도중 페이즈가 바뀔 수 있기때문에 컷씬보다 먼저 취소한다
            moveMd.CancelTween();
            moveMd.StopMove();
            renderMd.PauseAnimation();
            renderMd.gameObject.SetActive(false);
        }
        public void EndTrigger()
        {
            if (!isCutscenePlaying && !isDead)
                _behaviourStateMachine.EndTrigger();
        }

        public void CallBackTrigger()
        {
            if (!isCutscenePlaying && !isDead)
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
            Action recovery = OnChaseEnter;
            recovery?.Invoke();
            return recovery != null;
        }
        
        public void DropItem()
        {
            if (itemPrefab == null || playerItemHandler == null) return;
       
            ItemInteractable droppedItem = Instantiate(itemPrefab, transform.position, Quaternion.identity);
       
            droppedItem.Initialize(playerItemHandler);
        }

    }

}
