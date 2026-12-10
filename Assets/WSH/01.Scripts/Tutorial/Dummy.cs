using System.Collections;
using Tyu.Scripts.Modules;
using UnityEngine;

namespace WSH._01.Scripts.Tutorial
{
    public class Dummy : HealthModule
    {
        private SpriteRenderer _spriteRenderer;
        
        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            
            MaxHp = 10;
            _currentHp = MaxHp;
        }
        
        private void OnEnable()
        {
            OnDamaged += OnColorChange;
        }

        private void OnDisable()
        {
            OnDamaged -= OnColorChange;
        }

        public override void GetDamage(float damage)
        {
            damage = 0; // 죽으면 안되기 때문에
            base.GetDamage(damage);
        }

        void OnColorChange()
        {
            StartCoroutine(ColorChange());
        }

        IEnumerator ColorChange()
        {
            _spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.15f);
            _spriteRenderer.color = Color.white;
        }
    }
}
