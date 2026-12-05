
using System.Collections.Generic;
using Tyu.Scripts;
using UnityEngine;

public class PassiveAttackHandler : MonoBehaviour
{
    #region 내부 데이터

    private class TargetDamageEffect
    {
        public float Increase;
        public float EndTime;
    }

    private readonly Dictionary<IDamageable, Dictionary<PassiveBase, TargetDamageEffect>> targetEffects = new Dictionary<IDamageable, Dictionary<PassiveBase, TargetDamageEffect>>();
    private readonly Dictionary<PassiveBase, int> parryCounts = new Dictionary<PassiveBase, int>();
    private readonly Dictionary<PassiveBase, float> triggerCooldowns = new Dictionary<PassiveBase, float>();
    private readonly Dictionary<PassiveBase, float> growingFixedDamages = new Dictionary<PassiveBase, float>();

    #endregion

    #region 시간에 따른 피해 증가

    private void Update()
    {
        foreach (PassiveBase passive in growingFixedDamages.Keys)
        {
            if (passive == null || passive.Data == null || passive.Data.Effects == null)
                continue;

            foreach (PassiveEffectData effect in passive.Data.Effects)
            {
                if (effect == null || effect.EffectType != PassiveEffectType.FixedDamage)
                    continue;

                if (passive.Data.Id != 22)
                    continue;

                float currentDamage = growingFixedDamages[passive];
                float maxDamage = effect.GetValue(passive.Level);

                if (maxDamage <= 0)
                    continue;

                currentDamage += effect.BaseValue * Time.deltaTime;
                growingFixedDamages[passive] = Mathf.Min(currentDamage, maxDamage);
            }
        }
    }

    #endregion

    #region 발동 조건 확인

    private bool HasCondition(PassiveBase passive, PassiveEffectData effect, ActivationConditions condition)
    {
        if (passive == null || passive.Data == null || effect == null)
            return false;

        return effect.GetActivationCondition(passive.Data.ActivationCondition) == condition;
    }

    #endregion

    #region 일반 공격 적중

    public void HandleBasicAttackHit(IReadOnlyList<PassiveBase> passives, IDamageable target)
    {
        if (target == null || passives == null)
            return;

        foreach (PassiveBase passive in passives)
        {
            if (passive == null || passive.Data == null || passive.Data.Effects == null)
                continue;

            foreach (PassiveEffectData effect in passive.Data.Effects)
            {
                if (!HasCondition(passive, effect, ActivationConditions.OnBasicAttackHit))
                    continue;

                ApplyBasicAttackEffect(passive, effect, target);
            }
        }
    }

    private void ApplyBasicAttackEffect(PassiveBase passive, PassiveEffectData effect, IDamageable target)
    {
        switch (effect.EffectType)
        {
            case PassiveEffectType.FixedDamage:
                if (passive.Data.Id == 22)
                {
                    ApplyGrowingFixedDamage(passive, target);
                    break;
                }

                float damage = effect.GetValue(passive.Level);

                if (damage > 0)
                    target.GetDamage(damage);
                break;

            case PassiveEffectType.ExtraAttack:
                ApplyExtraAttackDamage(passive, effect, target);
                break;
        }
    }

    private void ApplyGrowingFixedDamage(PassiveBase passive, IDamageable target)
    {
        if (!growingFixedDamages.TryGetValue(passive, out float damage))
        {
            damage = 0f;
            growingFixedDamages.Add(passive, damage);
        }

        if (damage > 0)
            target.GetDamage(damage);
    }

    private void ApplyExtraAttackDamage(PassiveBase passive, PassiveEffectData effect, IDamageable target)
    {
        float damage = effect.GetValue(passive.Level) / 100f;

        if (damage > 0)
            target.GetDamage(damage);
    }

    #endregion

    #region 스킬 사용

    public void HandleSkillUsed(IReadOnlyList<PassiveBase> passives)
    {
        if (passives == null)
            return;

        foreach (PassiveBase passive in passives)
        {
            if (passive == null || passive.Data == null || passive.Data.Effects == null)
                continue;

            foreach (PassiveEffectData effect in passive.Data.Effects)
            {
                if (!HasCondition(passive, effect, ActivationConditions.OnSkillUsed))
                    continue;

                ApplySkillUsedEffect(passive, effect);
            }
        }
    }

    private void ApplySkillUsedEffect(PassiveBase passive, PassiveEffectData effect)
    {
        switch (effect.EffectType)
        {
            case PassiveEffectType.SkillCooldownReduction:
                break;

            case PassiveEffectType.TriggerAllPassives:
                break;
        }
    }

    #endregion

    #region 스킬 적중

    public void HandleSkillHit(IReadOnlyList<PassiveBase> passives, IDamageable target)
    {
        if (target == null || passives == null)
            return;

        foreach (PassiveBase passive in passives)
        {
            if (passive == null || passive.Data == null || passive.Data.Effects == null)
                continue;

            foreach (PassiveEffectData effect in passive.Data.Effects)
            {
                if (!HasCondition(passive, effect, ActivationConditions.OnSkillHit))
                    continue;

                ApplySkillHitEffect(passive, effect, target);
            }
        }
    }

    private void ApplySkillHitEffect(PassiveBase passive, PassiveEffectData effect, IDamageable target)
    {
        switch (effect.EffectType)
        {
            case PassiveEffectType.FixedDamage:
                float damage = effect.GetValue(passive.Level);

                if (damage > 0)
                    target.GetDamage(damage);
                break;

            case PassiveEffectType.ExtraAttack:
                ApplyExtraAttackDamage(passive, effect, target);
                break;
        }
    }

