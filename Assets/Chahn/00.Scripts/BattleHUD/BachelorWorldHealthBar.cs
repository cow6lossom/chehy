using Tyu.Scripts.Modules;
using UnityEngine;
using UnityEngine.UI;

namespace Chahn._00.Scripts.BattleHUD
{
    [DisallowMultipleComponent]
    public sealed class BachelorWorldHealthBar : MonoBehaviour
    {
        [SerializeField] private HealthModule targetHealth;
        [SerializeField] private Vector3 worldOffset = new(0f, 1.15f, 0f);
        [SerializeField] private Vector2 pixelSize = new(128f, 128f);
        [SerializeField] private Color backgroundColor = new(0.08f, 0.06f, 0.08f, 0.9f);
        [SerializeField] private Color fillColor = new(0.82f, 0.16f, 0.18f, 1f);

        private RectTransform canvasRect;
        private RectTransform fillRect;
        private Image fillImage;
        private float fillMinX = 0.04f;
        private float fillMaxX = 0.96f;

        private void Awake()
        {
            CreateHealthBar();
        }

        private void CreateHealthBar()
        {
            if (canvasRect != null)
                return;

            GameObject canvasObject = new("Bachelor Health Bar", typeof(RectTransform), typeof(Canvas));
            canvasRect = canvasObject.GetComponent<RectTransform>();
            canvasRect.SetParent(transform, false);
            canvasRect.localPosition = worldOffset;
            canvasRect.localRotation = Quaternion.identity;
            canvasRect.localScale = new Vector3(0.0045f, 0.0067f, 1f);
            canvasRect.sizeDelta = pixelSize;

            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.overrideSorting = true;
            canvas.sortingOrder = 50;

            Sprite pixelFrame = Resources.Load<Sprite>("UI/BachelorHpBar128");
            Image background = CreateImage(
                "Background",
                canvasRect,
                pixelFrame != null ? Color.white : backgroundColor);
            if (pixelFrame != null)
            {
                background.sprite = pixelFrame;
                background.preserveAspect = true;
            }

            RectTransform backgroundRect = background.rectTransform;
            backgroundRect.anchorMin = Vector2.zero;
            backgroundRect.anchorMax = Vector2.one;
            backgroundRect.offsetMin = Vector2.zero;
            backgroundRect.offsetMax = Vector2.zero;

            fillImage = CreateImage("Fill", backgroundRect, fillColor);
            fillRect = fillImage.rectTransform;
            if (pixelFrame != null)
            {
                fillMinX = 0.055f;
                fillMaxX = 0.945f;
                fillRect.anchorMin = new Vector2(fillMinX, 0.47f);
                fillRect.anchorMax = new Vector2(fillMaxX, 0.53f);
            }
            else
            {
                fillRect.anchorMin = new Vector2(fillMinX, 0.18f);
                fillRect.anchorMax = new Vector2(fillMaxX, 0.82f);
            }
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
        }

        private static Image CreateImage(string objectName, Transform parent, Color color)
        {
            GameObject imageObject = new(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            imageObject.transform.SetParent(parent, false);
            Image image = imageObject.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private void Start()
        {
            if (targetHealth == null)
            {
                if (canvasRect != null)
                    canvasRect.gameObject.SetActive(false);
                return;
            }

            targetHealth.OnHpChanged += HandleHealthChanged;
            HandleHealthChanged(targetHealth._currentHp);
        }

        private void HandleHealthChanged(float currentHealth)
        {
            if (fillImage == null || fillRect == null ||
                targetHealth == null || targetHealth.MaxHp <= 0f)
                return;

            float normalizedHealth = Mathf.Clamp01(currentHealth / targetHealth.MaxHp);
            fillRect.anchorMax = new Vector2(
                Mathf.Lerp(fillMinX, fillMaxX, normalizedHealth),
                fillRect.anchorMax.y);

            if (canvasRect != null)
                canvasRect.gameObject.SetActive(currentHealth > 0f);
        }

        private void LateUpdate()
        {
            if (canvasRect == null)
                return;

            canvasRect.position = transform.position + worldOffset;
            canvasRect.rotation = Quaternion.identity;
        }

        private void OnDestroy()
        {
            if (targetHealth != null)
                targetHealth.OnHpChanged -= HandleHealthChanged;
        }
    }
}
