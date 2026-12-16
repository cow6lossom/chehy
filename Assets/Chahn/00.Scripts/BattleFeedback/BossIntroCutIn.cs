using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Chahn._00.Scripts.BattleFeedback
{
    /// <summary>보스 전투 시작 시 레터박스, 초상, 먹선과 보스 이름을 표시하는 컷인 UI.</summary>
    public sealed class BossIntroCutIn : MonoBehaviour
    {
        private const float ReferenceWidth = 1920f;
        private const float ReferenceHeight = 1080f;

        [SerializeField] private BossUIDataSO boss;
        [Header("Art")]
        [SerializeField] private Sprite portraitPanel;
        [SerializeField] private Sprite inkSlash;
        [SerializeField] private Sprite edgeGlow;
        [SerializeField, Min(1)] private int artScale = 3;
        [Header("Text")]
        [SerializeField] private TMP_FontAsset font;
        [SerializeField] private Color nameColor = new(0.725f, 0.306f, 0.180f);
        [SerializeField] private Color nameOutlineColor = new(0.075f, 0.075f, 0.075f);
        [SerializeField, Min(1f)] private float nameSize = 132f;
        [Header("Red Glow")]
        [SerializeField] private Color glowColor = new(0.639f, 0.141f, 0.141f, 0.85f);
        [SerializeField, Min(0.1f)] private float glowPeriod = 1.2f;
        [SerializeField, Range(0f, 1f)] private float glowPulse = 0.3f;
        [Header("Timing")]
        [SerializeField, Min(0.5f)] private float duration = 3.39f;
        [SerializeField] private Color letterboxColor = new(0.075f, 0.075f, 0.075f);
        [SerializeField, Range(0f, 0.25f)] private float letterboxHeight = 0.07f;
        [SerializeField, Min(0)] private int sortingOrder = 900;
        [SerializeField, Range(0f, 0.4f)] private float bossScreenOffset = 0.22f;

        private RectMask2D wipe;
        private RectTransform letterTop;
        private RectTransform letterBottom;
        private RectTransform portrait;
        private RectTransform title;
        private CanvasGroup titleGroup;
        private Vector2 portraitHome;
        private Material nameMaterial;
        private Shadow[] portraitGlows;
        private Image[] edgeGlows;

        public bool IsPlaying { get; private set; }
        public float BossScreenOffset => bossScreenOffset;

        public bool Play()
        {
            if (IsPlaying || boss == null)
                return false;

            IsPlaying = true;
            GameObject root = Build();
            StartCoroutine(Run(root));
            return true;
        }

        private GameObject Build()
        {
            var root = new GameObject("Boss Cut-In", typeof(RectTransform));
            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            CanvasScaler scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(ReferenceWidth, ReferenceHeight);
            scaler.matchWidthOrHeight = 0.5f;

            wipe = Create<RectMask2D>("Wipe", root.transform);
            Stretch(wipe.rectTransform);
            Image panel = CreateImage("PortraitPanel", wipe.transform, portraitPanel);
            Stretch(panel.rectTransform);
            panel.gameObject.AddComponent<Mask>().showMaskGraphic = true;

            Image face = CreateImage("Portrait", panel.transform, boss.BossPortrait);
            portrait = face.rectTransform;
            FitPortrait(face);
            Outline innerGlow = face.gameObject.AddComponent<Outline>();
            innerGlow.effectDistance = new Vector2(artScale * 2f, artScale * 2f);
            Outline outerGlow = face.gameObject.AddComponent<Outline>();
            outerGlow.effectDistance = new Vector2(artScale * 4f, artScale * 4f);
            portraitGlows = new Shadow[] { innerGlow, outerGlow };

            Image ink = CreateImage("InkSlash", wipe.transform, inkSlash);
            Stretch(ink.rectTransform);

            title = new GameObject("Title", typeof(RectTransform)).GetComponent<RectTransform>();
            title.SetParent(wipe.transform, false);
            title.anchorMin = title.anchorMax = title.pivot = new Vector2(1f, 0f);
            title.anchoredPosition = new Vector2(-ReferenceWidth * 0.05f, ReferenceHeight * 0.15f);
            title.sizeDelta = new Vector2(ReferenceWidth * 0.52f, nameSize * 1.3f);
            title.localRotation = Quaternion.Euler(0f, 0f, -5f);
            titleGroup = title.gameObject.AddComponent<CanvasGroup>();

            TextMeshProUGUI text = Create<TextMeshProUGUI>("Name", title);
            Stretch(text.rectTransform);
            text.font = font;
            text.fontSize = nameSize;
            text.color = nameColor;
            text.alignment = TextAlignmentOptions.BottomRight;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.raycastTarget = false;
            text.SetText(boss.BossName);
            nameMaterial = text.fontMaterial;
            nameMaterial.EnableKeyword(ShaderUtilities.Keyword_Outline);
            nameMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth, 0.22f);
            nameMaterial.SetColor(ShaderUtilities.ID_OutlineColor, nameOutlineColor);
            nameMaterial.EnableKeyword(ShaderUtilities.Keyword_Underlay);
            nameMaterial.SetFloat(ShaderUtilities.ID_UnderlayDilate, 0.6f);
            nameMaterial.SetFloat(ShaderUtilities.ID_UnderlaySoftness, 0.85f);
            text.UpdateMeshPadding();

            letterTop = CreateLetterbox("LetterboxTop", root.transform, true);
            letterBottom = CreateLetterbox("LetterboxBottom", root.transform, false);
            edgeGlows = new[] { CreateEdgeGlow(letterTop, true), CreateEdgeGlow(letterBottom, false) };
            ApplyGlow(1f);
            return root;
        }

        private void FitPortrait(Image face)
        {
            RectTransform rect = face.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.24f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            if (face.sprite == null)
                return;

            Vector2 size = face.sprite.rect.size;
            int scale = Mathf.Max(1, Mathf.Min(
                Mathf.FloorToInt(ReferenceHeight * 1.35f / size.y),
                Mathf.FloorToInt(ReferenceWidth * 0.7f / size.x)));
            rect.sizeDelta = size * scale;
            float top = size.y * scale >= ReferenceHeight ? 0f : -(ReferenceHeight - size.y * scale) / 2f;
            portraitHome = new Vector2(0f, top);
            rect.anchoredPosition = portraitHome;
        }

        private IEnumerator Run(GameObject root)
        {
            float start = Time.unscaledTime;
            for (float time = 0f; time < duration; time = Time.unscaledTime - start)
            {
                Apply(time / duration, time);
                yield return null;
            }

            Destroy(root);
            if (nameMaterial != null)
                Destroy(nameMaterial);
            IsPlaying = false;
        }

        private void ApplyGlow(float strength)
        {
            if (nameMaterial != null)
                nameMaterial.SetColor(ShaderUtilities.ID_UnderlayColor,
                    new Color(glowColor.r, glowColor.g, glowColor.b, glowColor.a * strength));
            if (portraitGlows != null)
            {
                portraitGlows[0].effectColor = new Color(glowColor.r, glowColor.g, glowColor.b, 0.55f * strength);
                portraitGlows[1].effectColor = new Color(glowColor.r, glowColor.g, glowColor.b, 0.25f * strength);
            }
            if (edgeGlows != null)
                foreach (Image glow in edgeGlows)
                    if (glow != null)
                        glow.color = new Color(1f, 1f, 1f, strength);
        }

        private Image CreateEdgeGlow(RectTransform letterbox, bool top)
        {
            if (edgeGlow == null)
                return null;
            Image glow = CreateImage(top ? "GlowTop" : "GlowBottom", letterbox, edgeGlow);
            RectTransform rect = glow.rectTransform;
            rect.anchorMin = new Vector2(0f, top ? 0f : 1f);
            rect.anchorMax = new Vector2(1f, top ? 0f : 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.sizeDelta = new Vector2(0f, edgeGlow.rect.height * artScale);
            rect.anchoredPosition = Vector2.zero;
            rect.localScale = new Vector3(1f, top ? 1f : -1f, 1f);
            return glow;
        }

        private void Apply(float t, float seconds)
        {
            const float inEnd = 0.0394f;
            const float outStart = 0.9344f;
            Vector4 padding = Vector4.zero;
            if (t < inEnd)
                padding.z = ReferenceWidth * (1f - Ease(t / inEnd));
            else if (t > outStart)
                padding.x = ReferenceWidth * Ease((t - outStart) / (1f - outStart));
            wipe.padding = padding;

            float bar = t < 0.0433f ? Ease(t / 0.0433f) :
                t > 0.9165f ? 1f - Ease((t - 0.9165f) / (1f - 0.9165f)) : 1f;
            letterTop.localScale = letterBottom.localScale = new Vector3(1f, bar, 1f);

            float width = portrait.sizeDelta.x;
            float push = t < 0.0473f ? Mathf.Lerp(-0.24f, 0f, Ease(t / 0.0473f)) :
                t < outStart ? Mathf.Lerp(0f, 0.02f, (t - 0.0473f) / (outStart - 0.0473f)) :
                Mathf.Lerp(0.02f, 0.08f, (t - outStart) / (1f - outStart));
            portrait.anchoredPosition = portraitHome + new Vector2(Mathf.Round(width * push), 0f);

            float slide;
            float alpha;
            if (t < 0.0184f) { slide = 65f; alpha = 0f; }
            else if (t < 0.0604f) { float k = Ease((t - 0.0184f) / 0.042f); slide = Mathf.Lerp(65f, 0f, k); alpha = k; }
            else if (t < outStart) { slide = 0f; alpha = 1f; }
            else { float k = (t - outStart) / (1f - outStart); slide = Mathf.Lerp(0f, 20f, k); alpha = 1f - k; }
            title.anchoredPosition = new Vector2(-ReferenceWidth * 0.05f + slide, ReferenceHeight * 0.15f);
            titleGroup.alpha = alpha;

            float breath = 0.5f + 0.5f * Mathf.Sin(seconds * Mathf.PI * 2f / glowPeriod);
            ApplyGlow(1f - glowPulse + glowPulse * breath);
        }

        private RectTransform CreateLetterbox(string objectName, Transform parent, bool top)
        {
            Image image = CreateImage(objectName, parent, null);
            image.color = letterboxColor;
            RectTransform rect = image.rectTransform;
            rect.anchorMin = new Vector2(0f, top ? 1f : 0f);
            rect.anchorMax = new Vector2(1f, top ? 1f : 0f);
            rect.pivot = new Vector2(0.5f, top ? 1f : 0f);
            rect.sizeDelta = new Vector2(0f, ReferenceHeight * letterboxHeight);
            rect.anchoredPosition = Vector2.zero;
            return rect;
        }

        private static Image CreateImage(string objectName, Transform parent, Sprite sprite)
        {
            Image image = Create<Image>(objectName, parent);
            image.sprite = sprite;
            image.raycastTarget = false;
            return image;
        }

        private static T Create<T>(string objectName, Transform parent) where T : Component
        {
            var go = new GameObject(objectName, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.AddComponent<T>();
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private static float Ease(float t) => 1f - Mathf.Pow(1f - Mathf.Clamp01(t), 2f);
    }
}