    #endregion

    #region 패링 성공

    public void HandleParry(IReadOnlyList<PassiveBase> passives, IDamageable target)
    {
        if (passives == null)
            return;

        foreach (PassiveBase passive in passives)
        {
            if (passive == null || passive.Data == null || passive.Data.Effects == null)
                continue;

            foreach (PassiveEffectData effect in passive.Data.Effects)
            {
                if (!HasCondition(passive, effect, ActivationConditions.OnParry))
                    continue;

                ApplyParryEffect(passive, effect, target, passives);
            }
        }
    }

    private void ApplyParryEffect(PassiveBase passive, PassiveEffectData effect, IDamageable target, IReadOnlyList<PassiveBase> passives)
    {
        switch (effect.EffectType)
        {
            case PassiveEffectType.TargetDamageTakenIncrease:
                if (target != null)
                {
                    float increase = effect.GetValue(passive.Level) / 100f;
                    AddTargetDamageIncrease(passive, target, increase, effect.Duration);
                }
                break;

            case PassiveEffectType.FixedDamage:
                if (target != null)
                    ApplyResponseDamage(passive, effect, target);
                break;

            case PassiveEffectType.TriggerAllPassives:
                if (CanTrigger(passive, effect))
                    HandleTriggerAllPassives(passives, passive, target);
                break;
        }
    }

    #endregion

    #region 적이 받는 피해 증가

    private void AddTargetDamageIncrease(PassiveBase passive, IDamageable target, float increase, float duration)
    {
        if (duration <= 0)
            return;

        if (!targetEffects.TryGetValue(target, out var effects))
        {
            effects = new Dictionary<PassiveBase, TargetDamageEffect>();
            targetEffects.Add(target, effects);
        }

        effects[passive] = new TargetDamageEffect
        {
            Increase = increase,
            EndTime = Time.time + duration
        };
    }

    public float CalculateDamageTakenMultiplier(IDamageable target, float damage)
    {
        if (target == null || !targetEffects.TryGetValue(target, out var effects))
            return 1f;

        float increase = 0f;
        List<PassiveBase> expired = new List<PassiveBase>();

        foreach (var pair in effects)
        {
            if (Time.time >= pair.Value.EndTime)
            {
                expired.Add(pair.Key);
                continue;
            }

            increase += pair.Value.Increase;
        }

        foreach (PassiveBase passive in expired)
            effects.Remove(passive);

        if (effects.Count == 0)
            targetEffects.Remove(target);

        return 1f + increase;
    }

    #endregion

    #region 응수 - 연속 패링 고정 피해

    private void ApplyResponseDamage(PassiveBase passive, PassiveEffectData effect, IDamageable target)
    {
        if (!parryCounts.TryGetValue(passive, out int count))
            count = 0;

        count++;
        parryCounts[passive] = count;

        float baseDamage = effect.BaseValue > 0 ? effect.BaseValue : 15f;
        float increase = effect.GetValue(passive.Level);
        float damage = baseDamage + (count - 1) * increase;

        target.GetDamage(damage);
    }

    public void ResetParryCounts()
    {
        parryCounts.Clear();
    }

    #endregion

    #region 촉발 - 장착 패시브 발동

    private bool CanTrigger(PassiveBase passive, PassiveEffectData effect)
    {
        if (triggerCooldowns.TryGetValue(passive, out float nextTime) && Time.time < nextTime)
            return false;

        float cooldown = effect.Cooldown > 0 ? effect.Cooldown : effect.GetValue(passive.Level);

        if (cooldown <= 0)
            return false;

        triggerCooldowns[passive] = Time.time + cooldown;
        return true;
    }

    public void HandleTriggerAllPassives(IReadOnlyList<PassiveBase> passives, PassiveBase triggerPassive, IDamageable target)
    {
        if (passives == null || triggerPassive == null)
            return;

        foreach (PassiveBase passive in passives)
        {
            if (passive == null || passive.Data == null || passive.Data.Effects == null || passive == triggerPassive)
                continue;

            foreach (PassiveEffectData effect in passive.Data.Effects)
            {
                if (effect == null)
                    continue;

                ApplyTriggeredAttackEffect(passive, effect, target);
            }
        }
    }

    private void ApplyTriggeredAttackEffect(PassiveBase passive, PassiveEffectData effect, IDamageable target)
    {
        switch (effect.EffectType)
        {
            case PassiveEffectType.FixedDamage:
                if (target != null && effect.GetValue(passive.Level) > 0)
                    target.GetDamage(effect.GetValue(passive.Level));
                break;

            case PassiveEffectType.TargetDamageTakenIncrease:
                if (target != null)
                {
                    float increase = effect.GetValue(passive.Level) / 100f;
                    AddTargetDamageIncrease(passive, target, increase, effect.Duration);
                }
                break;
        }
    }

    #endregion

    #region 피격 및 패링 실패

    public void HandleBeingHit()
    {
        growingFixedDamages.Clear();
    }

    public void HandleParryFailed()
    {
        ResetParryCounts();
    }

    #endregion

    #region 패시브 해제

    public void RemovePassive(PassiveBase passive)
    {
        if (passive == null)
            return;

        parryCounts.Remove(passive);
        triggerCooldowns.Remove(passive);
        growingFixedDamages.Remove(passive);

        foreach (var pair in targetEffects)
            pair.Value.Remove(passive);
    }

    #endregion
}
