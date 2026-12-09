using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PassiveDurationHandler : MonoBehaviour
{
    #region 기본 설정

    private float attackDamageIncrease;
    private float basicAttackDamageIncrease;
    private float skillDamageIncrease;

    private float damageDealtIncrease;
    private float sharpenAttackDamageIncrease;

    private Coroutine damageIncreaseCoroutine;
    private Coroutine sharpenCoroutine;

    private readonly Dictionary<PassiveBase, int> sharpenHitCounts = new Dictionary<PassiveBase, int>();
    private readonly Dictionary<PassiveBase, float> sharpenNextTimes = new Dictionary<PassiveBase, float>();

    public float AttackDamageMultiplier => 1f + attackDamageIncrease + sharpenAttackDamageIncrease;
    public float BasicAttackDamageMultiplier => 1f + basicAttackDamageIncrease;
    public float SkillDamageMultiplier => 1f + skillDamageIncrease;
    public float DamageDealtMultiplier => 1f + damageDealtIncrease;

    #endregion

    #region 상시 공격력 증가

    public void AddAttackDamageIncrease(float value)
    {
        attackDamageIncrease += value;
    }

    public void RemoveAttackDamageIncrease(float value)
    {
        attackDamageIncrease = Mathf.Max(0f, attackDamageIncrease - value);
    }

    public void AddBasicAttackDamageIncrease(float value)
    {
        basicAttackDamageIncrease += value;
    }

    public void RemoveBasicAttackDamageIncrease(float value)
    {
        basicAttackDamageIncrease = Mathf.Max(0f, basicAttackDamageIncrease - value);
    }

    public void AddSkillDamageIncrease(float value)
    {
        skillDamageIncrease += value;
    }

    public void RemoveSkillDamageIncrease(float value)
    {
        skillDamageIncrease = Mathf.Max(0f, skillDamageIncrease - value);
    }

    #endregion

    #region 연마

    public void HandleBasicAttackHit(IReadOnlyList<PassiveBase> passives)
    {
        if (passives == null)
            return;

        foreach (PassiveBase passive in passives)
        {
            if (passive == null || passive.Data == null || passive.Data.Id != 4)
                continue;

            if (!sharpenHitCounts.ContainsKey(passive))
                sharpenHitCounts.Add(passive, 0);

            sharpenHitCounts[passive]++;

            if (sharpenHitCounts[passive] < 3)
                continue;

            float nextTime = sharpenNextTimes.TryGetValue(passive, out float time) ? time : 0f;

            if (Time.time < nextTime)
                continue;

            ActivateSharpen(passive);
        }
    }

    private void ActivateSharpen(PassiveBase passive)
    {
        if (passive.Data.Effects == null)
            return;

        foreach (PassiveEffectData effect in passive.Data.Effects)
        {
            if (effect == null || effect.EffectType != PassiveEffectType.AttackDamage)
                continue;

            if (effect.GetActivationCondition(passive.Data.ActivationCondition) != ActivationConditions.OnBasicAttackHit)
                continue;

            float increase = effect.GetValue(passive.Level) / 100f;
            float duration = effect.Duration > 0f ? effect.Duration : passive.Data.Duration;
            float cooldown = effect.Cooldown > 0f ? effect.Cooldown : 8f;

            if (duration <= 0f)
                return;

            sharpenHitCounts[passive] = 0;
            sharpenNextTimes[passive] = Time.time + cooldown;

            if (sharpenCoroutine != null)
                StopCoroutine(sharpenCoroutine);

            sharpenAttackDamageIncrease = increase;
            sharpenCoroutine = StartCoroutine(SharpenDuration(duration));

            return;
        }
    }

    private IEnumerator SharpenDuration(float duration)
    {
        yield return new WaitForSeconds(duration);

        sharpenAttackDamageIncrease = 0f;
        sharpenCoroutine = null;
    }

    #endregion

    #region 격동지혈

    public void ActivateDamageDealtIncrease(float increase, float duration)
    {
        if (duration <= 0f)
            return;

        damageDealtIncrease = increase;

        if (damageIncreaseCoroutine != null)
            StopCoroutine(damageIncreaseCoroutine);

        damageIncreaseCoroutine = StartCoroutine(DamageIncreaseDuration(duration));
    }

    private IEnumerator DamageIncreaseDuration(float duration)
    {
        yield return new WaitForSeconds(duration);

        damageDealtIncrease = 0f;
        damageIncreaseCoroutine = null;
    }

    #endregion

    #region 패시브 해제

    public void RemovePassive(PassiveBase passive)
    {
        if (passive == null)
            return;

        sharpenHitCounts.Remove(passive);
        sharpenNextTimes.Remove(passive);

        if (passive.Data != null && passive.Data.Id == 4)
        {
            if (sharpenCoroutine != null)
            {
                StopCoroutine(sharpenCoroutine);
                sharpenCoroutine = null;
            }

            sharpenAttackDamageIncrease = 0f;
        }
    }

    #endregion

    #region 초기화

    private void OnDisable()
    {
        if (damageIncreaseCoroutine != null)
        {
            StopCoroutine(damageIncreaseCoroutine);
            damageIncreaseCoroutine = null;
        }

        if (sharpenCoroutine != null)
        {
            StopCoroutine(sharpenCoroutine);
            sharpenCoroutine = null;
        }

        attackDamageIncrease = 0f;
        basicAttackDamageIncrease = 0f;
        skillDamageIncrease = 0f;
        damageDealtIncrease = 0f;
        sharpenAttackDamageIncrease = 0f;

        sharpenHitCounts.Clear();
        sharpenNextTimes.Clear();
    }

    #endregion
}
