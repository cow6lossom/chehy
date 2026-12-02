using System.Collections;
using Tyu.Scripts.Modules;
using UnityEngine;
using WSH._01.Scripts.SO;

namespace WSH._01.Scripts.SnailBride.Bachelor
{
    public class BachelorNormalAttack : MonoBehaviour
    {
        [SerializeField] private BachelorMovement _movement;
        [SerializeField] private Transform _attackTrm;
    
        [SerializeField] private float _damage;
        [SerializeField] private float _range;
        [field:SerializeField] public float _readyTime { get; private set; }
        [field:SerializeField] public float _recoveryTime { get; private set; }

        [SerializeField] private LayerMask _whatIsPlayer;

        private void Awake()
        {
            _movement = transform.parent.GetComponentInChildren<BachelorMovement>();
        }

        public void StartAttack()
        {
            StartCoroutine(AttackLogic());
        }
        
        IEnumerator AttackLogic()
        {
            _movement.StopMove();
            yield return new WaitForSeconds(_readyTime);
        }

        public void Attack()
        {
            Collider2D target = Physics2D.OverlapBox(_attackTrm.position, new Vector2(_range, _range),0,_whatIsPlayer);

            if (target.TryGetComponent<HealthModule>(out HealthModule health))
            {
                health.GetDamage(_damage);
            }

            StartCoroutine(RecoveryLogic());
        }

        IEnumerator RecoveryLogic()
        {
            yield return new WaitForSeconds(_recoveryTime);
            _movement.StartMove();
        }
    
        public void StopLogic()
        {
            StopCoroutine(AttackLogic());
            StopCoroutine(RecoveryLogic());
        }

        public void Dead()
        {
            StopLogic();
            _movement.StopMove();
        }
    
        public void GetStat(SnailBrideStatSO stat)
        {
            _damage = stat.Damage;
            _range = stat.Range;
            _readyTime = stat.ReadyTime;
            _recoveryTime = stat.RecoveryTime;
        }

        private void OnDrawGizmos()
        {
            if (_attackTrm == null)
                return;
            
            Gizmos.color = Color.red;
            Gizmos.DrawCube(_attackTrm.position, new Vector2(_range, _range));
        }
    }
}
