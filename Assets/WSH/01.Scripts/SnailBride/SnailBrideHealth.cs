using System;
using Tyu.Scripts.Modules;
using UnityEngine;

namespace WSH._01.Scripts.SnailBride
{
    public class SnailBrideHealth :  HealthModule, IHealthHavable
    {
        [SerializeField] private bool _secondPage;
        [SerializeField] private bool _protecting;

        public void EnterSecondPhase()
        {
            _secondPage = true;
        }

        public override void GetDamage(float damage)
        {
            if (_protecting)
                damage *= 0.7f;
            
            if (_currentHp <= 0f) return;
            if (!_secondPage)
                damage = Mathf.Clamp(damage, 0f, Mathf.Max(0f, _currentHp - 2501f));

            base.GetDamage(damage);
        }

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

        public void HealHp(float value)
        {
            _currentHp = Mathf.Clamp(_currentHp + value, 0, MaxHp);
        }

        public HealthModule GetHealthModule()
        {
            return this;
        }
    }
}
