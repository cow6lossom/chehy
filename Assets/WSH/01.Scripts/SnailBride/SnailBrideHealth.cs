using Tyu.Scripts;
using Tyu.Scripts.Modules;
using Tyu.Scripts.SO;
using UnityEngine;

namespace WSH._01.Scripts.SnailBride
{
    public class SnailBrideHealth :  HealthModule, IHealthHavable
    {
        [SerializeField] private bool _secondPage;

        public override void GetDamage(float damage)
        {
            base.GetDamage(ClampGetDamage(damage));
        }

        float ClampGetDamage(float damage)
        {
            _currentHp -= damage;
            
            if (!_secondPage) // 2페이지가 아닐 때
                return _currentHp = Mathf.Clamp(_currentHp, 2501, MaxHp);
            return _currentHp = Mathf.Clamp(_currentHp, 0, MaxHp);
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
