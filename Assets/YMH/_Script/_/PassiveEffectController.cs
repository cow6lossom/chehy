
using System.Collections.Generic;
using Tyu.Scripts;
using UnityEngine;

[RequireComponent(typeof(PassiveAttackHandler))]
[RequireComponent(typeof(PassiveHealthHandler))]
[RequireComponent(typeof(PassiveDurationHandler))]
[RequireComponent(typeof(PassiveCoinHandler))]
public class PassiveEffectController : MonoBehaviour
{
    #region 기본 설정

    [SerializeField] private PassiveManager passiveManager;

    private readonly List<PassiveBase> activePassives = new List<PassiveBase>();

    private PassiveAttackHandler attackHandler;
    private PassiveHealthHandler healthHandler;
    private PassiveDurationHandler durationHandler;
    private PassiveCoinHandler coinHandler;

    public IReadOnlyList<PassiveBase> ActivePassives => activePassives;

    public float DamageDealtMultiplier => durationHandler.DamageDealtMultiplier;
    public float AttackDamageMultiplier => durationHandler.AttackDamageMultiplier;
    public float BasicAttackDamageMultiplier => durationHandler.BasicAttackDamageMultiplier;
    public float SkillDamageMultiplier => durationHandler.SkillDamageMultiplier;

    #endregion

    #region 생명주기

    private void Awake()
    {
        attackHandler = GetComponent<PassiveAttackHandler>();
        healthHandler = GetComponent<PassiveHealthHandler>();
        durationHandler = GetComponent<PassiveDurationHandler>();
        coinHandler = GetComponent<PassiveCoinHandler>();
    }

    private void OnEnable()
    {
        attackHandler.OnTriggerAllPassivesRequested += HandleTriggerAllPassivesRequested;

        PassiveEvents.OnPassiveEquipped += RegisterPassive;
        PassiveEvents.OnPassiveUnequipped += UnregisterPassive;
        PassiveEvents.OnCalculateAttackMultiplier += CalculateAttackMultiplier;
        PassiveEvents.OnCalculateDamageTakenMultiplier += CalculateDamageTakenMultiplier;

        PassiveEvents.OnBasicAttackHit += HandleBasicAttackHit;
        PassiveEvents.OnSkillUsed += HandleSkillUsed;
        PassiveEvents.OnSkillHit += HandleSkillHit;
        PassiveEvents.OnBeingHit += HandleBeingHit;
        PassiveEvents.OnHealthLost += HandleHealthLost;

        PassiveEvents.OnParryTarget += HandleParryTarget;
        PassiveEvents.OnParryFailed += HandleParryFailed;

        SyncEquippedPassives();
    }

    private void OnDisable()
    {
        if (attackHandler != null)
            attackHandler.OnTriggerAllPassivesRequested -= HandleTriggerAllPassivesRequested;

        PassiveEvents.OnPassiveEquipped -= RegisterPassive;
        PassiveEvents.OnPassiveUnequipped -= UnregisterPassive;
        PassiveEvents.OnCalculateAttackMultiplier -= CalculateAttackMultiplier;
        PassiveEvents.OnCalculateDamageTakenMultiplier -= CalculateDamageTakenMultiplier;

        PassiveEvents.OnBasicAttackHit -= HandleBasicAttackHit;
        PassiveEvents.OnSkillUsed -= HandleSkillUsed;
        PassiveEvents.OnSkillHit -= HandleSkillHit;
        PassiveEvents.OnBeingHit -= HandleBeingHit;
        PassiveEvents.OnHealthLost -= HandleHealthLost;

        PassiveEvents.OnParryTarget -= HandleParryTarget;
        PassiveEvents.OnParryFailed -= HandleParryFailed;

        RemoveAllPassiveStatEffects();
    }

    #endregion

    #region 패시브 등록 및 해제

    private void SyncEquippedPassives()
    {
        if (passiveManager == null)
            return;

        foreach (PassiveBase passive in passiveManager.EquippedPassives)
            RegisterPassive(passive);
    }

    private void RegisterPassive(PassiveBase passive)
    {
        if (passive == null || passive.Data == null || activePassives.Contains(passive))
            return;

        activePassives.Add(passive);

        attackHandler.RegisterPassive(passive);
        ApplyPassiveStatEffects(passive);
    }

    private void UnregisterPassive(PassiveBase passive)
    {
        if (passive == null || !activePassives.Contains(passive))
            return;

        RemovePassiveStatEffects(passive);

        attackHandler.RemovePassive(passive);
        durationHandler.RemovePassive(passive);
        healthHandler.RemovePassiveCooldown(passive);

        activePassives.Remove(passive);
    }

