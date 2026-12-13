using Tyu.Scripts.Modules;
using UnityEngine;

namespace WSH._01.Scripts.SnailBride
{
    public class SnailBrideHealth :  HealthModule, IHealthHavable, Tyu.Scripts.IDamageable
    {
        [SerializeField] private bool _secondPage;
        [SerializeField] private bool _protecting;
        private float SecondPhaseThreshold => MaxHp * 0.5f;
        public bool HasReachedSecondPhaseThreshold => _currentHp <= SecondPhaseThreshold;

        public override void GetDamage(float damage)
        {
            if (_protecting)
                damage *= 0.3f;
            
            if (damage <= 0f || _currentHp <= 0f)
                return;

            if (!_secondPage)
                damage = Mathf.Min(damage, Mathf.Max(0f, _currentHp - SecondPhaseThreshold));

            if (damage <= 0f)
                return;

            base.GetDamage(damage);
        }

        public void BeginSecondPhase() => _secondPage = true;

        public void ProtectChange()
        {
            _protecting = !_protecting;
        }

        public void GetStat(float maxHp)
        {
            MaxHp = maxHp;
            _currentHp = MaxHp;
        }

        public float GetCurrentHp()
        {
            return _currentHp;
        }

        public float GetMaxHp()
        {
            return MaxHp;
        }

        public HealthModule GetHealthModule()
        {
            return this;
        }
    }
}
