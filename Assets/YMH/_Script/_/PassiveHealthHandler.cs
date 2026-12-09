
using System.Collections.Generic;
using UnityEngine;
using Tyu.Scripts.Modules;

public class PassiveHealthHandler : MonoBehaviour
{
    #region 기본 설정

    [SerializeField] private HealthModule healthModule;

    private readonly Dictionary<PassiveBase, float> parryHealCooldowns =
        new Dictionary<PassiveBase, float>();

    private bool HasCondition(PassiveBase passive, PassiveEffectData effect, ActivationConditions condition)
    {
        if (passive == null || passive.Data == null || effect == null)
            return false;

        return effect.GetActivationCondition(passive.Data.ActivationCondition) == condition;
    }

    #endregion

    #region 피격

    public void HandleBeingHit(IReadOnlyList<PassiveBase> passives, float damage)
    {
        if (passives == null)
            return;

        foreach (PassiveBase passive in passives)
        {
            if (passive == null || passive.Data == null || passive.Data.Effects == null)
                continue;

            foreach (PassiveEffectData effect in passive.Data.Effects)
            {
                if (!HasCondition(passive, effect, ActivationConditions.OnBeingHit))
                    continue;

                ApplyBeingHitEffect(passive, effect, damage);
            }
        }
    }

    private void ApplyBeingHitEffect(PassiveBase passive, PassiveEffectData effect, float damage)
    {
        switch (effect.EffectType)
        {
            // 피격 시 효과는 실제 효과별 처리 방식 확인 후 추가
        }
    }

    #endregion

    #region 체력 감소

    public void HandleHealthLost(IReadOnlyList<PassiveBase> passives, float amount, PassiveDurationHandler durationHandler)
    {
        if (passives == null || durationHandler == null)
            return;

        foreach (PassiveBase passive in passives)
        {
            if (passive == null || passive.Data == null || passive.Data.Effects == null)
                continue;

            foreach (PassiveEffectData effect in passive.Data.Effects)
            {
                if (!HasCondition(passive, effect, ActivationConditions.OnHealthLost))
                    continue;

                ApplyHealthLostEffect(passive, effect, amount, durationHandler);
            }
        }
    }

    private void ApplyHealthLostEffect(PassiveBase passive, PassiveEffectData effect, float amount, PassiveDurationHandler durationHandler)
    {
        switch (effect.EffectType)
        {
            case PassiveEffectType.DamageDealtIncrease:
                float increase = effect.GetValue(passive.Level) / 100f;
                durationHandler.ActivateDamageDealtIncrease(increase, effect.Duration);
                break;
        }
    }

    #endregion

    #region 패링 회복

    public void HandleParry(IReadOnlyList<PassiveBase> passives)
    {
        if (healthModule == null || passives == null)
            return;

        foreach (PassiveBase passive in passives)
        {
            if (passive == null || passive.Data == null || passive.Data.Effects == null)
                continue;

            foreach (PassiveEffectData effect in passive.Data.Effects)
            {
                if (!HasCondition(passive, effect, ActivationConditions.OnParry))
                    continue;

                ApplyParryEffect(passive, effect);
            }
        }
    }

    private void ApplyParryEffect(PassiveBase passive, PassiveEffectData effect)
    {
        if (healthModule == null || effect.EffectType != PassiveEffectType.Heal)
            return;

        if (parryHealCooldowns.TryGetValue(passive, out float nextAvailableTime))
        {
            if (Time.time < nextAvailableTime)
                return;
        }

        float healAmount = effect.GetValue(passive.Level);

        if (healAmount <= 0)
            return;

        healthModule.HealHp(healAmount);

        float cooldown = effect.Cooldown > 0 ? effect.Cooldown : 5f;
        parryHealCooldowns[passive] = Time.time + cooldown;
    }

    #endregion

    #region 촉발 - 체력 관련 효과

    public void HandleTriggeredHealthEffects(IReadOnlyList<PassiveBase> passives, PassiveBase triggerPassive, PassiveDurationHandler durationHandler)
    {
        if (passives == null)
            return;

        foreach (PassiveBase passive in passives)
        {
            if (passive == null || passive.Data == null || passive.Data.Effects == null || passive == triggerPassive)
                continue;

            foreach (PassiveEffectData effect in passive.Data.Effects)
            {
                if (effect == null)
                    continue;

                ApplyTriggeredHealthEffect(passive, effect, durationHandler);
            }
        }
    }

    private void ApplyTriggeredHealthEffect(PassiveBase passive, PassiveEffectData effect, PassiveDurationHandler durationHandler)
    {
        switch (effect.EffectType)
        {
            case PassiveEffectType.Heal:
                if (healthModule == null)
                    return;

                float healAmount = effect.GetValue(passive.Level);

                if (healAmount > 0)
                    healthModule.HealHp(healAmount);
                break;

            case PassiveEffectType.DamageDealtIncrease:
                if (durationHandler == null)
                    return;

                float increase = effect.GetValue(passive.Level) / 100f;
                durationHandler.ActivateDamageDealtIncrease(increase, effect.Duration);
                break;
        }
    }

    #endregion

    #region 기존 호출 호환

    public void HandleTriggerHealthPassives(IReadOnlyList<PassiveBase> passives, PassiveBase triggerPassive, float damage, PassiveDurationHandler durationHandler)
    {
        HandleTriggeredHealthEffects(passives, triggerPassive, durationHandler);
    }

    #endregion

    #region 패시브 해제

    public void RemovePassiveCooldown(PassiveBase passive)
    {
        if (passive == null)
            return;

        parryHealCooldowns.Remove(passive);
    }

    #endregion
}
        