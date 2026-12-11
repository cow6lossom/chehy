using Tyu.Scripts.Modules;
using UnityEngine;

namespace WSH._01.Scripts.BootsLotusBoss
{
    public class BootsLotusHealth : HealthModule, IHealthHavable
    {
        [SerializeField] private BootsLotusAttack _attackCompo;
        [SerializeField] private bool _secondPage;

        private void Awake()
        {
            _attackCompo = transform.parent.GetComponentInChildren<BootsLotusAttack>();
            MaxHp = _attackCompo.List.MaxHealth;
            _currentHp = MaxHp;
        }

        private void OnEnable()
        {
            _secondPage = false;
        }

        public override void GetDamage(float damage)
        {
            if (_currentHp <= 0f) return;
            float value = _currentHp - damage;
            
            if (value > 0f && value <= MaxHp / 2 && !_secondPage)
            {
                _secondPage = true;
                transform.parent.GetComponentInChildren<BootsLotusAttack>().InitializeDataSet(true);
            }
            else if (value <= 0)
            {
                _attackCompo.RaiseDead();
            }
            
            base.GetDamage(damage);
            if (_currentHp <= 0f)
                transform.parent.gameObject.SetActive(false);
        }

        public void GetDamage(float damage, bool secondPage)
        {
            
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
