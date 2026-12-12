using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class BossCardUI : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private BossUIDataSO bossUIData;
    

    [Header("UI")]
    [SerializeField] private Button bossCard;
    [SerializeField] private Image bossImage;
    [SerializeField] private TextMeshProUGUI bossName;
    [SerializeField] private TextMeshProUGUI bossDescription;
    [SerializeField] private GameObject bossDefeatedImage; 
    [SerializeField] private GameObject selectedHighlight;

    private bool isDefeated;
    private bool isSelected;
    private MenuButtonFeedback feedback;
    private Image secondaryPortrait;
    
    public BossUIDataSO BossUIData => bossUIData;

    public event Action<BossCardUI> OnSelected;

    private void Awake()
    {
        if (bossCard != null)
            bossCard.onClick.AddListener(HandleOnSelect);

        feedback = MenuButtonFeedback.Attach(bossCard);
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

    public void Init()
    {
        if (bossUIData == null)
        {
            Debug.LogError("BossUIDataSO가 연결되지 않았습니다.", this);
            return;
        }

        if (bossName != null)
            bossName.SetText(bossUIData.BossName);

        if (bossDescription != null)
            bossDescription.SetText(bossUIData.BossDescription);

        if (bossImage != null)
        {
            bossImage.sprite = bossUIData.BossPortrait;
            bossImage.preserveAspect = true;
            SetSecondaryPortrait();
        }
    }

    private void SetSecondaryPortrait()
    {
        if (bossUIData.SecondaryPortrait == null)
            return;

        if (secondaryPortrait == null)
        {
            RectTransform first = bossImage.rectTransform;
            secondaryPortrait = new GameObject("Secondary Boss Portrait", typeof(RectTransform), typeof(Image))
                .GetComponent<Image>();
            RectTransform second = secondaryPortrait.rectTransform;
            second.SetParent(first.parent, false);
            second.SetSiblingIndex(first.GetSiblingIndex() + 1);
            second.anchorMin = first.anchorMin;
            second.anchorMax = first.anchorMax;
            second.pivot = first.pivot;
            Vector2 center = first.anchoredPosition;
            Vector2 size = first.sizeDelta;
            Vector2 offset = Vector2.right * (size.x * 0.25f);
            first.sizeDelta = second.sizeDelta = new Vector2(size.x * 0.5f, size.y);
            first.anchoredPosition = center - offset;
            second.anchoredPosition = center + offset;
            secondaryPortrait.preserveAspect = true;
            secondaryPortrait.raycastTarget = false;
        }

        secondaryPortrait.sprite = bossUIData.SecondaryPortrait;
    }

    private void HandleOnSelect()
    {
        if (isDefeated || bossUIData == null)
            return;

        OnSelected?.Invoke(this);
    }

    public void SetSelected(bool selected)
    {
        isSelected = selected;
        RefreshVisualState();
    }

    public void SetDefeated(bool defeated)
    {
        isDefeated = defeated;

        if (isDefeated)
            isSelected = false;

        RefreshVisualState();
    }

    private void RefreshVisualState()
    {
        feedback?.SetAvailable(!isDefeated && bossUIData != null);

        if (selectedHighlight != null)
            selectedHighlight.SetActive(isSelected);

        if (bossDefeatedImage != null && isActiveAndEnabled)
            bossDefeatedImage.SetActive(isDefeated);
    }
}
