using System;
using System.Collections;
using Chahn._00.Scripts.SnailBride;
using Tyu.Scripts.Modules;
using UnityEngine;
using WSH._01.Scripts.SnailBride.Skills;
using WSH._01.Scripts.SO;

namespace WSH._01.Scripts.SnailBride.Bachelor
{
    public class Bachelor : MonoBehaviour
    {
        [SerializeField] private SnailBrideListSO _list;
        [SerializeField] private BachelorAnimation _animation;
        [SerializeField] private SnailBrideHandActive _handActive;

        [Header("Compo")]
        [SerializeField] private BachelorHealth _health;
        [SerializeField] private BachelorMovement _movement;
        
        [Header("Skills")]
        [SerializeField] private BachelorNormalAttack _normalAttack;
        [SerializeField] private BachelorWithLive _withLive;

        [Header("TwoSKill")]
        [SerializeField] private float _twoAttackCoolTime;
        [SerializeField] private float _twoCurrentAttackTime;
        
        [SerializeField] private bool _attacking;
        [SerializeField] private bool _isLive;
        [SerializeField] private bool _threeAttack;
        private bool _initialized;
        private Coroutine _deathRoutine;

        public event Action CommandRushStarted;
        public bool IsAlive => _isLive && isActiveAndEnabled && _health != null && _health._currentHp > 0f;
        
        [SerializeField] private LayerMask _whatIsPlayer;

        private void Awake()
        {
            _health = GetComponentInChildren<BachelorHealth>();
            _movement = GetComponentInChildren<BachelorMovement>();
            
            _normalAttack = GetComponentInChildren<BachelorNormalAttack>();
            _withLive = GetComponentInChildren<BachelorWithLive>();

            _animation = GetComponent<BachelorAnimation>();
            
            SetValue();
        }

        private void OnEnable()
        {
            _isLive = true;

            _twoCurrentAttackTime = _twoAttackCoolTime;

            _health.OnDeath += Dead;
        }

        private void OnDisable()
        {
            _health.OnDeath -= Dead;
        }

        public void Initialize(Transform playerTransform)
        {
            if (_initialized || playerTransform == null)
                return;

            _movement.Initialize(playerTransform, 2.4f);
            _withLive.SetPlayer(playerTransform);
            _animation.SetMoving(true);
            _initialized = true;
        }

        private void Update()
        {
            if (!_initialized || !IsAlive)
                return;

            ThreeAttacking();
            
            if (_attacking)
                return;

            Collider2D target = Physics2D.OverlapCircle(transform.position, _normalAttack.range, _whatIsPlayer);

            if (target != null && target.TryGetComponent<HealthModule>(out HealthModule health))
            {
                StartCoroutine(OneSkill());
            } 
            else if (_twoCurrentAttackTime > 0)
            {
                _twoCurrentAttackTime -= Time.deltaTime;
            }
            else
            {
                StartCoroutine(TwoSkill());
            }
        }

        IEnumerator OneSkill() // 평타
        {
            _attacking = true;
            _normalAttack.StartAttack();
            yield return new WaitForSeconds(_normalAttack.readyTime + _normalAttack.recoveryTime + 0.01f);
            _attacking = false;
        }

        IEnumerator TwoSkill() // 돌진
        {
            _attacking = true;
            _twoCurrentAttackTime = _twoAttackCoolTime;
            _withLive.StartAttack();
            yield return new WaitForSeconds(_withLive._readyTime + _withLive.ChargeDuration + _withLive._dealTime);
            _attacking = false;
        }

        public void ThreeSkill()
        {
            if (!IsAlive)
                return;

            _attacking = true;
            _threeAttack = true;
            AllCoroutineCancel();
            _animation.SetMoving(true);
            _movement.StartMove();
            StartCoroutine(ThreeSkillCoroutine());
            CommandRushStarted?.Invoke();
        }

        void ThreeAttacking()
        {
            if (!_threeAttack)
                return;

            Collider2D target = Physics2D.OverlapCircle(transform.position, 1f, _whatIsPlayer);

            if (target != null && target.TryGetComponent<HealthModule>(out HealthModule health))
            {
                if (!_handActive.SelectAttack(this))
                    return;

                _threeAttack = false;
                _movement.StopMove();
            }
        }

        IEnumerator ThreeSkillCoroutine()
        {
            yield return new WaitForSeconds(_list.SnailBrideList[0].ReadyTime * 2 + 3 + _list.SnailBrideList[0].RecoveryTime);
            if (_threeAttack)
                FinishHandSignal();
        }

        public void FinishHandSignal()
        {
            if (!IsAlive)
                return;

            _attacking = false;
            _threeAttack = false;
            _movement.StartMove();
            _animation.SetMoving(true);
        }

        void AllCoroutineCancel()
        {
            _normalAttack.StopLogic();
            _withLive.StopAttack();
        }

        void Dead()
        {
            _isLive = false;
            _threeAttack = false;
            _attacking = false;
            _handActive?.CancelAttack(this);
            StopAllCoroutines();
            AllCoroutineCancel();

            // 즉시 비활성화하지 않고 사망 애니메이션을 끝까지 보여준 뒤 제거한다.
            float deathAnimationDuration = _animation.PlayDeath();
            _deathRoutine = StartCoroutine(DisableAfterDeathAnimation(deathAnimationDuration));
        }

        private IEnumerator DisableAfterDeathAnimation(float duration)
        {
            yield return new WaitForSeconds(Mathf.Max(0f, duration));
            _deathRoutine = null;
            gameObject.SetActive(false);
        }

        void SetValue()
        { 
            _normalAttack.GetStat(_list.BachelorList[0]);
            _withLive.GetStat(_list.BachelorList[1]);

            _twoAttackCoolTime = _list.BachelorList[1].CoolTime;
        }
    }
}
