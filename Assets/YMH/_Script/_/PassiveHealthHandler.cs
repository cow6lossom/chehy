using System.Collections.Generic;
using UnityEngine;
using Tyu.Scripts.Modules;

public class PassiveHealthHandler : MonoBehaviour
{
    #region 기본 설정

    [SerializeField] private HealthModule healthModule;

    private readonly Dictionary<PassiveBase, float> parryHealCooldowns = new Dictionary<PassiveBase, float>();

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
            if (passive == null || passive.Data == null)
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
            if (!HasCondition(passive, effect, ActivationConditions.OnBeingHit))
                continue;

            switch (effect.EffectType)
            {
                // 피격 시 발동하는 효과는 효과 종류와 실제 피해 처리 위치를 확인한 뒤 추가
            }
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
            if (passive == null || passive.Data == null)
                continue;

            ApplyHealthLostEffects(passive, amount, durationHandler);
        }
    }

    private void ApplyHealthLostEffects(PassiveBase passive, float amount, PassiveDurationHandler durationHandler)
    {
        if (passive.Data.Effects == null || durationHandler == null)
            return;

        foreach (PassiveEffectData effect in passive.Data.Effects)
        {
            if (!HasCondition(passive, effect, ActivationConditions.OnHealthLost))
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

    #region 패링 회복 - 양생

    public void HandleParry(IReadOnlyList<PassiveBase> passives)
    {
        if (healthModule == null || passives == null)
            return;

        foreach (PassiveBase passive in passives)
        {
            if (passive == null || passive.Data == null)
                continue;

            ApplyParryEffects(passive);
        }
    }

    private void ApplyParryEffects(PassiveBase passive)
    {
        if (passive.Data.Effects == null || healthModule == null)
            return;

        foreach (PassiveEffectData effect in passive.Data.Effects)
        {
            if (!HasCondition(passive, effect, ActivationConditions.OnParry))
                continue;

            if (effect.EffectType != PassiveEffectType.Heal)
                continue;

            if (parryHealCooldowns.TryGetValue(passive, out float nextAvailableTime))
            {
                if (Time.time < nextAvailableTime)
                    continue;
            }

            float healAmount = effect.GetValue(passive.Level);

            if (healAmount <= 0)
                continue;

            healthModule.HealHp(healAmount);

            float cooldown = effect.Cooldown > 0 ? effect.Cooldown : 5f;
            parryHealCooldowns[passive] = Time.time + cooldown;
        }
    }

    #endregion

    #region 촉발 - 체력 관련 패시브

    public void HandleTriggerHealthPassives(IReadOnlyList<PassiveBase> passives, PassiveBase triggerPassive, float damage, PassiveDurationHandler durationHandler)
    {
        if (passives == null)
            return;

        foreach (PassiveBase passive in passives)
        {
            if (passive == null || passive.Data == null || passive == triggerPassive)
                continue;

            if (passive.Data.Effects == null)
                continue;

            foreach (PassiveEffectData effect in passive.Data.Effects)
            {
                if (effect == null)
                    continue;

                switch (effect.GetActivationCondition(passive.Data.ActivationCondition))
                {
                    case ActivationConditions.OnBeingHit:
                        ApplyTriggeredBeingHitEffect(passive, effect, damage);
                        break;

                    case ActivationConditions.OnHealthLost:
                        ApplyTriggeredHealthLostEffect(passive, effect, damage, durationHandler);
                        break;

                    case ActivationConditions.OnParry:
                        ApplyTriggeredParryEffect(passive, effect);
                        break;
                }
            }
        }
    }

    private void ApplyTriggeredBeingHitEffect(PassiveBase passive, PassiveEffectData effect, float damage)
    {
        if (effect.EffectType != PassiveEffectType.Heal)
            return;

        // 피격 조건의 회복 효과가 확정되면 이곳에 처리 추가
    }

    private void ApplyTriggeredHealthLostEffect(PassiveBase passive, PassiveEffectData effect, float amount, PassiveDurationHandler durationHandler)
    {
        if (durationHandler == null)
            return;

        if (effect.EffectType != PassiveEffectType.DamageDealtIncrease)
            return;

        float increase = effect.GetValue(passive.Level) / 100f;
        durationHandler.ActivateDamageDealtIncrease(increase, effect.Duration);
    }

    private void ApplyTriggeredParryEffect(PassiveBase passive, PassiveEffectData effect)
    {
        if (healthModule == null || effect.EffectType != PassiveEffectType.Heal)
            return;

        ApplyParryEffects(passive);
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
