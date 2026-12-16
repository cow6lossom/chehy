using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Chahn._00.Scripts.RewardSystem
{
    /// <summary>
    /// 보상 후보 패시브의 이름과 설명만 보여주는 읽기 전용 툴팁입니다.
    /// 인벤토리의 장착/교체/해제 기능과는 연결하지 않습니다.
    /// </summary>
    public sealed class PassiveRewardTooltipUI : MonoBehaviour
    {
        [Header("Layout")]
        [SerializeField] private Vector2 panelSize = new Vector2(460f, 220f);
        [SerializeField] private Vector2 screenOffset = new Vector2(270f, 0f);
        [SerializeField] private Vector2 panelPadding = new Vector2(28f, 22f);

        [Header("Style")]
        [SerializeField] private TMP_FontAsset tooltipFont;
        [SerializeField] private Color backgroundColor = new Color(0.055f, 0.045f, 0.035f, 0.96f);
        [SerializeField] private Color nameColor = new Color(1f, 0.84f, 0.48f, 1f);
        [SerializeField] private Color descriptionColor = Color.white;
        [SerializeField, Min(1f)] private float nameFontSize = 34f;
        [SerializeField, Min(1f)] private float descriptionFontSize = 24f;

        private RectTransform tooltipPanel;
        private TMP_Text nameText;
        private TMP_Text descriptionText;
        private Canvas parentCanvas;

        private void Awake()
        {
            EnsureView();
            Hide();
        }

        private void OnDisable()
        {
            Hide();
        }

        public void Show(PassiveBase passive, RectTransform slotRect)
        {
            if (passive == null || slotRect == null)
            {
                Hide();
                return;
            }

            EnsureView();

            nameText.SetText(string.IsNullOrWhiteSpace(passive.Data.PassiveName)
                ? "이름 없는 패시브"
                : passive.Data.PassiveName);
            descriptionText.SetText(passive.Data.Description ?? string.Empty);

            tooltipPanel.gameObject.SetActive(true);
            tooltipPanel.position = slotRect.position + (Vector3)screenOffset;

            Canvas.ForceUpdateCanvases();
            KeepInsideCanvas();
        }

        public void Hide()
        {
            if (tooltipPanel != null)
                tooltipPanel.gameObject.SetActive(false);
        }

        private void EnsureView()
        {
            if (tooltipPanel != null)
                return;

            parentCanvas = GetComponentInParent<Canvas>();

            GameObject panelObject = new GameObject(
                "PassiveRewardTooltip",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image));

            tooltipPanel = panelObject.GetComponent<RectTransform>();
            tooltipPanel.SetParent(transform, false);
            tooltipPanel.anchorMin = new Vector2(0.5f, 0.5f);
            tooltipPanel.anchorMax = new Vector2(0.5f, 0.5f);
            tooltipPanel.pivot = new Vector2(0.5f, 0.5f);
            tooltipPanel.sizeDelta = panelSize;
            tooltipPanel.SetAsLastSibling();

            Image background = panelObject.GetComponent<Image>();
            background.color = backgroundColor;
            background.raycastTarget = false;

            nameText = CreateText(
                "PassiveName",
                nameFontSize,
                nameColor,
                TextAlignmentOptions.TopLeft);

            RectTransform nameRect = nameText.rectTransform;
            nameRect.anchorMin = new Vector2(0f, 1f);
            nameRect.anchorMax = new Vector2(1f, 1f);
            nameRect.pivot = new Vector2(0.5f, 1f);
            nameRect.anchoredPosition = new Vector2(0f, -panelPadding.y);
            nameRect.sizeDelta = new Vector2(-panelPadding.x * 2f, 48f);

            descriptionText = CreateText(
                "PassiveDescription",
                descriptionFontSize,
                descriptionColor,
                TextAlignmentOptions.TopLeft);

            RectTransform descriptionRect = descriptionText.rectTransform;
            descriptionRect.anchorMin = new Vector2(0f, 0f);
            descriptionRect.anchorMax = new Vector2(1f, 1f);
            descriptionRect.offsetMin = panelPadding;
            descriptionRect.offsetMax = new Vector2(-panelPadding.x, -(panelPadding.y + 58f));

            panelObject.SetActive(false);
        }

        private TMP_Text CreateText(
            string objectName,
            float fontSize,
            Color color,
            TextAlignmentOptions alignment)
        {
            GameObject textObject = new GameObject(
                objectName,
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(TextMeshProUGUI));

            RectTransform textRect = textObject.GetComponent<RectTransform>();
            textRect.SetParent(tooltipPanel, false);

            TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
            if (tooltipFont != null)
                text.font = tooltipFont;

            text.fontSize = fontSize;
            text.color = color;
            text.alignment = alignment;
            text.textWrappingMode = TextWrappingModes.Normal;
            text.overflowMode = TextOverflowModes.Ellipsis;
            text.raycastTarget = false;
            text.text = string.Empty;
            return text;
        }

        private void KeepInsideCanvas()
        {
            if (parentCanvas == null || parentCanvas.transform is not RectTransform canvasRect)
                return;

            Vector3[] canvasCorners = new Vector3[4];
            Vector3[] tooltipCorners = new Vector3[4];
            canvasRect.GetWorldCorners(canvasCorners);
            tooltipPanel.GetWorldCorners(tooltipCorners);

            Vector3 correction = Vector3.zero;

            if (tooltipCorners[0].x < canvasCorners[0].x)
                correction.x = canvasCorners[0].x - tooltipCorners[0].x;
            else if (tooltipCorners[2].x > canvasCorners[2].x)
                correction.x = canvasCorners[2].x - tooltipCorners[2].x;

            if (tooltipCorners[0].y < canvasCorners[0].y)
                correction.y = canvasCorners[0].y - tooltipCorners[0].y;
            else if (tooltipCorners[2].y > canvasCorners[2].y)
                correction.y = canvasCorners[2].y - tooltipCorners[2].y;

            tooltipPanel.position += correction;
        }
    }
}
