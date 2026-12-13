using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// 타이틀의 설정 두루마리. 전체 음량과 화면 모드를 바꾸고 저장한다.
/// </summary>
public sealed class TitleSettingsUI : MonoBehaviour
{
    private const string VolumeKey = "settings.masterVolume";
    private const float DefaultVolume = 1f;

    [Header("View")]
    [SerializeField] private CanvasGroup panelGroup;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Text volumeValueText;

    [Header("Screen Mode")]
    [SerializeField] private Button fullScreenButton;
    [SerializeField] private Button windowedButton;
    [SerializeField] private Image fullScreenFill;
    [SerializeField] private Image windowedFill;
    [SerializeField] private TMP_Text fullScreenLabel;
    [SerializeField] private TMP_Text windowedLabel;
    [SerializeField] private Color selectedFill = new(0.188f, 0.122f, 0.078f);
    [SerializeField] private Color selectedText = new(0.745f, 0.694f, 0.643f);
    [SerializeField] private Color idleFill = new(0f, 0f, 0f, 0f);
    [SerializeField] private Color idleText = new(0.188f, 0.122f, 0.078f);
    [Tooltip("창 모드일 때 화면 해상도 대비 창 크기")]
    [SerializeField, Range(0.3f, 1f)] private float windowedScale = 0.75f;

    [Header("Controls")]
    [SerializeField] private Button exitButton;

    [Header("Appear")]
    [SerializeField, Min(0.01f)] private float appearDuration = 0.35f;
    [SerializeField] private float appearOffset = 7f;

    private RectTransform panelRect;
    private Vector2 panelRestPosition;
    private float appearTime;

    public event Action Closed;

    public bool IsOpen => gameObject.activeSelf;

    // 저장된 음량을 게임 시작 시 적용한다. 화면 모드는 Unity가 스스로 기억한다.
    public static void ApplySavedSettings()
    {
        AudioListener.volume = PlayerPrefs.GetFloat(VolumeKey, DefaultVolume);
    }

    private void Awake()
    {
        panelRect = (RectTransform)panelGroup.transform;
        panelRestPosition = panelRect.anchoredPosition;

        volumeSlider.minValue = 0f;
        volumeSlider.maxValue = 1f;
        volumeSlider.onValueChanged.AddListener(SetVolume);
        fullScreenButton.onClick.AddListener(SetFullScreen);
        windowedButton.onClick.AddListener(SetWindowed);
        exitButton.onClick.AddListener(Close);

        MenuButtonFeedback.AttachToChildren(gameObject);
    }

    private void OnDestroy()
    {
        volumeSlider.onValueChanged.RemoveListener(SetVolume);
        fullScreenButton.onClick.RemoveListener(SetFullScreen);
        windowedButton.onClick.RemoveListener(SetWindowed);
        exitButton.onClick.RemoveListener(Close);
    }

    public void Open()
    {
        GameAudio.Play("Unfolding");
        gameObject.SetActive(true);
        volumeSlider.SetValueWithoutNotify(AudioListener.volume);
        RefreshVolumeText(AudioListener.volume);
        RefreshScreenMode(Screen.fullScreenMode != FullScreenMode.Windowed);

        appearTime = 0f;
        ApplyAppear(0f);
        EventSystem.current?.SetSelectedGameObject(volumeSlider.gameObject);
    }

    public void Close()
    {
        GameAudio.Play("butten");
        if (!IsOpen)
            return;

        PlayerPrefs.Save();
        gameObject.SetActive(false);
        Closed?.Invoke();
    }

    private void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(VolumeKey, value);
        RefreshVolumeText(value);
    }

    private void SetFullScreen()
    {
        GameAudio.Play("butten");
        Resolution display = Screen.currentResolution;
        Screen.SetResolution(display.width, display.height, FullScreenMode.FullScreenWindow);
        RefreshScreenMode(true);
    }

    private void SetWindowed()
    {
        GameAudio.Play("butten");
        Resolution display = Screen.currentResolution;
        int width = Mathf.RoundToInt(display.width * windowedScale);
        Screen.SetResolution(width, Mathf.RoundToInt(width * 9f / 16f), FullScreenMode.Windowed);
        RefreshScreenMode(false);
    }

    private void RefreshVolumeText(float value) =>
        volumeValueText.SetText("{0}%", Mathf.RoundToInt(value * 100f));

    private void RefreshScreenMode(bool fullScreen)
    {
        fullScreenFill.color = fullScreen ? selectedFill : idleFill;
        windowedFill.color = fullScreen ? idleFill : selectedFill;
        fullScreenLabel.color = fullScreen ? selectedText : idleText;
        windowedLabel.color = fullScreen ? idleText : selectedText;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Close();
            return;
        }

        if (appearTime >= appearDuration)
            return;

        appearTime += Time.unscaledDeltaTime;
        ApplyAppear(Mathf.Clamp01(appearTime / appearDuration));
    }

    // 안내창과 같은 등장: 투명도 0→1, 아래 7px에서 제자리로(ease-out).
    private void ApplyAppear(float t)
    {
        float eased = 1f - (1f - t) * (1f - t);
        panelGroup.alpha = eased;
        panelRect.anchoredPosition = panelRestPosition + Vector2.down * (appearOffset * (1f - eased));
    }
}
