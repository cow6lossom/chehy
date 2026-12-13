using System;
using Tyu.Scripts;
using Tyu.Scripts.Results;
using UnityEngine;

public static class PassiveEvents
{
    #region 공격 및 스킬

    public static event Action<IDamageable> OnBasicAttackHit;
    public static event Action OnSkillUsed;
    public static event Action<IDamageable> OnSkillHit;

    #endregion

    #region 공격 배율

    public static event Func<bool, float> OnCalculateAttackMultiplier;
    public static event Func<IDamageable, float, float> OnCalculateDamageTakenMultiplier;

    #endregion

    #region 전투

    public static event Action OnParry;
    public static event Action<IDamageable> OnParryTarget;
    public static event Action OnParryFailed;
    public static event Action<float> OnBeingHit;
    public static event Action OnKill;

    #endregion

    #region 체력

    public static event Action<float> OnHealthLost;
    public static event Action<float, float> OnHealthCheck;

    #endregion

    #region 코인

    public static event Action<int> OnCoinCheck;
    public static event Action<int> OnCoinReward;
    public static event Func<int, int> OnCalculateCoinReward;

    #endregion

    #region 기타

    public static event Action OnNoHit;

    public static event Action<PassiveBase> OnPassiveEquipped;
    public static event Action<PassiveBase> OnPassiveUnequipped;

    #endregion

    #region 추가 기능 요청

    public static event Action<PassiveBase, IDamageable, float, Vector2> OnExtraAttackRequested;
    public static event Action<float> OnSkillCooldownReductionRequested;

    #endregion

    #region 배율 계산

    public static float RaiseCalculateAttackMultiplier(bool isSkill)
    {
        float multiplier = 1f;

        if (OnCalculateAttackMultiplier == null)
            return multiplier;

        foreach (Delegate callback in OnCalculateAttackMultiplier.GetInvocationList())
        {
            multiplier *= ((Func<bool, float>)callback).Invoke(isSkill);
        }

        return multiplier;
    }

    public static float RaiseCalculateDamageTakenMultiplier(IDamageable target, float damage)
    {
        float multiplier = 1f;

        if (OnCalculateDamageTakenMultiplier == null)
            return multiplier;

        foreach (Delegate callback in OnCalculateDamageTakenMultiplier.GetInvocationList())
        {
            multiplier *= ((Func<IDamageable, float, float>)callback).Invoke(target, damage);
        }

        return multiplier;
    }

    public static int RaiseCalculateCoinReward(int amount)
    {
        if (OnCalculateCoinReward == null)
            return amount;

        foreach (Delegate callback in OnCalculateCoinReward.GetInvocationList())
        {
            amount = ((Func<int, int>)callback).Invoke(amount);
        }

        return amount;
    }

    #endregion

    #region 공격 및 스킬 이벤트

    public static void RaiseBasicAttackHit(IDamageable target)
        => OnBasicAttackHit?.Invoke(target);

    public static void RaiseSkillUsed()
        => OnSkillUsed?.Invoke();

    public static void RaiseSkillHit(IDamageable target)
        => OnSkillHit?.Invoke(target);

    #endregion

    #region 패링 이벤트

    public static void RaiseParry()
        => OnParry?.Invoke();

    public static void RaiseParry(IDamageable target)
    {
        OnParry?.Invoke();
        OnParryTarget?.Invoke(target);
    }

    public static void RaiseParryFailed()
        => OnParryFailed?.Invoke();

    #endregion

    #region 피격 및 처치 이벤트

    public static void RaiseBeingHit(float damage)
        => OnBeingHit?.Invoke(damage);

    public static void RaiseKill()
        => OnKill?.Invoke();

    public static void RaiseHealthLost(float amount)
        => OnHealthLost?.Invoke(amount);

    #endregion

    #region 체력 및 코인 이벤트

    public static void RaiseHealthCheck(float currentHp, float maxHp)
        => OnHealthCheck?.Invoke(currentHp, maxHp);

    public static void RaiseCoinCheck(int currentCoin)
        => OnCoinCheck?.Invoke(currentCoin);

    public static void RaiseCoinReward(int amount)
        => OnCoinReward?.Invoke(amount);

    #endregion

    #region 기타 이벤트

    public static void RaiseNoHit()
        => OnNoHit?.Invoke();

    public static void RaisePassiveEquipped(PassiveBase passive)
        => OnPassiveEquipped?.Invoke(passive);

    public static void RaisePassiveUnequipped(PassiveBase passive)
        => OnPassiveUnequipped?.Invoke(passive);

    #endregion

    #region 추가 기능 요청

    public static void RaiseExtraAttackRequested(PassiveBase passive, IDamageable target, float damageRatio, Vector2 range)
        => OnExtraAttackRequested?.Invoke(passive, target, damageRatio, range);

    public static void RaiseSkillCooldownReductionRequested(float seconds)
        => OnSkillCooldownReductionRequested?.Invoke(seconds);

    #endregion
}
