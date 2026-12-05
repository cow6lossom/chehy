
using Tyu.Modules;
using Tyu.Scripts.Results;
using Tyu.Scripts.SO;
using UnityEngine;

public class PlayerAttack : AttackModule
{
    [SerializeField] private AttackSettingSO _attackSettingSO;
    [SerializeField] private PassiveEffectController passiveEffectController;

    public void Attack()
    {
        Attack(false);
    }

    public void Attack(bool isSkill)
    {
        float damage = _attackSettingSO.Damage;
        float multiplier = passiveEffectController != null ? passiveEffectController.DamageDealtMultiplier : 1f;

        if (isSkill)
            TryAttack(_attackSettingSO, damage, multiplier, PassiveEvents.RaiseSkillHit);
        else
            TryAttack(_attackSettingSO, damage, multiplier, PassiveEvents.RaiseBasicAttackHit);
    }
}
