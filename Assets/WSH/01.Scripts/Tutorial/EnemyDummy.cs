using System;
using Tyu.Scripts.Modules;
using UnityEngine;

namespace WSH._01.Scripts.Tutorial
{
    public class EnemyDummy : MonoBehaviour
    {
        [SerializeField] private HealthModule _health;

        [SerializeField] private Transform _attackPos;
        
        [SerializeField] private float _hp;
        [SerializeField] private float _damage;
        [SerializeField] private float _speed;
        [SerializeField] private float _range;

        [SerializeField] private float _attackCoolTime;
        [SerializeField] private float _lastAttackTime;

        [SerializeField] private LayerMask _whatIsPlayer;
        
        private void Awake()
        {
            _health = GetComponent<HealthModule>();
        }

        private void Update()
        {
            if (_attackCoolTime + _lastAttackTime <= Time.time)
                return;

            Collider2D target = Physics2D.OverlapBox(_attackPos.position, new Vector2(_range, _range),0,_whatIsPlayer);
        }

        void TryAttack()
        {
            
        }

        public void Attack()
        {
            Collider2D target =
                Physics2D.OverlapBox(_attackPos.position, new Vector2(_range, _range), 0, _whatIsPlayer);

            if (target != null)
            {
                if (target.TryGetComponent(out HealthModule health))
                {
                    health.GetDamage(_damage);
                }
            }
        }
    }
}
