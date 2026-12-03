using Tyu.Scripts.Modules;
using UnityEngine;
using UnityEngine.UI;

namespace Chahn._00.Scripts.BattleHUD
{
    public sealed class HealthBarUI : MonoBehaviour
    {
        [SerializeField] private Image fillImage;

        private HealthModule targetHealth;

        public void Bind(HealthModule healthModule)
        {
            Unbind();

            targetHealth = healthModule;
            gameObject.SetActive(targetHealth != null);

            if (targetHealth == null)
                return;

            targetHealth.OnHpChanged += UpdateHealthBar;
            UpdateHealthBar(targetHealth._currentHp);
        }

        private void UpdateHealthBar(float currentHp)
        {
            if (fillImage == null || targetHealth == null || targetHealth.MaxHp <= 0f)
            {
                if (fillImage != null)
                    fillImage.fillAmount = 0f;

                return;
            }

            fillImage.fillAmount = Mathf.Clamp01(currentHp / targetHealth.MaxHp);
        }

        private void Unbind()
        {
            if (targetHealth != null)
                targetHealth.OnHpChanged -= UpdateHealthBar;

            targetHealth = null;
        }

        private void OnDestroy()
        {
            Unbind();
        }
    }
}
