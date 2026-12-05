using UnityEngine;

public enum PassiveType
{
    Buff,
    Attack,
    Special
}

public enum ActivationConditions
{
    Always,
    OnBasicAttackHit,
    OnSkillHit,
    OnParry,
    OnBeingHit,
    OnKill,
    OnHealthLost,
    OnHealthCheck,
    OnCoinCheck,
    OnCoinReward,
    OnNoHit,
    OnSkillUsed
}
public enum PassiveEffectType
{
    AttackDamage,
    BasicAttackDamage,
    SkillDamage,
    AttackSpeed,
    Heal,
    MaxHealth,
    FixedDamage,
    DamageTaken,
    TargetDamageTakenIncrease,
    DamageTakenIncrease,
    ExtraAttack,
    SkillCooldownReduction,
    PassiveEffectIncrease,
    TriggerAllPassives,
    DamageDealtIncrease,
    CoinBasedAttackPower,
    CoinBasedSkillDamage,
    CoinBasedAttackSpeed,
    CoinRewardIncrease,

}

[System.Serializable]
public class PassiveEffectData
{
    public string EffectName;
    public PassiveEffectType EffectType;

    [Header("레벨별 수치")]

    public float Level1Value;
    public float Level2Value;
    public float Level3Value;

    [Header("추가 설정")]
    public float BaseValue;
    public float MaxValue;
    public float Duration;
    public Vector2 Range;

    public float GetValue(int level)
    {
        switch (level)
        {
            case 1: return Level1Value;
            case 2: return Level2Value;
            case 3: return Level3Value;
            default: return 0f;
        }
    }
}

[CreateAssetMenu(fileName = "PassiveData", menuName = "Passive/PassiveData")]
public class PassiveData : ScriptableObject
{
    [Header("기본 정보")]
    public int Id;
    public string PassiveName;
    [TextArea] public string Description;
    public Sprite Icon;

    [Header("분류")]
    public PassiveType Type;
    public ActivationConditions ActivationCondition;

    [Header("효과")]
    public PassiveEffectData[] Effects;

    [Header("레벨별 설명")]
    [SerializeField, TextArea]
    private string[] levelUpDescription = new string[3];

    [Header("추가 정보")]
    public float Duration;
    public float Range;

    public PassiveEffectData GetEffect(int index)
    {
        if (Effects == null || index < 0 || index >= Effects.Length)
            return null;

        return Effects[index];
    }

    public string GetLevelUpDescription(int level)
    {
        int index = level - 1;

        if (index < 0 || index >= levelUpDescription.Length)
            return "";

        return levelUpDescription[index];
    }
}