    #endregion

    #region 상시 능력치 효과

    private void ApplyPassiveStatEffects(PassiveBase passive)
    {
        if (passive.Data.Effects == null)
            return;

        foreach (PassiveEffectData effect in passive.Data.Effects)
        {
            if (effect == null)
                continue;

            if (effect.GetActivationCondition(passive.Data.ActivationCondition) != ActivationConditions.Always)
                continue;

            float value = effect.GetValue(passive.Level) / 100f;

            switch (effect.EffectType)
            {
                case PassiveEffectType.AttackDamage:
                    durationHandler.AddAttackDamageIncrease(value);
                    break;

                case PassiveEffectType.BasicAttackDamage:
                    durationHandler.AddBasicAttackDamageIncrease(value);
                    break;

                case PassiveEffectType.SkillDamage:
                    durationHandler.AddSkillDamageIncrease(value);
                    break;
            }
        }
    }

    private void RemovePassiveStatEffects(PassiveBase passive)
    {
        if (passive.Data.Effects == null)
            return;

        foreach (PassiveEffectData effect in passive.Data.Effects)
        {
            if (effect == null)
                continue;

            if (effect.GetActivationCondition(passive.Data.ActivationCondition) != ActivationConditions.Always)
                continue;

            float value = effect.GetValue(passive.Level) / 100f;

            switch (effect.EffectType)
            {
                case PassiveEffectType.AttackDamage:
                    durationHandler.RemoveAttackDamageIncrease(value);
                    break;

                case PassiveEffectType.BasicAttackDamage:
                    durationHandler.RemoveBasicAttackDamageIncrease(value);
                    break;

                case PassiveEffectType.SkillDamage:
                    durationHandler.RemoveSkillDamageIncrease(value);
                    break;
            }
        }
    }

    private void RemoveAllPassiveStatEffects()
    {
        foreach (PassiveBase passive in activePassives)
        {
            if (passive == null)
                continue;

            RemovePassiveStatEffects(passive);

            attackHandler.RemovePassive(passive);
            healthHandler.RemovePassiveCooldown(passive);
        }

        activePassives.Clear();
    }

    #endregion

    #region 이벤트 전달

    private void HandleBasicAttackHit(IDamageable target)
    {
        durationHandler.HandleBasicAttackHit(activePassives);
        attackHandler.HandleBasicAttackHit(activePassives, target);
    }

    private void HandleSkillUsed()
    {
        attackHandler.HandleSkillUsed(activePassives);
    }

    private void HandleSkillHit(IDamageable target)
    {
        attackHandler.HandleSkillHit(activePassives, target);
    }

    private void HandleBeingHit(float damage)
    {
        attackHandler.HandleBeingHit();
        healthHandler.HandleBeingHit(activePassives, damage);
    }

    private void HandleHealthLost(float amount)
    {
        healthHandler.HandleHealthLost(activePassives, amount, durationHandler);
    }

    private void HandleParryTarget(IDamageable target)
    {
        attackHandler.HandleParry(activePassives, target);
        healthHandler.HandleParry(activePassives);
    }

    private void HandleParryFailed()
    {
        attackHandler.HandleParryFailed();
    }

    private float CalculateDamageTakenMultiplier(IDamageable target, float damage)
    {
        return attackHandler.CalculateDamageTakenMultiplier(target, damage);
    }

    private void HandleTriggerAllPassivesRequested(PassiveBase triggerPassive, IDamageable target)
    {
        attackHandler.HandleTriggeredAttackEffects(activePassives, triggerPassive, target);
        healthHandler.HandleTriggeredHealthEffects(activePassives, triggerPassive, durationHandler);
    }

    public void HandleTriggerHealthPassives(PassiveBase triggerPassive, float damage)
    {
        healthHandler.HandleTriggeredHealthEffects(activePassives, triggerPassive, durationHandler);
    }

    #endregion

    #region 공격 배율 계산

    private float CalculateAttackMultiplier(bool isSkill)
    {
        float increase = AttackDamageMultiplier - 1f;
        increase += DamageDealtMultiplier - 1f;
        increase += coinHandler.AttackDamageIncrease;

        if (isSkill)
        {
            increase += SkillDamageMultiplier - 1f;
            increase += coinHandler.SkillDamageIncrease;
        }
        else
        {
            increase += BasicAttackDamageMultiplier - 1f;
        }

        return 1f + increase;
    }

    #endregion
}
