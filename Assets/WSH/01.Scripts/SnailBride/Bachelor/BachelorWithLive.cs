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

        [SerializeField] private bool _attacking;
        [SerializeField] private bool _attackComplete;

        [SerializeField] private LayerMask _whatIsWall;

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
                _dealTimeRoutine = StartCoroutine(DealTimeLogic());

                return;
            }

            _movement.Skill(_moveDir, _rushSpeed);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_attacking && !_attackComplete && other.CompareTag("Player"))
            {
                if (other.TryGetComponent<HealthModule>(out HealthModule health))
                {
                    health.GetDamage(_damage);
                }
                _attackComplete = true;
            }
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
        }

        IEnumerator AttackLogic()
        {
            _movement.StopMove();
            yield return new WaitForSeconds(_readyTime);
            _attackRoutine = null;
            GetDirection();
            _animation.SetCharging(true);
            _attacking = true;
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
