using System;
using System.Collections;
using PrimeTween;
using Tyu.Scripts.Modules;
using UnityEngine;
using WSH._01.Scripts.SO;

namespace WSH._01.Scripts.SnailBride.Skills
{
    public class SnailBrideRoll : MonoBehaviour
    {
        [SerializeField] private BossAttackFeel attackFeel = new BossAttackFeel();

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
        public bool IsRecovering => Time.time < recoveryEndsAt;
        private float recoveryEndsAt;

        [SerializeField] private bool _attacking;
        [SerializeField] private bool _attackComplete;

        [SerializeField] private LayerMask _whatIsPlayer;
        [SerializeField] private LayerMask _whatIsWall;

        private void Awake()
        {
            _movement = transform.root.GetComponentInChildren<SnailBrideMovement>();
            _maxDashCount = 3;
        }

        public void SetPlayer(Transform playerTransform)
        {
            _playerTrm = playerTransform;
        }

        private void Update()
        {
            if (!_attacking)
                return;
            
            _movement.Rush(_moveDir, _rushSpeed);
            
            Collider2D target = Physics2D.OverlapCircle(transform.position, _range, _whatIsPlayer);
            Collider2D wall = Physics2D.OverlapCircle(transform.position, _range, _whatIsWall);
            
            if (target != null && !_attackComplete)
            {
                if(target.TryGetComponent<HealthModule>(out HealthModule health))
                {
                    _attackComplete = true;
                    HealthModule.ApplyHit(health, _damage, transform);
                }
            }

            if (wall != null)
            { 
                StartCoroutine(NextAttack());
            }
        }

        public void Attack()
        {
            GetDirection();
            _dashCount = _maxDashCount;
            attackFeel.Impact(this, transform.position, Vector2.one * (_range * 2f), BossAttackFeel.Shell);
            recoveryEndsAt = 0f;
            _attacking = true;
        }

        IEnumerator NextAttack()
        {
            _dashCount--;
            _movement.StopMove();
            _attacking = false;
            yield return new WaitForSeconds(0.5f);
            _movement.StartMove();
            yield return new WaitForSeconds(0.5f);
            _movement.StopMove();
            
            if (_dashCount > 0)
            {
                attackFeel.Warning(this, transform.position, Vector2.one * (_range * 2f), BossAttackFeel.Shell, readyTime);
                yield return new WaitForSeconds(readyTime);
                GetDirection();
                attackFeel.Impact(this, transform.position, Vector2.one * (_range * 2f), BossAttackFeel.Shell);
                _attacking = true;
                _attackComplete = false;
            }
            else
            {
                _attackComplete = false;
                recoveryEndsAt = Time.time + recoveryTime;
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

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, _range);
        }
    }
}
