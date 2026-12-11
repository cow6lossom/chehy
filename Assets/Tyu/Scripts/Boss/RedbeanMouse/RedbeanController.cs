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

        private BossStateMachine _behaviourStateMachine;
        public GetNoneCoolAttackModule GetNoneCoolAttack { get; private set; }
        public PatternCoolTimeChecker CoolTimeChecker { get; private set; }
        public float lastAtkTime { get; private set; }
        public float dealTime { get; private set; }
        public bool _isSecPhase { get; private set; }
        public bool hasLotusDealTime { get; private set; }
        public event Action OnChaseEnter;
        private bool isInitialized;
        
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
            _isSecPhase = true;
            moveMd.Speed = bossStat.SecSpeed;
            renderMd.ChangeAnimBool(Animator.StringToHash("Phase2"),true);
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
            if (isInitialized)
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
