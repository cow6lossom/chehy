using System;
using System.ComponentModel;
using Tyu.Scripts.Modules;
using UnityEngine;

namespace WSH._01.Scripts.Tutorial
{
    public class Dummy : HealthModule
    {
        private void Awake()
        {
            MaxHp = 10;
            _currentHp = MaxHp;
        }

        public override void GetDamage(float damage)
        {
            damage = 0; // 죽으면 안되기 때문에
            base.GetDamage(damage);
        }
    }
}
