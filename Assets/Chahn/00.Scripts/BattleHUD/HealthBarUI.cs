using System.Collections;
using Tyu.Scripts.Modules;
using UnityEngine;
using UnityEngine.UI;

namespace Chahn._00.Scripts.BattleHUD
{
    public sealed class HealthBarUI : MonoBehaviour
    {
        [SerializeField] private Image fillImage;

        [Header("Opening")]
        [Tooltip("두루마리 틀 이미지. 등장할 때 아래 프레임을 차례로 보여 준다")]
        [SerializeField] private Image frameImage;
        [Tooltip("접힌 틀에서 펼친 틀 순서. 비우면 펼침 연출 없이 채움만 차오른다")]
        [SerializeField] private Sprite[] openingFrames;
        [SerializeField, Min(0.01f)] private float openingFrameTime = 0.038f;
        [SerializeField, Min(0.01f)] private float openingFillDuration = 0.3f;

        private HealthModule targetHealth;
        private float normalizedHp;
        private float revealAmount = 1f;
        private Coroutine openingRoutine;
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

            normalizedHp = Mathf.Clamp01(currentHp / targetHealth.MaxHp);
            fillImage.fillAmount = normalizedHp * revealAmount;
            if (normalizedHp > 0f)
                lastPositiveFill = normalizedHp;

            if (delayedFillImage == null)
                return;

            if (revealAmount < 1f)
            {
                delayedFillImage.fillAmount = fillImage.fillAmount;
                return;
            }

            if (delayedFillRoutine != null)
                StopCoroutine(delayedFillRoutine);

            if (normalizedHp >= delayedFillImage.fillAmount)
                delayedFillImage.fillAmount = normalizedHp;
            else
                delayedFillRoutine = StartCoroutine(AnimateDelayedFill(normalizedHp));
        }

        // 전투 HUD가 드러날 때: 틀이 펼쳐지고 체력이 0에서 차오른다.
        public void PlayOpening()
        {
            if (!isActiveAndEnabled)
                return;

            if (openingRoutine != null)
                StopCoroutine(openingRoutine);

            openingRoutine = StartCoroutine(OpeningRoutine());
        }

        private IEnumerator OpeningRoutine()
        {
            SetReveal(0f);

            if (frameImage != null && openingFrames != null && openingFrames.Length > 0)
            {
                Sprite openSprite = frameImage.sprite;
                foreach (Sprite frame in openingFrames)
                {
                    frameImage.sprite = frame;
                    yield return new WaitForSecondsRealtime(openingFrameTime);
                }

                frameImage.sprite = openSprite;
            }

            for (float time = 0f; time < openingFillDuration; time += Time.unscaledDeltaTime)
            {
                SetReveal(1f - Mathf.Pow(1f - time / openingFillDuration, 2f));
                yield return null;
            }

            SetReveal(1f);
            openingRoutine = null;
        }

        private void SetReveal(float amount)
        {
            revealAmount = amount;
            if (fillImage == null)
                return;

            fillImage.fillAmount = normalizedHp * revealAmount;
            if (delayedFillImage != null)
                delayedFillImage.fillAmount = fillImage.fillAmount;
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
            yield return new WaitForSecondsRealtime(0.08f);

            while (delayedFillImage != null && delayedFillImage.fillAmount > targetAmount + 0.002f)
            {
                delayedFillImage.fillAmount = Mathf.MoveTowards(
                    delayedFillImage.fillAmount,
                    targetAmount,
                    Time.unscaledDeltaTime * 2f);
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
