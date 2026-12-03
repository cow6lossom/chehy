    using System;
    using Tyu.Scripts.Modules;
    using UnityEngine;

    namespace WSH._01.Scripts.SnailBride.Bachelor
{
    public class BachelorHealth : HealthModule
    {
        [SerializeField] private SnailBride _snailBride;
        
        [SerializeField] private bool _isDead;

        private void Awake()
        {
            _snailBride = transform.parent.parent.GetComponentInParent<SnailBride>();

            MaxHp = 400;
        }

        public void Initialize(float hp)
        {
            MaxHp = hp;
        }

        public override void GetDamage(float damage)
        {
            base.GetDamage(damage);
        }

        void DieCall()
        {
            _isDead = true;
            
            _snailBride.DieCount();
        }
    }
}
