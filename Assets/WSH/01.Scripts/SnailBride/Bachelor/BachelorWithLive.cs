using System;
using System.Collections;
using Chahn._00.Scripts.SnailBride;
using Tyu.Scripts.Modules;
using UnityEngine;
using WSH._01.Scripts.SO;

namespace WSH._01.Scripts.SnailBride.Bachelor
{
    public class BachelorWithLive : MonoBehaviour
    {
        [SerializeField] private BachelorMovement _movement;
        [SerializeField] private BachelorHealth _health;
        [SerializeField] private BachelorAnimation _animation;
        
        [SerializeField] private Transform _playerTrm;

        [SerializeField] private Vector2 _moveDir;
        
        [SerializeField] private float _damage;
        [SerializeField] private float _range;
        [field:SerializeField] public float _readyTime { get; private set; }
        [field:SerializeField] public float _dealTime { get; private set; }

        [SerializeField] private float _rushSpeed;
        [SerializeField, Min(0.05f)] private float chargeDuration = 0.4f;
        public float ChargeDuration => chargeDuration;
        private float chargeEndsAt;

        [SerializeField] private bool _attacking;
        [SerializeField] private bool _attackComplete;

        [SerializeField] private LayerMask _whatIsWall;
        [SerializeField] private LayerMask playerLayers = 1 << 9;

        public event Action ChargeStarted;
        public event Action<Vector3, Vector2> AttackReleased;

        private Coroutine _attackRoutine;
        private Coroutine _dealTimeRoutine;

        private void Awake()
        {
            _movement = transform.parent.GetComponentInChildren<BachelorMovement>();
            _health = transform.parent.GetComponentInChildren<BachelorHealth>();
            _animation = transform.parent.GetComponent<BachelorAnimation>();
            
            _rushSpeed = 10f;
        }

        public void SetPlayer(Transform playerTransform)
        {
            _playerTrm = playerTransform;
        }

        private void OnEnable()
        {
            _health.OnDeath += Dead;
        }

        private void OnDisable()
        {
            _health.OnDeath -= Dead;
        }

        private void Update()
        {
            if (!_attacking)
                return;

            Collider2D wall = Physics2D.OverlapCircle(transform.position, _range, _whatIsWall);
            
            if (wall != null)
            {
                // 돌진 중 벽과 충돌하면 일반 후딜 대신 기절 애니메이션을 재생한다.
                _dealTimeRoutine = StartCoroutine(StunLogic());

                return;
            }

            if (Time.time >= chargeEndsAt)
            {
                _dealTimeRoutine = StartCoroutine(DealTimeLogic());

                return;
            }

            _movement.Skill(_moveDir, _rushSpeed);

            if (_attackComplete)
                return;

            Collider2D hit = Physics2D.OverlapCircle(transform.position, _range, playerLayers);
            Player player = hit != null ? hit.GetComponentInParent<Player>() : null;
            if (player == null)
                return;

            _attackComplete = true;
            HealthModule.ApplyHit(player, _damage, transform);
        }

        public void StartAttack()
        {
            _animation.PlayChargeReady();
            _attackRoutine = StartCoroutine(AttackLogic());
        }
        
        public void StopAttack()
        {
            if (_attackRoutine != null)
            {
                StopCoroutine(_attackRoutine);
                _attackRoutine = null;
            }

            if (_dealTimeRoutine != null)
            {
                StopCoroutine(_dealTimeRoutine);
                _dealTimeRoutine = null;
            }

            _attacking = false;
            _attackComplete = false;
            _animation.SetCharging(false);
            _animation.SetStunned(false);
        }

        IEnumerator AttackLogic()
        {
            _movement.StopMove();
            GetDirection();
            yield return new WaitForSeconds(_readyTime);
            _attackRoutine = null;
            chargeEndsAt = Time.time + chargeDuration;
            _animation.SetCharging(true);
            _attacking = true;
            ChargeStarted?.Invoke();
            AttackReleased?.Invoke(transform.position, _moveDir);
        }

        IEnumerator DealTimeLogic()
        {
            _attacking = false;
            _attackComplete = false;
            _movement.StopMove();
            _animation.SetCharging(false);
            _animation.PlayRecover();
            yield return new WaitForSeconds(_dealTime);
            _dealTimeRoutine = null;
            _movement.StartMove();
            _animation.SetMoving(true);
        }

        IEnumerator StunLogic()
        {
            _attacking = false;
            _attackComplete = false;
            _movement.StopMove();
            _animation.SetCharging(false);
            _animation.SetStunned(true);

            // 기존 돌진 후딜 시간을 벽 충돌 기절 시간으로 재사용한다.
            yield return new WaitForSeconds(_dealTime);

            _dealTimeRoutine = null;
            _animation.SetStunned(false);
            _movement.StartMove();
            _animation.SetMoving(true);
        }
        
        public void GetStat(SnailBrideStatSO stat)
        {
            _damage = stat.Damage;
            _range = stat.Range;
            _readyTime = stat.ReadyTime;
            _dealTime = stat.RecoveryTime;
        }

        void Dead()
        {
            StopAttack();
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, _range);
        }

        void GetDirection()
        {
            _moveDir = (_playerTrm.position - transform.position).normalized;
        }
    }
}
