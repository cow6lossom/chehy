
using System.Collections.Generic;
using Tyu.Scripts;
using Tyu.Scripts.Results;
using UnityEngine;

public class PassiveAttackHandler : MonoBehaviour
{
    #region 일반 공격 적중

    public void HandleBasicAttackHit(IReadOnlyList<PassiveBase> passives, IDamageable target)
    {
        if (target == null)
            return;

        foreach (PassiveBase passive in passives)
        {
            if (passive == null || passive.Data == null)
                continue;

            if (passive.Data.ActivationCondition != ActivationConditions.OnBasicAttackHit)
                continue;

            ApplyBasicAttackEffects(passive, target);
        }
    }

    private void ApplyBasicAttackEffects(PassiveBase passive, IDamageable target)
    {
        if (passive.Data.Effects == null)
            return;

        foreach (PassiveEffectData effect in passive.Data.Effects)
        {
            if (effect == null)
                continue;

            switch (effect.EffectType)
            {
                case PassiveEffectType.FixedDamage:
                    float damage = effect.GetValue(passive.Level);

                    if (damage > 0)
                        target.GetDamage(damage);
                    break;
            }
        }
    }

    #endregion

    #region 스킬 사용

    public void HandleSkillUsed(IReadOnlyList<PassiveBase> passives)
    {
        foreach (PassiveBase passive in passives)
        {
            if (passive == null || passive.Data == null)
                continue;

            if (passive.Data.ActivationCondition != ActivationConditions.OnSkillUsed)
                continue;

            ApplySkillUsedEffects(passive);
        }
    }

    private void ApplySkillUsedEffects(PassiveBase passive)
    {
        if (passive.Data.Effects == null)
            return;

        foreach (PassiveEffectData effect in passive.Data.Effects)
        {
            if (effect == null)
                continue;

            switch (effect.EffectType)
            {
                // 스킬 사용 시 발동하는 효과를 여기에 추가
            }
        }
    }

    #endregion

    #region 스킬 적중

    public void HandleSkillHit(IReadOnlyList<PassiveBase> passives, IDamageable target)
    {
        if (target == null)
            return;

        foreach (PassiveBase passive in passives)
        {
            if (passive == null || passive.Data == null)
                continue;

            if (passive.Data.ActivationCondition != ActivationConditions.OnSkillHit)
                continue;

            ApplySkillHitEffects(passive, target);
        }
    }

    private void ApplySkillHitEffects(PassiveBase passive, IDamageable target)
    {
        if (passive.Data.Effects == null)
            return;

        foreach (PassiveEffectData effect in passive.Data.Effects)
        {
            if (effect == null)
                continue;

            switch (effect.EffectType)
            {
                case PassiveEffectType.FixedDamage:
                    float damage = effect.GetValue(passive.Level);

                    if (damage > 0)
                        target.GetDamage(damage);
                    break;
            }
        }
    }

    #endregion
}
