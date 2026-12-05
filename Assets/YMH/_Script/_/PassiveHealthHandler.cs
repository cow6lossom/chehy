
using System.Collections.Generic;
using UnityEngine;

public class PassiveHealthHandler : MonoBehaviour
{
    #region 피격

    public void HandleBeingHit(IReadOnlyList<PassiveBase> passives, float damage)
    {
        foreach (PassiveBase passive in passives)
        {
            if (passive == null || passive.Data == null)
                continue;

            if (passive.Data.ActivationCondition != ActivationConditions.OnBeingHit)
                continue;

            ApplyBeingHitEffects(passive, damage);
        }
    }

    private void ApplyBeingHitEffects(PassiveBase passive, float damage)
    {
        if (passive.Data.Effects == null)
            return;

        foreach (PassiveEffectData effect in passive.Data.Effects)
        {
            if (effect == null)
                continue;

            switch (effect.EffectType)
            {
                // 피격 시 발동하는 효과를 여기에 추가
            }
        }
    }

    #endregion

    #region 체력 감소

    public void HandleHealthLost(IReadOnlyList<PassiveBase> passives, float amount, PassiveDurationHandler durationHandler)
    {
        foreach (PassiveBase passive in passives)
        {
            if (passive == null || passive.Data == null)
                continue;

            if (passive.Data.ActivationCondition != ActivationConditions.OnHealthLost)
                continue;

            ApplyHealthLostEffects(passive, amount, durationHandler);
        }
    }

    private void ApplyHealthLostEffects(PassiveBase passive, float amount, PassiveDurationHandler durationHandler)
    {
        if (passive.Data.Effects == null)
            return;

        foreach (PassiveEffectData effect in passive.Data.Effects)
        {
            if (effect == null)
                continue;

            switch (effect.EffectType)
            {
                case PassiveEffectType.DamageDealtIncrease:
                    float increase = effect.GetValue(passive.Level) / 100f;

                    durationHandler.ActivateDamageDealtIncrease(increase, effect.Duration);
                    break;
            }
        }
    }

    #endregion
}
