using System;
using System.Collections;
using Chahn._00.Scripts.SnailBride;
using Tyu.Scripts.Modules;
using UnityEngine;
using WSH._01.Scripts.SO;

namespace WSH._01.Scripts.SnailBride.Bachelor
{
    public class BachelorNormalAttack : MonoBehaviour
    {
        [SerializeField] private BachelorMovement _movement;
        [SerializeField] private BachelorHealth _health;
        [SerializeField] private BachelorAnimation _animation;

        [SerializeField] private float _damage;
        [field:SerializeField] public float range;
        [field:SerializeField] public float readyTime { get; private set; }
        [field:SerializeField] public float recoveryTime { get; private set; }

        [SerializeField] private LayerMask _whatIsPlayer;
        public event Action<Vector3, Vector2> AttackReleased;

        private Coroutine _attackRoutine;
        private Coroutine _recoveryRoutine;

        private void Awake()
        {
            _movement = transform.parent.GetComponentInChildren<BachelorMovement>();
            _health = transform.parent.GetComponentInChildren<BachelorHealth>();
            _animation = transform.parent.GetComponent<BachelorAnimation>();
        }

        private void OnEnable()
        {
            _health.OnDeath += Dead;
        }

        private void OnDisable()
        {
            _health.OnDeath -= Dead;
        }

        public void StartAttack()
        {
            _animation.PlayNormalAttack();
            _attackRoutine = StartCoroutine(AttackLogic());
        }
        
        IEnumerator AttackLogic()
        {
            _movement.StopMove();
            yield return new WaitForSeconds(readyTime);
            _attackRoutine = null;
            Attack();
        }

        public void Attack()
        {
            Collider2D target =
                Physics2D.OverlapCircle(transform.position, range, _whatIsPlayer);

            AttackReleased?.Invoke(transform.position, target != null
                ? (Vector2)(target.bounds.center - transform.position)
                : Vector2.zero);

            if (target != null)
            {
                if (target.TryGetComponent<HealthModule>(out HealthModule health))
                {
                    HealthModule.ApplyHit(health, _damage, transform);
                }
            }

            _recoveryRoutine = StartCoroutine(RecoveryLogic());
        }

        IEnumerator RecoveryLogic()
        {
            yield return new WaitForSeconds(recoveryTime);
            _recoveryRoutine = null;
            _movement.StartMove();
            _animation.SetMoving(true);
        }
    
        public void StopLogic()
        {
            if (_attackRoutine != null)
            {
                StopCoroutine(_attackRoutine);
                _attackRoutine = null;
            }

            if (_recoveryRoutine != null)
            {
                StopCoroutine(_recoveryRoutine);
                _recoveryRoutine = null;
            }
        }

        public void Dead()
        {
            _movement.StopMove();
        }
    
        public void GetStat(SnailBrideStatSO stat)
        {
            _damage = stat.Damage;
            range = stat.Range;
            readyTime = stat.ReadyTime;
            recoveryTime = stat.RecoveryTime;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, range);
        }
    }
}
