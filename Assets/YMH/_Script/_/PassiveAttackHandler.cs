using System;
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

    public event Action<PassiveBase, IDamageable> OnTriggerAllPassivesRequested;

    #endregion

    #region 생명주기

    private void Update()
    {
        List<PassiveBase> invalidPassives = new List<PassiveBase>();

        foreach (KeyValuePair<PassiveBase, float> pair in growingFixedDamages)
        {
            PassiveBase passive = pair.Key;

            if (passive == null || passive.Data == null)
            {
                invalidPassives.Add(passive);
                continue;
            }

            if (passive.Data.Effects == null)
                continue;

            foreach (PassiveEffectData effect in passive.Data.Effects)
            {
                if (effect == null || effect.EffectType != PassiveEffectType.FixedDamage)
                    continue;

                float maxDamage = effect.GetValue(passive.Level);

                if (maxDamage <= 0)
                    continue;

                float currentDamage = growingFixedDamages[passive];
                currentDamage += effect.BaseValue * Time.deltaTime;

                growingFixedDamages[passive] = Mathf.Min(currentDamage, maxDamage);
            }
        }

        foreach (PassiveBase passive in invalidPassives)
            growingFixedDamages.Remove(passive);
    }

    public void RegisterPassive(PassiveBase passive)
    {
        if (passive == null || passive.Data == null)
            return;

        if (passive.Data.Id == 22 && !growingFixedDamages.ContainsKey(passive))
            growingFixedDamages.Add(passive, 0f);
    }

    #endregion

    #region 조건 확인

    private bool HasCondition(PassiveBase passive, PassiveEffectData effect, ActivationConditions condition)
    {
        if (passive == null || passive.Data == null || effect == null)
            return false;

        return effect.GetActivationCondition(passive.Data.ActivationCondition) == condition;
    }

    #endregion

    #region 추가 공격

    private void RequestExtraAttack(PassiveBase passive, PassiveEffectData effect, IDamageable target)
    {
        if (passive == null || effect == null || target == null)
            return;

        float damageRatio = effect.GetValue(passive.Level) / 100f;

        if (damageRatio <= 0)
            return;

        PassiveEvents.RaiseExtraAttackRequested(passive, target, damageRatio, effect.Range);
    }

    #endregion

    #region 기본 공격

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
                    ApplyGrowingFixedDamage(passive, target);
                else
                {
                    float damage = effect.GetValue(passive.Level);

                    if (damage > 0)
                        target.GetDamage(damage);
                }
                break;

            case PassiveEffectType.ExtraAttack:
                RequestExtraAttack(passive, effect, target);
                break;
        }
    }

    private void ApplyGrowingFixedDamage(PassiveBase passive, IDamageable target)
    {
        if (!growingFixedDamages.TryGetValue(passive, out float damage))
            return;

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
                float reduction = effect.GetValue(passive.Level);

                if (reduction > 0)
                    PassiveEvents.RaiseSkillCooldownReductionRequested(reduction);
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
                RequestExtraAttack(passive, effect, target);
                break;
        }
    }

    #endregion

    #region 패링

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

                ApplyParryEffect(passive, effect, target);
            }
        }
    }

    private void ApplyParryEffect(PassiveBase passive, PassiveEffectData effect, IDamageable target)
    {
        switch (effect.EffectType)
        {
            case PassiveEffectType.TargetDamageTakenIncrease:
                if (target == null)
                    return;

                float increase = effect.GetValue(passive.Level) / 100f;
                AddTargetDamageIncrease(passive, target, increase, effect.Duration);
                break;

            case PassiveEffectType.FixedDamage:
                if (target != null)
                    ApplyResponseDamage(passive, effect, target);
                break;

            case PassiveEffectType.TriggerAllPassives:
                if (CanTrigger(passive, effect))
                    OnTriggerAllPassivesRequested?.Invoke(passive, target);
                break;
        }
    }

    private void ApplyResponseDamage(PassiveBase passive, PassiveEffectData effect, IDamageable target)
    {
        if (!parryCounts.TryGetValue(passive, out int count))
            count = 0;

        count++;
        parryCounts[passive] = count;

        float damage;

        if (effect.BaseValue > 0)
            damage = effect.BaseValue + (count - 1) * effect.GetValue(passive.Level);
        else
            damage = effect.GetValue(passive.Level);

        if (damage > 0)
            target.GetDamage(damage);
    }

    public void HandleParryFailed()
    {
        parryCounts.Clear();
    }

    #endregion

    #region 대상 받는 피해 증가

    private void AddTargetDamageIncrease(PassiveBase passive, IDamageable target, float increase, float duration)
    {
        if (duration <= 0)
            return;

        if (!targetEffects.TryGetValue(target, out Dictionary<PassiveBase, TargetDamageEffect> effects))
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
        if (target == null || !targetEffects.TryGetValue(target, out Dictionary<PassiveBase, TargetDamageEffect> effects))
            return 1f;

        float increase = 0f;
        List<PassiveBase> expired = new List<PassiveBase>();

        foreach (KeyValuePair<PassiveBase, TargetDamageEffect> pair in effects)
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

    #region 촉발 - 공격 관련 효과

    public void HandleTriggeredAttackEffects(IReadOnlyList<PassiveBase> passives, PassiveBase triggerPassive, IDamageable target)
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

                ApplyTriggeredAttackEffect(passive, effect, target);
            }
        }
    }

    private void ApplyTriggeredAttackEffect(PassiveBase passive, PassiveEffectData effect, IDamageable target)
    {
        switch (effect.EffectType)
        {
            case PassiveEffectType.FixedDamage:
                if (target == null)
                    return;

                if (passive.Data.Id == 22)
                    ApplyGrowingFixedDamage(passive, target);
                else
                {
                    float damage = effect.GetValue(passive.Level);

                    if (damage > 0)
                        target.GetDamage(damage);
                }
                break;

            case PassiveEffectType.TargetDamageTakenIncrease:
                if (target == null)
                    return;

                float increase = effect.GetValue(passive.Level) / 100f;
                AddTargetDamageIncrease(passive, target, increase, effect.Duration);
                break;

            case PassiveEffectType.ExtraAttack:
                RequestExtraAttack(passive, effect, target);
                break;

            case PassiveEffectType.TriggerAllPassives:
                // 촉발의 연쇄 발동 방지
                break;
        }
    }

    #endregion

    #region 피격 및 초기화

    public void HandleBeingHit()
    {
        List<PassiveBase> passives = new List<PassiveBase>(growingFixedDamages.Keys);

        foreach (PassiveBase passive in passives)
            growingFixedDamages[passive] = 0f;
    }

    public void RemovePassive(PassiveBase passive)
    {
        if (passive == null)
            return;

        parryCounts.Remove(passive);
        triggerCooldowns.Remove(passive);
        growingFixedDamages.Remove(passive);

        List<IDamageable> emptyTargets = new List<IDamageable>();

        foreach (KeyValuePair<IDamageable, Dictionary<PassiveBase, TargetDamageEffect>> pair in targetEffects)
        {
            pair.Value.Remove(passive);

            if (pair.Value.Count == 0)
                emptyTargets.Add(pair.Key);
        }

        foreach (IDamageable target in emptyTargets)
            targetEffects.Remove(target);
    }

    #endregion

    #region 촉발 쿨타임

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

    #endregion
}
