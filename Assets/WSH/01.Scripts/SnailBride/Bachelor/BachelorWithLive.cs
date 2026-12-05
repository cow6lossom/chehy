using System;
using System.Collections;
using Tyu.Scripts.Modules;
using UnityEngine;
using WSH._01.Scripts.SO;

namespace WSH._01.Scripts.SnailBride.Bachelor
{
    public class BachelorWithLive : MonoBehaviour
    {
        [SerializeField] private BachelorMovement _movement;
        [SerializeField] private BachelorHealth _health;
        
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

        private void Awake()
        {
            _movement = transform.parent.GetComponentInChildren<BachelorMovement>();
            _health = transform.parent.GetComponentInChildren<BachelorHealth>();
            
            _playerTrm = GameObject.FindWithTag("Player").transform;
            _rushSpeed = 10f;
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
                StartCoroutine(DealTimeLogic());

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
            StartCoroutine(AttackLogic());
        }
        
        public void StopAttack()
        {
            StopCoroutine(DealTimeLogic());
        }

        IEnumerator AttackLogic()
        {
            _movement.StopMove();
            yield return new WaitForSeconds(_readyTime);
            GetDirection();
            _attacking = true;
        }

        IEnumerator DealTimeLogic()
        {
            _attacking = false;
            _attackComplete = false;
            _movement.StopMove();
            yield return new WaitForSeconds(_dealTime);
            _movement.StartMove();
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
            StopCoroutine(AttackLogic());
            StopCoroutine(DealTimeLogic());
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
