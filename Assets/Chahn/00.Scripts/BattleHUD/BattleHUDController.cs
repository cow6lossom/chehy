using System.Collections;
using Tyu.Scripts.Modules;
using UnityEngine;
using UnityEngine.UI;

namespace Chahn._00.Scripts.BattleHUD
{
    
    public sealed class BattleHUDController : MonoBehaviour
    {
        [SerializeField] private HealthBarUI playerHealthBar;
        [SerializeField] private HealthBarUI bossHealthBar;
        [SerializeField] private HealthModule bossHealthOverride;

        [Header("Player Damage Feedback")]
        [SerializeField, Range(0f, 1f)] private float peakDamageAlpha = 0.8f;
        [SerializeField, Min(0.01f)] private float damageFadeDuration = 0.35f;
        [SerializeField, Min(0f)] private float cameraShakeDuration = 0.18f;
        [SerializeField, Min(0f)] private float cameraShakeStrength = 0.16f;

        private Player boundPlayer;
        private CanvasGroup damageFrame;
        private Coroutine damageFadeRoutine;
        private Coroutine cameraShakeRoutine;
        private Transform shakenCamera;
        private Vector3 cameraOriginalLocalPosition;

        private IEnumerator Start()
        {
           
            yield return null;

            while (boundPlayer == null)
            {
                boundPlayer = GameSession.Instance != null ? GameSession.Instance.player : FindAnyObjectByType<Player>();

                if (boundPlayer == null)
                    yield return null;
            }

            playerHealthBar?.Bind(boundPlayer);
            boundPlayer.OnDamaged += HandlePlayerDamaged;
            CreateDamageFrame();

          
            if (bossHealthOverride != null)
            {
                while (bossHealthOverride != null && bossHealthOverride.MaxHp <= 0f)
                    yield return null;

                bossHealthBar?.Bind(bossHealthOverride);
                yield break;
            }

            AbstractBoss boss = null;
            while (boss == null)
            {
                boss = FindAnyObjectByType<AbstractBoss>();

                if (boss == null)
                    yield return null;
            }

            while (boss.healthMd == null || boss.healthMd.MaxHp <= 0f)
                yield return null;

            bossHealthBar?.Bind(boss.healthMd);
        }

        private void HandlePlayerDamaged()
        {
            if (damageFadeRoutine != null)
                StopCoroutine(damageFadeRoutine);

            damageFadeRoutine = StartCoroutine(FadeDamageFrame());

            if (cameraShakeRoutine != null)
            {
                StopCoroutine(cameraShakeRoutine);
                RestoreCameraPosition();
            }

            cameraShakeRoutine = StartCoroutine(ShakeCamera());
        }

        private void CreateDamageFrame()
        {
            if (damageFrame != null)
                return;

            GameObject frameObject = new("PlayerDamageFrame", typeof(RectTransform), typeof(CanvasGroup));
            RectTransform frameRect = (RectTransform)frameObject.transform;
            frameRect.SetParent(transform, false);
            frameRect.anchorMin = Vector2.zero;
            frameRect.anchorMax = Vector2.one;
            frameRect.offsetMin = Vector2.zero;
            frameRect.offsetMax = Vector2.zero;
            frameRect.SetAsLastSibling();

            damageFrame = frameObject.GetComponent<CanvasGroup>();
            damageFrame.alpha = 0f;
            damageFrame.interactable = false;
            damageFrame.blocksRaycasts = false;

            const float thickness = 34f;
            CreateBorder("Top", frameRect, new Vector2(0f, 1f), Vector2.one,
                new Vector2(0f, -thickness), Vector2.zero);
            CreateBorder("Bottom", frameRect, Vector2.zero, new Vector2(1f, 0f),
                Vector2.zero, new Vector2(0f, thickness));
            CreateBorder("Left", frameRect, Vector2.zero, new Vector2(0f, 1f),
                Vector2.zero, new Vector2(thickness, 0f));
            CreateBorder("Right", frameRect, new Vector2(1f, 0f), Vector2.one,
                new Vector2(-thickness, 0f), Vector2.zero);
        }

        private static void CreateBorder(
            string objectName,
            RectTransform parent,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 offsetMin,
            Vector2 offsetMax)
        {
            GameObject borderObject = new(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            RectTransform rect = (RectTransform)borderObject.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;

            Image image = borderObject.GetComponent<Image>();
            image.color = new Color(0.85f, 0.02f, 0.02f, 1f);
            image.raycastTarget = false;
        }

        private IEnumerator FadeDamageFrame()
        {
            CreateDamageFrame();
            damageFrame.alpha = peakDamageAlpha;

            float elapsed = 0f;
            while (elapsed < damageFadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                damageFrame.alpha = Mathf.Lerp(peakDamageAlpha, 0f, elapsed / damageFadeDuration);
                yield return null;
            }

            damageFrame.alpha = 0f;
            damageFadeRoutine = null;
        }

        private IEnumerator ShakeCamera()
        {
            Camera mainCamera = Camera.main;
            if (mainCamera == null || cameraShakeDuration <= 0f || cameraShakeStrength <= 0f)
                yield break;

            shakenCamera = mainCamera.transform;
            cameraOriginalLocalPosition = shakenCamera.localPosition;
            float elapsed = 0f;

            while (elapsed < cameraShakeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                Vector2 offset = Random.insideUnitCircle * cameraShakeStrength;
                shakenCamera.localPosition = cameraOriginalLocalPosition + new Vector3(offset.x, offset.y, 0f);
                yield return null;
            }

            RestoreCameraPosition();
            cameraShakeRoutine = null;
        }

        private void RestoreCameraPosition()
        {
            if (shakenCamera != null)
                shakenCamera.localPosition = cameraOriginalLocalPosition;

            shakenCamera = null;
        }

        private void OnDestroy()
        {
            if (boundPlayer != null)
                boundPlayer.OnDamaged -= HandlePlayerDamaged;

            RestoreCameraPosition();
        }
    }
}
