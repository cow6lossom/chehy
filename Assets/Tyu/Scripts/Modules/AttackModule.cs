
using System;
using Tyu.Scripts;
using Tyu.Scripts.Results;
using Tyu.Scripts.SO;
using UnityEngine;

namespace Tyu.Modules
{
    public class AttackModule : MonoBehaviour
    {
        [SerializeField] private int maxBuffer;
        [SerializeField] private ContactFilter2D target;
        [SerializeField] private bool isPlayer;
        private Collider2D[] _resultArray;

        protected virtual void Awake()
        {
            _resultArray = new Collider2D[maxBuffer];
        }

        public virtual void TryAttack(AttackSettingSO data)
        {
            TryAttack(data, data.Damage, 1f, null);
        }

        public virtual void TryAttack(AttackSettingSO data, float damage)
        {
            TryAttack(data, damage, 1f, null);
        }

        public virtual void TryAttack(AttackSettingSO data, float damage, float damageMultiplier)
        {
            TryAttack(data, damage, damageMultiplier, null);
        }

        public virtual void TryAttack(AttackSettingSO data, float damage, float damageMultiplier, Action<IDamageable> onHit)
        {
            var isRight = transform.right.x > 0 || isPlayer;
            Vector2 pos = (Vector2)transform.position + (data.Pos * new Vector2(isRight ? 1 : -1, 1));

            if (isPlayer)
                pos = (Vector2)transform.position + (Vector2)(transform.rotation * data.Pos);

            int cnt = Physics2D.OverlapBox(pos, data.Size, transform.rotation.eulerAngles.z, target, _resultArray);

            if (cnt < 1)
                return;

            for (int i = 0; i < cnt; i++)
            {
                var hitCollider = _resultArray[i];

                if (hitCollider == null || hitCollider.transform.root == transform.root)
                    continue;

                if (hitCollider.TryGetComponent<IDamageable>(out var compo))
                {
                    Tyu.Scripts.Modules.HealthModule.ApplyHit(compo, damage * damageMultiplier, transform);
                    onHit?.Invoke(compo);
                }
            }
        }
    }
}
