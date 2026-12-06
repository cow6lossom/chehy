
using UnityEngine;

public class PassiveCoinHandler : MonoBehaviour
{
    #region 기본 설정

    [SerializeField] private PassiveManager passiveManager;
    [SerializeField] private CurrencyWallet currencyWallet;

    private int currentCoin;

    public float AttackDamageIncrease { get; private set; }
    public float SkillDamageIncrease { get; private set; }
    public float AttackSpeedIncrease { get; private set; }

    #endregion

    #region 생명주기

    private void OnEnable()
    {
        PassiveEvents.OnCoinCheck += HandleCoinCheck;
        PassiveEvents.OnCalculateCoinReward += CalculateCoinReward;
        PassiveEvents.OnPassiveEquipped += HandlePassiveChanged;
        PassiveEvents.OnPassiveUnequipped += HandlePassiveChanged;

        if (currencyWallet != null)
            currencyWallet.OnCoinChanged += HandleCoinCheck;

        if (currencyWallet != null)
            HandleCoinCheck(currencyWallet.CurrentCoins);
        else
            UpdateCoinEffects();
    }

    private void OnDisable()
    {
        PassiveEvents.OnCoinCheck -= HandleCoinCheck;
        PassiveEvents.OnCalculateCoinReward -= CalculateCoinReward;
        PassiveEvents.OnPassiveEquipped -= HandlePassiveChanged;
        PassiveEvents.OnPassiveUnequipped -= HandlePassiveChanged;

        if (currencyWallet != null)
            currencyWallet.OnCoinChanged -= HandleCoinCheck;

        ResetEffects();
    }

    #endregion

    #region 코인 확인

    private void HandleCoinCheck(int coin)
    {
        currentCoin = Mathf.Max(0, coin);
        UpdateCoinEffects();
    }

    private void HandlePassiveChanged(PassiveBase passive)
    {
        UpdateCoinEffects();
    }

    #endregion

    #region 코인 보상 증가

    private int CalculateCoinReward(int amount)
    {
        if (amount <= 0 || passiveManager == null)
            return amount;

        float rewardIncrease = 0f;

        foreach (PassiveBase passive in passiveManager.EquippedPassives)
        {
            if (passive == null || passive.Data == null || passive.Data.Effects == null)
                continue;

            foreach (PassiveEffectData effect in passive.Data.Effects)
            {
                if (effect == null)
                    continue;

                if (effect.EffectType != PassiveEffectType.CoinRewardIncrease)
                    continue;

                if (effect.GetActivationCondition(passive.Data.ActivationCondition)
                    != ActivationConditions.OnCoinReward)
                    continue;

                rewardIncrease += effect.GetValue(passive.Level) / 100f;
            }
        }

        return Mathf.Max(0, Mathf.RoundToInt(amount * (1f + rewardIncrease)));
    }

    #endregion

    #region 코인 효과 계산

    private void UpdateCoinEffects()
    {
        ResetEffects();

        if (passiveManager == null)
            return;

        foreach (PassiveBase passive in passiveManager.EquippedPassives)
        {
            if (passive == null || passive.Data == null || passive.Data.Effects == null)
                continue;

            foreach (PassiveEffectData effect in passive.Data.Effects)
            {
                if (effect == null)
                    continue;

                if (effect.GetActivationCondition(passive.Data.ActivationCondition)
                    != ActivationConditions.OnCoinCheck)
                    continue;

                ApplyCoinEffect(passive, effect);
            }
        }
    }

    private void ApplyCoinEffect(PassiveBase passive, PassiveEffectData effect)
    {
        if (effect.BaseValue <= 0f)
            return;

        float value = effect.GetValue(passive.Level);

        if (value <= 0f)
            return;

        int coinUnit = Mathf.FloorToInt(currentCoin / effect.BaseValue);

        switch (effect.EffectType)
        {
            case PassiveEffectType.CoinBasedAttackPower:
                AttackDamageIncrease += Mathf.Min(
                    coinUnit * value / 100f,
                    effect.MaxValue / 100f
                );
                break;

            case PassiveEffectType.CoinBasedSkillDamage:
                SkillDamageIncrease += Mathf.Min(
                    coinUnit * value / 100f,
                    effect.MaxValue / 100f
                );
                break;

            case PassiveEffectType.CoinBasedAttackSpeed:
                AttackSpeedIncrease += Mathf.Min(
                    coinUnit * value,
                    effect.MaxValue
                );
                break;
        }
    }

    #endregion

    #region 초기화

    private void ResetEffects()
    {
        AttackDamageIncrease = 0f;
        SkillDamageIncrease = 0f;
        AttackSpeedIncrease = 0f;
    }

    #endregion
}
