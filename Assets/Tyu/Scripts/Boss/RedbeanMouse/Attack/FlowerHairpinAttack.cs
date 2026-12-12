using System;
using System.Collections.Generic;
using PrimeTween;
using Tyu.Scripts;
using Tyu.Scripts.SO;
using UnityEngine;

public class FlowerHairpinAttack : MonoBehaviour
{
    [SerializeField] private List<BoxCollider2D> flowers;
    [SerializeField] private TweenAnimationComponent sequence;
    [SerializeField] private ContactFilter2D target;

    
    private AttackSettingSO _curSetting;
    private Collider2D[] _results;
    public event Action OnAttackEnd;

    public void Initialize(AttackSettingSO data)
    {
        _results = new Collider2D[20];
        _curSetting = data;
        StartAttackSequence();
    }

    private void StartAttackSequence() => sequence.animation.Trigger();
    
    public void Attack()
    {
        var targets = new HashSet<IDamageable>();
        foreach (var flower in flowers)
        {
            int cnt = flower.Overlap(target, _results);
            if (cnt <= 0) continue;
            for (int i = 0; i < cnt; i++)
            {
                if(_results[i].TryGetComponent(out IDamageable damageable))
                    targets.Add(damageable);
            }
        }
        foreach(var damageable in targets)
            Tyu.Scripts.Modules.HealthModule.ApplyHit(damageable, _curSetting.Damage, transform);
        OnAttackEnd?.Invoke();
    }

}