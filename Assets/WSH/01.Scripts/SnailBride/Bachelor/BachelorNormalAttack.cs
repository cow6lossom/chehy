using System.Collections;
using Tyu.Scripts.Modules;
using UnityEngine;
using WSH._01.Scripts.SO;

namespace WSH._01.Scripts.SnailBride.Bachelor
{
    public class BachelorNormalAttack : MonoBehaviour
    {
        [SerializeField] private BachelorMovement _movement;
        [SerializeField] private BachelorHealth _health;

        [SerializeField] private float _damage;
        [field:SerializeField] public float range;
        [field:SerializeField] public float readyTime { get; private set; }
        [field:SerializeField] public float recoveryTime { get; private set; }

        [SerializeField] private LayerMask _whatIsPlayer;

        private void Awake()
        {
            _movement = transform.parent.GetComponentInChildren<BachelorMovement>();
            _health = transform.parent.GetComponentInChildren<BachelorHealth>();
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
            StartCoroutine(AttackLogic());
        }
        
        IEnumerator AttackLogic()
        {
            _movement.StopMove();
            yield return new WaitForSeconds(readyTime);
            Attack();
        }

        public void Attack()
        {
            Collider2D target =
                Physics2D.OverlapCircle(transform.position, range, _whatIsPlayer);

            if (target != null)
            {
                if (target.TryGetComponent<HealthModule>(out HealthModule health))
                {
                    health.GetDamage(_damage);
                }
            }

            StartCoroutine(RecoveryLogic());
        }

        IEnumerator RecoveryLogic()
        {
            yield return new WaitForSeconds(recoveryTime);
            _movement.StartMove();
        }
    
        public void StopLogic()
        {
            StopCoroutine(AttackLogic());
            StopCoroutine(RecoveryLogic());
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
