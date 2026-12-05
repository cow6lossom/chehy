using UnityEngine;
public enum PassiveType
{
    Buff,
    Attack,
    Special
}

public enum ActivationConditions
{
    Always = 0,
    OnBasicAttackHit = 1,
    OnSkillHit = 2,
    OnParry = 3,
    OnBeingHit = 4,
    OnKill = 5,
    OnHealthLost = 6,
    OnHealthCheck = 7,
    OnCoinCheck = 8,
    OnCoinReward = 9,
    OnNoHit = 10,
    OnSkillUsed = 11
}

public enum PassiveEffectType
{
    AttackDamage = 0,
    BasicAttackDamage = 1,
    SkillDamage = 2,
    AttackSpeed = 3,
    Heal = 4,
    MaxHealth = 5,
    FixedDamage = 6,
    DamageTaken = 7,
    TargetDamageTakenIncrease = 8,
    DamageTakenIncrease = 9,
    ExtraAttack = 10,
    SkillCooldownReduction = 11,
    TriggerAllPassives = 12,
    DamageDealtIncrease = 13,
    CoinBasedAttackPower = 14,
    CoinRewardIncrease = 15,
    CoinBasedSkillDamage = 16,
    CoinBasedAttackSpeed = 17,
    PassiveEffectIncrease = 18
}

[System.Serializable]
public class PassiveEffectData
{
    public string EffectName;
    public PassiveEffectType EffectType;

    [Header("발동 조건")]
    public bool UseOwnActivationCondition;
    public ActivationConditions ActivationCondition;

    [Header("레벨별 수치")]
    public float Level1Value;
    public float Level2Value;
    public float Level3Value;

    [Header("추가 설정")]
    public float BaseValue;
    public float MaxValue;
    public float Duration;
    public float Cooldown;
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

    public ActivationConditions GetActivationCondition(ActivationConditions defaultCondition)
    {
        return UseOwnActivationCondition ? ActivationCondition : defaultCondition;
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
    [SerializeField, TextArea] private string[] levelUpDescription = new string[3];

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
