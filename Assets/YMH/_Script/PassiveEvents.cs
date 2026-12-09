
using System;
using Tyu.Scripts;
using Tyu.Scripts.Results;

public static class PassiveEvents
{
    // 공격 및 스킬
    public static event Action<IDamageable> OnBasicAttackHit;
    public static event Action OnSkillUsed;
    public static event Action<IDamageable> OnSkillHit;

    // 공격 배율
    public static event Func<bool, float> OnCalculateAttackMultiplier;

    // 받는 피해 배율
    public static event Func<IDamageable, float, float> OnCalculateDamageTakenMultiplier;

    // 전투
    public static event Action OnParry;
    public static event Action<IDamageable> OnParryTarget;
    public static event Action OnParryFailed;
    public static event Action<float> OnBeingHit;
    public static event Action OnKill;

    // 체력
    public static event Action<float> OnHealthLost;
    public static event Action<float, float> OnHealthCheck;

    // 코인
    public static event Action<int> OnCoinCheck;
    public static event Action<int> OnCoinReward;

    // 기타
    public static event Action OnNoHit;

    public static event Action<PassiveBase> OnPassiveEquipped;
    public static event Action<PassiveBase> OnPassiveUnequipped;
    public static event Func<int, int> OnCalculateCoinReward;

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
            multiplier *= ((Func<IDamageable, float, float>)callback)
                .Invoke(target, damage);
        }

        return multiplier;
    }

    public static void RaiseBasicAttackHit(IDamageable target)
        => OnBasicAttackHit?.Invoke(target);

    public static void RaiseSkillUsed()
        => OnSkillUsed?.Invoke();

    public static void RaiseSkillHit(IDamageable target)
        => OnSkillHit?.Invoke(target);

    public static void RaiseParry()
        => OnParry?.Invoke();

    // 패링한 대상 전달
    public static void RaiseParry(IDamageable target)
    {
        OnParry?.Invoke();
        OnParryTarget?.Invoke(target);
    }

    public static void RaiseParryFailed()
        => OnParryFailed?.Invoke();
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

    public static void RaiseBeingHit(float damage)
        => OnBeingHit?.Invoke(damage);

    public static void RaiseKill()
        => OnKill?.Invoke();

    public static void RaiseHealthLost(float amount)
        => OnHealthLost?.Invoke(amount);

    public static void RaiseHealthCheck(float currentHp, float maxHp)
        => OnHealthCheck?.Invoke(currentHp, maxHp);

    public static void RaiseCoinCheck(int currentCoin)
        => OnCoinCheck?.Invoke(currentCoin);

    public static void RaiseCoinReward(int amount)
        => OnCoinReward?.Invoke(amount);

    public static void RaiseNoHit()
        => OnNoHit?.Invoke();

    public static void RaisePassiveEquipped(PassiveBase passive)
        => OnPassiveEquipped?.Invoke(passive);

    public static void RaisePassiveUnequipped(PassiveBase passive)
        => OnPassiveUnequipped?.Invoke(passive);
}
