using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class BossCardUI : MonoBehaviour
{
    private const float SelectedLift = 7f;
    private const float IdleDrop = -5f;
    private const float MoveDuration = 0.28f;
    private const float BreathPeriod = 2.15f;

    [Header("Data")]
    [SerializeField] private BossUIDataSO bossUIData;
    [Tooltip("Boss Select Panel에서만 사용할 초상. 비어 있으면 BossUIData의 초상을 사용합니다.")]
    [SerializeField] private Sprite bossPortraitOverride;

    [Header("UI")]
    [SerializeField] private Button bossCard;
    [SerializeField] private Image bossImage;
    [SerializeField] private Image bossName;
    [SerializeField] private TextMeshProUGUI bossDescription;
    [SerializeField] private GameObject bossDefeatedImage;
    [SerializeField] private GameObject selectedHighlight;

    [Header("Selection Presentation")]
    [Tooltip("선택될 때 위로 떠오르는 카드 본체")]
    [SerializeField] private RectTransform body;
    [SerializeField] private CanvasGroup cardGroup;
    [Tooltip("선택되지 않은 카드를 어둡게 덮는 면")]
    [SerializeField] private Image dim;
    [SerializeField] private TMP_Text selectionLabel;
    [SerializeField] private CanvasGroup selectionLabelGroup;
    [SerializeField, Range(0f, 1f)] private float idleDimAlpha = 0.21f;
    [SerializeField, Range(0f, 1f)] private float defeatedDimAlpha = 0.55f;
    [SerializeField, Range(0f, 1f)] private float lockedOutAlpha = 0.3f;

    [Header("Portrait")]
    [Tooltip("초상을 정수 배율로 맞출 영역")]
    [SerializeField] private RectTransform artBox;
    [Tooltip("카드가 속한 묶음의 배율. 화면 픽셀 기준 정수 배율 계산에 쓴다")]
    [SerializeField, Min(0.01f)] private float groupScale = 1.4f;

    [Header("Confirm Stamp")]
    [SerializeField] private RectTransform stamp;
    [SerializeField] private RectTransform particleRoot;
    [SerializeField] private Color particleColor = new(0.639f, 0.141f, 0.141f);

    private bool isDefeated;
    private bool isSelected;
    private bool isLocked;
    private float bodyFrom = IdleDrop;
    private float bodyTarget = IdleDrop;
    private float moveTime = MoveDuration;
    private float impactOffset;
    private MenuButtonFeedback feedback;
    private CanvasGroup highlightGroup;
    private Image stampImage;

    public BossUIDataSO BossUIData => bossUIData;
    public bool IsAvailable => !isDefeated && bossUIData != null;

    public event Action<BossCardUI> OnSelected;

    private void Awake()
    {
        if (bossCard != null)
            bossCard.onClick.AddListener(HandleOnSelect);

        feedback = MenuButtonFeedback.Attach(bossCard);
        if (selectedHighlight != null)
            highlightGroup = selectedHighlight.GetComponent<CanvasGroup>();
        if (stamp != null)
            stampImage = stamp.GetComponent<Image>();

        Init();
        RefreshVisualState();
    }

    private void OnEnable()
    {
        RefreshVisualState();
    }

    private void OnDestroy()
    {
        if (bossCard != null)
            bossCard.onClick.RemoveListener(HandleOnSelect);
    }

    private void Update()
    {
        if (body == null)
            return;

        if (moveTime < MoveDuration)
            moveTime += Time.unscaledDeltaTime;

        float t = 1f - Mathf.Pow(1f - Mathf.Clamp01(moveTime / MoveDuration), 3f);
        body.anchoredPosition = new Vector2(0f, Mathf.Lerp(bodyFrom, bodyTarget, t) + impactOffset);

        if (highlightGroup != null && isSelected)
        {
            float breath = 0.5f - 0.5f * Mathf.Cos(Time.unscaledTime * Mathf.PI * 2f / BreathPeriod);
            highlightGroup.alpha = isLocked ? 0.6f : Mathf.Lerp(0.3f, 0.78f, breath);
        }
    }

    public void Init()
    {
        if (bossUIData == null)
        {
            Debug.LogError("BossUIDataSO가 연결되지 않았습니다.", this);
            return;
        }

        if (bossName != null)
            bossName.sprite = bossUIData.BossNameSprite;

        if (bossDescription != null)
            bossDescription.SetText(bossUIData.BossDescription);

        if (bossImage != null)
        {
            bossImage.sprite = bossPortraitOverride != null
                ? bossPortraitOverride
                : bossUIData.BossPortrait;
            FitPortrait();
        }
    }

    // 픽셀 초상은 화면에서 정수 배율이 되도록 크기를 잡는다. 1배도 안 들어가면 비율만 지켜 줄인다.
    private void FitPortrait()
    {
        Sprite sprite = bossImage.sprite;
        if (sprite == null || artBox == null)
            return;

        Vector2 box = artBox.rect.size * groupScale;
        Vector2 size = sprite.rect.size;
        int scale = Mathf.FloorToInt(Mathf.Min(box.x / size.x, box.y / size.y));
        RectTransform rect = bossImage.rectTransform;

        if (scale >= 1)
        {
            bossImage.preserveAspect = false;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size * scale / groupScale;
            return;
        }

        bossImage.preserveAspect = true;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private void HandleOnSelect()
    {
        if (!IsAvailable || isLocked)
            return;

        OnSelected?.Invoke(this);
    }

    public void SetSelected(bool selected)
    {
        if (isSelected == selected && moveTime >= MoveDuration)
        {
            RefreshVisualState();
            return;
        }

        isSelected = selected;
        StartMove(selected ? SelectedLift : IdleDrop);
        RefreshVisualState();
    }

    public void SetDefeated(bool defeated)
    {
        isDefeated = defeated;

        if (isDefeated)
            isSelected = false;

        RefreshVisualState();
    }

    // 확정 전 상태로 되돌린다(화면을 다시 열 때).
    public void ResetPresentation()
    {
        StopAllCoroutines();
        isLocked = false;
        impactOffset = 0f;

        if (stamp != null)
            stamp.gameObject.SetActive(false);
        if (particleRoot != null)
            foreach (Transform child in particleRoot)
                Destroy(child.gameObject);
        if (selectionLabel != null)
            selectionLabel.SetText("선택됨");

        RefreshVisualState();
    }

    // 다른 카드가 확정되면 흐리게 물러난다.
    public void SetLockedOut()
    {
        isLocked = true;
        RefreshVisualState();
    }

    // 이 카드로 도전을 확정: 인장이 찍히고 먹물이 튄다.
    public void PlayConfirm()
    {
        isLocked = true;
        if (selectionLabel != null)
            selectionLabel.SetText("확정됨");

        RefreshVisualState();
        StartCoroutine(StampRoutine());
        StartCoroutine(ImpactRoutine());
        StartCoroutine(ParticleRoutine());
    }

    private void StartMove(float target)
    {
        bodyFrom = body != null ? body.anchoredPosition.y - impactOffset : 0f;
        bodyTarget = target;
        moveTime = 0f;
    }

    private void RefreshVisualState()
    {
        feedback?.SetAvailable(IsAvailable && !isLocked);

        if (selectedHighlight != null)
            selectedHighlight.SetActive(isSelected);

        if (selectionLabelGroup != null)
            selectionLabelGroup.alpha = isSelected ? 1f : 0f;

        if (bossDefeatedImage != null && isActiveAndEnabled)
            bossDefeatedImage.SetActive(isDefeated);

        if (dim != null)
        {
            float alpha = isDefeated ? defeatedDimAlpha : (isSelected ? 0f : idleDimAlpha);
            dim.color = new Color(dim.color.r, dim.color.g, dim.color.b, alpha);
        }

        if (cardGroup != null)
            cardGroup.alpha = isLocked && !isSelected ? lockedOutAlpha : 1f;
    }

    private IEnumerator StampRoutine()
    {
        if (stamp == null)
            yield break;

        stamp.gameObject.SetActive(true);
        const float duration = 0.43f;
        for (float time = 0f; time < duration; time += Time.unscaledDeltaTime)
        {
            ApplyStamp(time / duration);
            yield return null;
        }

        ApplyStamp(1f);
    }

    // 시안 keyframes: 0% 2.4배 -19° 투명 → 45% 0.87배 -9° → 70% 1.08배 → 100% 1배, 불투명도 0.92
    private void ApplyStamp(float t)
    {
        float scale, angle, alpha;
        if (t < 0.45f)
        {
            float k = Ease(t / 0.45f);
            scale = Mathf.Lerp(2.4f, 0.87f, k);
            angle = Mathf.Lerp(-19f, -9f, k);
            alpha = k;
        }
        else if (t < 0.7f)
        {
            scale = Mathf.Lerp(0.87f, 1.08f, Ease((t - 0.45f) / 0.25f));
            angle = -9f;
            alpha = 1f;
        }
        else
        {
            float k = Ease((t - 0.7f) / 0.3f);
            scale = Mathf.Lerp(1.08f, 1f, k);
            angle = -9f;
            alpha = Mathf.Lerp(1f, 0.92f, k);
        }

        stamp.localScale = Vector3.one * scale;
        stamp.localRotation = Quaternion.Euler(0f, 0f, angle);
        if (stampImage != null)
            stampImage.color = new Color(1f, 1f, 1f, alpha);
    }

    // 인장이 내려찍히는 순간 종이가 살짝 눌렸다 돌아온다(0.19초 뒤, 0.3초).
    private IEnumerator ImpactRoutine()
    {
        yield return new WaitForSecondsRealtime(0.19f);
        const float duration = 0.3f;
        for (float time = 0f; time < duration; time += Time.unscaledDeltaTime)
        {
            float t = time / duration;
            impactOffset = t < 0.3f ? Mathf.Lerp(0f, -3f, t / 0.3f)
                : t < 0.6f ? Mathf.Lerp(-3f, 1f, (t - 0.3f) / 0.3f)
                : Mathf.Lerp(1f, 0f, (t - 0.6f) / 0.4f);
            yield return null;
        }

        impactOffset = 0f;
    }

    private IEnumerator ParticleRoutine()
    {
        if (particleRoot == null)
            yield break;

        const int count = 12;
        var flecks = new RectTransform[count];
        var images = new Image[count];
        var targets = new Vector2[count];
        for (int i = 0; i < count; i++)
        {
            var go = new GameObject("Fleck", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            flecks[i] = (RectTransform)go.transform;
            flecks[i].SetParent(particleRoot, false);
            flecks[i].sizeDelta = new Vector2(5f, 5f);
            images[i] = go.GetComponent<Image>();
            images[i].raycastTarget = false;
            images[i].color = new Color(particleColor.r, particleColor.g, particleColor.b, 0f);
            float angle = i * Mathf.PI * 2f / count;
            float radius = 24f + (i % 4) * 9f;
            targets[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
        }

        yield return new WaitForSecondsRealtime(0.2f);
        const float duration = 0.55f;
        for (float time = 0f; time < duration; time += Time.unscaledDeltaTime)
        {
            float t = time / duration;
            float k = 1f - Mathf.Pow(1f - t, 2f);
            float alpha = t < 0.15f ? t / 0.15f * 0.8f : Mathf.Lerp(0.8f, 0f, (t - 0.15f) / 0.85f);
            for (int i = 0; i < count; i++)
            {
                flecks[i].anchoredPosition = targets[i] * k;
                flecks[i].localScale = Vector3.one * Mathf.Lerp(1f, 0.2f, k);
                images[i].color = new Color(particleColor.r, particleColor.g, particleColor.b, alpha);
            }
            yield return null;
        }

        foreach (RectTransform fleck in flecks)
            Destroy(fleck.gameObject);
    }

    private static float Ease(float t) => 1f - Mathf.Pow(1f - Mathf.Clamp01(t), 2f);
}
