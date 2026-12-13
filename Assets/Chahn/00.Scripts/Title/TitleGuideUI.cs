using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// 타이틀의 조작 안내 두루마리. 페이지마다 제목, 시연 프레임, 설명을 보여 준다.
/// </summary>
public sealed class TitleGuideUI : MonoBehaviour
{
    [Serializable]
    private sealed class GuidePage
    {
        public string title;
        [TextArea] public string description;
        public Sprite[] frames;
        [Tooltip("프레임별 표시 시간(초). 비어 있으면 0.07초.")]
        public float[] frameDurations;
    }

    private const float DefaultFrameDuration = 0.07f;
    private const float DisabledArrowAlpha = 0.27f;

    [SerializeField] private GuidePage[] pages;

    [Header("View")]
    [SerializeField] private CanvasGroup guideGroup;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text countText;
    [SerializeField] private Image demoImage;

    [Header("Controls")]
    [SerializeField] private Button prevButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Button[] dotButtons;
    [SerializeField] private Image[] dotFills;
    [SerializeField] private Color dotColor = new(0.714f, 0.663f, 0.545f);
    [SerializeField] private Color currentDotColor = new(0.302f, 0.376f, 0.286f);

    [Header("Appear")]
    [SerializeField, Min(0.01f)] private float appearDuration = 0.35f;
    [SerializeField] private float appearOffset = 7f;

    private CanvasGroup prevGroup;
    private CanvasGroup nextGroup;
    private RectTransform guideRect;
    private Vector2 guideRestPosition;
    private float appearTime;
    private int page;
    private int frame;
    private float frameTime;

    public event Action Closed;

    public bool IsOpen => gameObject.activeSelf;

    private void Awake()
    {
        prevGroup = prevButton.GetComponent<CanvasGroup>();
        nextGroup = nextButton.GetComponent<CanvasGroup>();
        guideRect = (RectTransform)guideGroup.transform;
        guideRestPosition = guideRect.anchoredPosition;

        prevButton.onClick.AddListener(ShowPrevious);
        nextButton.onClick.AddListener(ShowNext);
        exitButton.onClick.AddListener(Close);
        for (int i = 0; i < dotButtons.Length; i++)
        {
            int index = i;
            dotButtons[i].onClick.AddListener(() => Show(index));
        }

        MenuButtonFeedback.AttachToChildren(gameObject);
    }

    private void OnDestroy()
    {
        prevButton.onClick.RemoveListener(ShowPrevious);
        nextButton.onClick.RemoveListener(ShowNext);
        exitButton.onClick.RemoveListener(Close);
        foreach (Button dot in dotButtons)
            dot.onClick.RemoveAllListeners();
    }

    public void Open()
    {
        gameObject.SetActive(true);
        Show(0);
        appearTime = 0f;
        ApplyAppear(0f);
        EventSystem.current?.SetSelectedGameObject(exitButton.gameObject);
    }

    public void Close()
    {
        if (!IsOpen)
            return;

        demoImage.sprite = null;
        gameObject.SetActive(false);
        Closed?.Invoke();
    }

    private void ShowPrevious() => Show(page - 1);
    private void ShowNext() => Show(page + 1);

    private void Show(int index)
    {
        if (pages == null || pages.Length == 0)
            return;

        page = Mathf.Clamp(index, 0, pages.Length - 1);
        GuidePage current = pages[page];
        titleText.SetText(current.title);
        descriptionText.SetText(current.description);
        countText.SetText($"{page + 1} / {pages.Length}");

        SetArrow(prevButton, prevGroup, page > 0);
        SetArrow(nextButton, nextGroup, page < pages.Length - 1);
        for (int i = 0; i < dotFills.Length; i++)
            dotFills[i].color = i == page ? currentDotColor : dotColor;

        frame = 0;
        frameTime = 0f;
        demoImage.sprite = current.frames != null && current.frames.Length > 0 ? current.frames[0] : null;
    }

    private static void SetArrow(Button arrow, CanvasGroup group, bool available)
    {
        arrow.interactable = available;
        if (group != null)
            group.alpha = available ? 1f : DisabledArrowAlpha;
    }

    private void Update()
    {
        float delta = Time.unscaledDeltaTime;
        if (appearTime < appearDuration)
        {
            appearTime += delta;
            ApplyAppear(Mathf.Clamp01(appearTime / appearDuration));
        }

        if (ReadKeys())
            return;

        AdvanceFrame(delta);
    }

    // Esc로 닫으면 true를 돌려준다(닫힌 뒤에는 프레임을 넘기지 않는다).
    private bool ReadKeys()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return false;

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            Close();
            return true;
        }

        if (keyboard.leftArrowKey.wasPressedThisFrame && page > 0)
            Show(page - 1);
        else if (keyboard.rightArrowKey.wasPressedThisFrame && page < pages.Length - 1)
            Show(page + 1);

        return false;
    }

    private void AdvanceFrame(float delta)
    {
        Sprite[] frames = pages[page].frames;
        if (frames == null || frames.Length < 2)
            return;

        frameTime += delta;
        float duration = FrameDuration(pages[page], frame);
        while (frameTime >= duration)
        {
            frameTime -= duration;
            frame = (frame + 1) % frames.Length;
            duration = FrameDuration(pages[page], frame);
        }
        demoImage.sprite = frames[frame];
    }

    private static float FrameDuration(GuidePage guidePage, int index)
    {
        float[] durations = guidePage.frameDurations;
        return durations != null && index < durations.Length && durations[index] > 0f
            ? durations[index]
            : DefaultFrameDuration;
    }

    // 웹 시안의 ease-out(투명도 0→1, 아래 7px에서 제자리로)과 같은 움직임.
    private void ApplyAppear(float t)
    {
        float eased = 1f - (1f - t) * (1f - t);
        guideGroup.alpha = eased;
        guideRect.anchoredPosition = guideRestPosition + Vector2.down * (appearOffset * (1f - eased));
    }
}
