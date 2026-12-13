    using System;
    using Tyu.Scripts.Modules;
    using UnityEngine;

    namespace WSH._01.Scripts.SnailBride.Bachelor
{
    public class BachelorHealth : HealthModule, Tyu.Scripts.IDamageable
    {
        [SerializeField] private SnailBride _snailBride;

        [SerializeField] private BachelorMovement _movement;
        
        [SerializeField] private bool _isDead;
        [SerializeField, Min(1f)] private float startingHealth = 175f;

        private void Awake()
        {
            _snailBride = transform.parent.parent.GetComponentInParent<SnailBride>();
            _movement = transform.parent.GetComponentInChildren<BachelorMovement>();

            Initialize(startingHealth);
        }

        public override void GetDamage(float damage)
        {
            if (damage > 0f && !_isDead)
                base.GetDamage(damage);
        }

        private void OnEnable()
        {
            OnDeath += DieCall;
        }

        private void OnDisable()
        {
            OnDeath -= DieCall;
        }

        public void Initialize(float hp)
        {
            MaxHp = hp;
            
            _currentHp = MaxHp;
        }

        public override void GetDamage(float damage)
        {
            if (!_isDead)
                base.GetDamage(damage);
        }

        private void OnDisable()
        {
            OnDeath -= DieCall;
        }

        void DieCall()
        {
            _isDead = true;
            _movement.StopMove();
            
            _snailBride.DieCount();
        }
    }
}
