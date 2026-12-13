using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// 타이틀을 뺀 게임 씬의 ESC 메뉴. 열려 있는 동안 시간과 플레이어 조작을 멈추고, 닫으면 연 직전 상태로 되돌린다.
/// </summary>
public sealed class PauseMenuUI : MonoBehaviour
{
    [Header("View")]
    [SerializeField] private GameObject menuRoot;
    [SerializeField] private CanvasGroup menuGroup;
    [SerializeField] private RectTransform buttonColumn;

    [Header("Buttons")]
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button quitButton;

    [Header("Settings")]
    [SerializeField] private TitleSettingsUI settings;

    [Header("Main Menu")]
    [SerializeField] private string titleSceneName = "TitleScene(0)";
    [SerializeField, Min(0f)] private float titleFadeDuration = 0.5f;

    [Header("Appear")]
    [SerializeField, Min(0.01f)] private float appearDuration = 0.25f;
    [SerializeField] private float appearOffset = 7f;

    private float timeScaleBeforePause = 1f;
    private Input pausedInput;
    private GameObject selectedBeforePause;
    private Vector2 columnRestPosition;
    private float appearTime;
    private int settingsClosedFrame = -1;
    private bool isLeaving;

    public static bool IsPaused { get; private set; }

    private void Awake()
    {
        EnsureEventSystem();

        if (buttonColumn != null)
            columnRestPosition = buttonColumn.anchoredPosition;

        menuRoot.SetActive(false);
        settings.gameObject.SetActive(false);

        settingsButton.onClick.AddListener(OpenSettings);
        mainMenuButton.onClick.AddListener(GoToMainMenu);
        quitButton.onClick.AddListener(QuitGame);
        settings.Closed += HandleSettingsClosed;

        MenuButtonFeedback.AttachToChildren(menuRoot);
    }

    private void EnsureEventSystem()
    {
        if (EventSystem.current != null)
            return;

        GameObject eventSystemObject = new("Pause EventSystem");
        eventSystemObject.transform.SetParent(transform, false);
        eventSystemObject.AddComponent<EventSystem>();
        InputSystemUIInputModule inputModule = eventSystemObject.AddComponent<InputSystemUIInputModule>();
        inputModule.AssignDefaultActions();
    }

    private void OnDestroy()
    {
        settingsButton.onClick.RemoveListener(OpenSettings);
        mainMenuButton.onClick.RemoveListener(GoToMainMenu);
        quitButton.onClick.RemoveListener(QuitGame);
        settings.Closed -= HandleSettingsClosed;

        // 열린 채로 씬이 바뀌어도 시간과 조작이 멈춘 채 남지 않게 한다.
        if (IsPaused)
            Resume();
    }

    private void Update()
    {
        // 히트스톱처럼 다른 연출이 멈춘 사이 시간을 되돌리면, 그 값을 닫을 때 복구할 값으로 삼는다.
        if (IsPaused && Time.timeScale > 0f)
        {
            timeScaleBeforePause = Time.timeScale;
            Time.timeScale = 0f;
        }

        if (IsPaused && appearTime < appearDuration)
        {
            appearTime += Time.unscaledDeltaTime;
            ApplyAppear(Mathf.Clamp01(appearTime / appearDuration));
        }

        if (isLeaving ||
            Keyboard.current == null ||
            !Keyboard.current.escapeKey.wasPressedThisFrame ||
            settingsClosedFrame == Time.frameCount ||
            settings.IsOpen ||
            SceneFadeTransition.IsTransitioning)
        {
            return;
        }

        if (IsPaused)
            Resume();
        else
            Pause();
    }

    public void Pause()
    {
        if (IsPaused)
            return;

        IsPaused = true;
        timeScaleBeforePause = Time.timeScale;
        Time.timeScale = 0f;

        pausedInput = GameSession.Instance != null && GameSession.Instance.player != null
            ? GameSession.Instance.player.InputCompo
            : null;
        if (pausedInput != null && pausedInput.ControlsEnabled)
            pausedInput.SetControlsEnabled(false);
        else
            pausedInput = null;

        selectedBeforePause = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        menuRoot.SetActive(true);
        menuGroup.interactable = true;
        appearTime = 0f;
        ApplyAppear(0f);
        EventSystem.current?.SetSelectedGameObject(settingsButton.gameObject);
    }

    public void Resume()
    {
        if (!IsPaused)
            return;

        if (settings.IsOpen)
            settings.gameObject.SetActive(false);

        menuRoot.SetActive(false);
        IsPaused = false;
        Time.timeScale = timeScaleBeforePause;

        if (pausedInput != null)
            pausedInput.SetControlsEnabled(true);
        pausedInput = null;

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(selectedBeforePause);
    }

    private void OpenSettings()
    {
        menuGroup.interactable = false;
        settings.Open();
    }

    private void HandleSettingsClosed()
    {
        // 설정창을 닫은 ESC가 같은 프레임에 메뉴까지 닫지 않게 한다.
        settingsClosedFrame = Time.frameCount;
        menuGroup.interactable = true;
        EventSystem.current?.SetSelectedGameObject(settingsButton.gameObject);
    }

    // 진행 중인 판을 끝내고 처음 켰을 때의 타이틀로 돌아간다. 음량·튜토리얼 기록은 PlayerPrefs에 남는다.
    private void GoToMainMenu()
    {
        if (isLeaving)
            return;

        isLeaving = true;
        Resume();
        Time.timeScale = 1f;

        if (!SceneFadeTransition.LoadScene(titleSceneName, titleFadeDuration, titleFadeDuration, ResetRunBeforeTitle))
            isLeaving = false;
    }

    private static void ResetRunBeforeTitle()
    {
        // 전투에 한 번도 들어가지 않은 판(튜토리얼·보스 선택만)은 플레이어가 초기화되지 않아 되돌릴 상태가 없다.
        GameSession session = GameSession.Instance;
        if (session != null && (session.player == null || session.player.SkillCompo != null))
            session.ResetRun();
    }

    private void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        Debug.Log("빌드에서는 게임이 종료됩니다.", this);
#endif
    }

    // 타이틀 모달과 같은 등장: 투명도 0→1, 아래에서 제자리로(ease-out).
    private void ApplyAppear(float t)
    {
        float eased = 1f - (1f - t) * (1f - t) * (1f - t);
        menuGroup.alpha = eased;
        if (buttonColumn != null)
            buttonColumn.anchoredPosition = columnRestPosition + Vector2.down * (appearOffset * (1f - eased));
    }
}
