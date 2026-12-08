using System.Collections.Generic;
using Tyu.Scripts;
using Tyu.Scripts.Modules.Item;
using UnityEngine;

public class MarinatedItem : AbstractItem
{
    [SerializeField] private float radius = 4f;
    [SerializeField] private float damage = 100f;
    [SerializeField] private LayerMask enemyLayer;

    public override bool UseItem()
    {
        if (Owner == null)
            return false;

        Collider2D[] colliders = Physics2D.OverlapCircleAll(
            Owner.transform.position,
            radius,
            enemyLayer);

        HashSet<IDamageable> damagedTargets = new();

        foreach (Collider2D targetCollider in colliders)
        {
            IDamageable target =
                targetCollider.GetComponentInParent<IDamageable>();

            if (target == null || ReferenceEquals(target, Owner))
                continue;

            if (!damagedTargets.Add(target))
                continue;

            target.GetDamage(damage);
        }

        return true;
    }
}
