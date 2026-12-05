
using System.Collections.Generic;
using Tyu.Scripts;
using Tyu.Scripts.Results;
using UnityEngine;

[RequireComponent(typeof(PassiveAttackHandler))]
[RequireComponent(typeof(PassiveHealthHandler))]
[RequireComponent(typeof(PassiveDurationHandler))]
public class PassiveEffectController : MonoBehaviour
{
    #region 기본 설정

    [SerializeField] private PassiveManager passiveManager;

    private readonly List<PassiveBase> activePassives = new List<PassiveBase>();

    private PassiveAttackHandler attackHandler;
    private PassiveHealthHandler healthHandler;
    private PassiveDurationHandler durationHandler;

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
    }

    private void OnEnable()
    {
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
        ApplyPassiveStatEffects(passive);
    }

    private void UnregisterPassive(PassiveBase passive)
    {
        if (passive == null || !activePassives.Contains(passive))
            return;

        RemovePassiveStatEffects(passive);
        activePassives.Remove(passive);
    }

    #endregion

    #region 공격력 효과 등록

    private void ApplyPassiveStatEffects(PassiveBase passive)
    {
        if (passive.Data.Effects == null)
            return;

        foreach (PassiveEffectData effect in passive.Data.Effects)
        {
            if (effect == null)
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
            RemovePassiveStatEffects(passive);

        activePassives.Clear();
    }

    #endregion

    #region 이벤트 전달

    private void HandleBasicAttackHit(IDamageable target)
    {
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
        healthHandler.HandleBeingHit(activePassives, damage);
    }

    private void HandleHealthLost(float amount)
    {
        healthHandler.HandleHealthLost(activePassives, amount, durationHandler);
    }

    private void HandleParryTarget(IDamageable target)
    {
        attackHandler.HandleParry(activePassives, target);
        attackHandler.HandleTriggerAllPassives(activePassives, null, target);
    }

    private void HandleParryFailed()
    {
        attackHandler.HandleParryFailed();
    }

    private float CalculateDamageTakenMultiplier(IDamageable target, float damage)
    {
        return attackHandler.CalculateDamageTakenMultiplier(target, damage);
    }
    public void HandleTriggerHealthPassives(PassiveBase triggerPassive, float damage)
    {
        healthHandler.HandleTriggerHealthPassives(activePassives, triggerPassive, damage, durationHandler);
    }
    #endregion

    #region 공격 배율 계산

    private float CalculateAttackMultiplier(bool isSkill)
    {
        float increase = AttackDamageMultiplier - 1f;
        increase += DamageDealtMultiplier - 1f;

        if (isSkill)
            increase += SkillDamageMultiplier - 1f;
        else
            increase += BasicAttackDamageMultiplier - 1f;

        return 1f + increase;
    }

    #endregion
}
