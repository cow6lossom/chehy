    using Tyu.Scripts.Modules;
    using UnityEngine;
    using WSH._01.Scripts.SO;

    namespace WSH._01.Scripts.SnailBride.Bachelor
{
    public class BachelorHealth : HealthModule
    {
        [SerializeField] private SnailBride _snailBride;
        
        [SerializeField] private bool _isDead;
        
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
