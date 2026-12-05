
using System.Collections;
using UnityEngine;

public class PassiveDurationHandler : MonoBehaviour
{
    #region 기본 설정

    private float damageDealtIncrease;
    private Coroutine damageIncreaseCoroutine;

    public float DamageDealtMultiplier => 1f + damageDealtIncrease;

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

        damageDealtIncrease = 0f;
    }

    #endregion
}
