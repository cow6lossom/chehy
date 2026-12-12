using System.Collections;
using Tyu.Scripts.Modules;
using UnityEngine;
using UnityEngine.UI;

namespace Chahn._00.Scripts.BattleHUD
{
    public sealed class HealthBarUI : MonoBehaviour
    {
        [SerializeField] private Image fillImage;
        [SerializeField, Range(0f, 0.05f)] private float minimumVisibleFill;

        private HealthModule targetHealth;
        private Image delayedFillImage;
        private Coroutine delayedFillRoutine;
        private float lastPositiveFill;

        public void Bind(HealthModule healthModule)
        {
            Unbind();
            lastPositiveFill = 0f;

            targetHealth = healthModule;
            gameObject.SetActive(targetHealth != null);

            if (targetHealth == null)
                return;

            targetHealth.OnHpChanged += UpdateHealthBar;
            EnsureDelayedFill();
            UpdateHealthBar(targetHealth._currentHp);
        }

        public void ClearFillForDeath()
        {
            Unbind();
            SetDefeatFill(0f);
        }

        public float BeginDefeatDrain()
        {
            Unbind();
            SetDefeatFill(lastPositiveFill);
            return lastPositiveFill;
        }

        public void SetDefeatFill(float amount)
        {
            if (fillImage != null)
                fillImage.fillAmount = amount;
            if (delayedFillImage != null)
                delayedFillImage.fillAmount = amount;
        }

        private void UpdateHealthBar(float currentHp)
        {
            if (fillImage == null || targetHealth == null || targetHealth.MaxHp <= 0f)
            {
                if (fillImage != null)
                    fillImage.fillAmount = 0f;

                return;
            }

            float normalizedHp = currentHp > 0f
                ? Mathf.Clamp(currentHp / targetHealth.MaxHp, minimumVisibleFill, 1f)
                : 0f;
            fillImage.fillAmount = normalizedHp;
            if (normalizedHp > 0f)
                lastPositiveFill = normalizedHp;

            if (delayedFillImage == null)
                return;

            if (delayedFillRoutine != null)
                StopCoroutine(delayedFillRoutine);

            if (normalizedHp >= delayedFillImage.fillAmount)
                delayedFillImage.fillAmount = normalizedHp;
            else
                delayedFillRoutine = StartCoroutine(AnimateDelayedFill(normalizedHp));
        }

        private void EnsureDelayedFill()
        {
            if (fillImage == null || delayedFillImage != null)
                return;

            delayedFillImage = Instantiate(fillImage, fillImage.transform.parent);
            delayedFillImage.name = "Delayed Damage Fill";
            delayedFillImage.color = new Color(1f, 0.82f, 0.18f, 0.9f);
            delayedFillImage.transform.SetSiblingIndex(fillImage.transform.GetSiblingIndex());
            fillImage.transform.SetAsLastSibling();
        }

        private IEnumerator AnimateDelayedFill(float targetAmount)
        {
            yield return new WaitForSecondsRealtime(0.18f);

            while (delayedFillImage != null && delayedFillImage.fillAmount > targetAmount + 0.002f)
            {
                delayedFillImage.fillAmount = Mathf.MoveTowards(
                    delayedFillImage.fillAmount,
                    targetAmount,
                    Time.unscaledDeltaTime * 0.75f);
                yield return null;
            }

            delayedFillRoutine = null;
        }

        private void Unbind()
        {
            if (targetHealth != null)
                targetHealth.OnHpChanged -= UpdateHealthBar;

            targetHealth = null;

            if (delayedFillRoutine != null)
            {
                StopCoroutine(delayedFillRoutine);
                delayedFillRoutine = null;
            }
        }

        private void OnDestroy()
        {
            Unbind();
        }
    }
}
