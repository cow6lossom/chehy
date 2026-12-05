using System.Collections;
using UnityEngine;

public class PassiveDurationHandler : MonoBehaviour
{
    #region 기본 설정

    private float attackDamageIncrease;
    private float basicAttackDamageIncrease;
    private float skillDamageIncrease;

    private float damageDealtIncrease;
    private Coroutine damageIncreaseCoroutine;

    public float AttackDamageMultiplier => 1f + attackDamageIncrease;
    public float BasicAttackDamageMultiplier => 1f + basicAttackDamageIncrease;
    public float SkillDamageMultiplier => 1f + skillDamageIncrease;
    public float DamageDealtMultiplier => 1f + damageDealtIncrease;

    #endregion

    #region 장착 중 공격력 증가

    public void AddAttackDamageIncrease(float value)
    {
        attackDamageIncrease += value;
    }

    public void RemoveAttackDamageIncrease(float value)
    {
        attackDamageIncrease -= value;
    }

    public void AddBasicAttackDamageIncrease(float value)
    {
        basicAttackDamageIncrease += value;
    }

    public void RemoveBasicAttackDamageIncrease(float value)
    {
        basicAttackDamageIncrease -= value;
    }

    public void AddSkillDamageIncrease(float value)
    {
        skillDamageIncrease += value;
    }

    public void RemoveSkillDamageIncrease(float value)
    {
        skillDamageIncrease -= value;
    }

    #endregion

    #region 격동지혈

    public void ActivateDamageDealtIncrease(float increase, float duration)
    {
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

    #region 초기화

    private void OnDisable()
    {
        if (damageIncreaseCoroutine != null)
        {
            StopCoroutine(damageIncreaseCoroutine);
            damageIncreaseCoroutine = null;
        }

        attackDamageIncrease = 0f;
        basicAttackDamageIncrease = 0f;
        skillDamageIncrease = 0f;
        damageDealtIncrease = 0f;
    }

    #endregion
}
