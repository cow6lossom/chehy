using System;
using System.Collections;
using Tyu.Scripts.Modules;
using UnityEngine;
using WSH._01.Scripts.SO;

namespace WSH._01.Scripts.SnailBride.Skills
{
    public class SnailBrideRoll : MonoBehaviour
    {
        [SerializeField] private SnailBrideMovement _movement;
        [SerializeField] private Transform _playerTrm;

        [SerializeField] private Vector2 _moveDir;
        
        [SerializeField] private int _maxDashCount;
        [SerializeField] private int _dashCount;

        [SerializeField] private float _rushSpeed;
        [SerializeField] private float _damage;
        [SerializeField] private float _range;
        public float readyTime;
        public float recoveryTime;

        [SerializeField] private bool _attacking;
        [SerializeField] private bool _attackComplete;

        [SerializeField] private LayerMask _whatIsWall;

        private void Awake()
        {
            _movement = transform.root.GetComponentInChildren<SnailBrideMovement>();
            _playerTrm = GameObject.FindWithTag("Player").transform;
            _rushSpeed = 15f;
            _maxDashCount = 3;
        }

        private void Update()
        {
            if (!_attacking)
                return;
            
            _movement.Rush(_moveDir, _rushSpeed);
            
            Collider2D target = Physics2D.OverlapCircle(transform.position, _range, _whatIsWall);

            if (target != null)
            {
                StartCoroutine(NextAttack());
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!_attackComplete && other.gameObject.CompareTag("Player"))
            {
                if (other.TryGetComponent<HealthModule>(out HealthModule health))
                {
                    health.GetDamage(_damage);
                    _attackComplete = true;
                }
            }
        }

        public void Attack()
        {
            Debug.Log(1);
            GetDirection();
            _dashCount = _maxDashCount;
            _attacking = true;
        }

        IEnumerator NextAttack()
        {
            _movement.StopMove();
            _attacking = false;
            _movement.StartMove();
            yield return new WaitForSeconds(1);
            _movement.StopMove();
            
            if (_dashCount > 0)
            {
                _dashCount--;
                yield return new WaitForSeconds(readyTime);
                GetDirection();
                _attacking = true;
                _attackComplete = false;
            }
            else
            {
                _attackComplete = false;
                yield return new WaitForSeconds(recoveryTime);
                _movement.StartMove();
            }
        }

        public void GetStat(SnailBrideStatSO stat)
        {
            _damage = stat.Damage;
            _range = stat.Range;
            readyTime = stat.ReadyTime;
            recoveryTime = stat.RecoveryTime;
        }

        public void Dead()
        {
            StopCoroutine(NextAttack());
            _attacking = false;
            _movement.StopMove();
        }

        void GetDirection()
        {
            _moveDir = (_playerTrm.position - transform.position).normalized;
        }
    }
}
