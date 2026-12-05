
using System;
using Tyu.Scripts;
using Tyu.Scripts.Results;

public static class PassiveEvents
{
    // 공격 및 스킬
    public static event Action<IDamageable> OnBasicAttackHit;
    public static event Action OnSkillUsed;
    public static event Action<IDamageable> OnSkillHit;

    // 전투
    public static event Action OnParry;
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


    public static void RaiseBasicAttackHit(IDamageable target)
    {
        OnBasicAttackHit?.Invoke(target);
    }

    public static void RaiseSkillUsed()
    {
        OnSkillUsed?.Invoke();
    }

    public static void RaiseSkillHit(IDamageable target)
    {
        OnSkillHit?.Invoke(target);
    }

    public static void RaiseParry()
    {
        OnParry?.Invoke();
    }

    public static void RaiseBeingHit(float damage)
    {
        OnBeingHit?.Invoke(damage);
    }

    public static void RaiseKill()
    {
        OnKill?.Invoke();
    }

    public static void RaiseHealthLost(float amount)
    {
        OnHealthLost?.Invoke(amount);
    }

    public static void RaiseHealthCheck(float currentHp, float maxHp)
    {
        OnHealthCheck?.Invoke(currentHp, maxHp);
    }

    public static void RaiseCoinCheck(int currentCoin)
    {
        OnCoinCheck?.Invoke(currentCoin);
    }

    public static void RaiseCoinReward(int amount)
    {
        OnCoinReward?.Invoke(amount);
    }

    public static void RaiseNoHit()
    {
        OnNoHit?.Invoke();
    }
    public static void RaisePassiveEquipped(PassiveBase passive)
    {
        OnPassiveEquipped?.Invoke(passive);
    }

    public static void RaisePassiveUnequipped(PassiveBase passive)
    {
        OnPassiveUnequipped?.Invoke(passive);
    }
}
