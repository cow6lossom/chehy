using System.Collections;
using Chahn._00.Scripts.Tutorial;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class TitleMenuUI : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;

    [Header("Tutorial")]
    [SerializeField] private Button tutorialButton;

    [Header("Settings")]
    [SerializeField] private Button settingsButton;
    [SerializeField] private TitleSettingsUI settings;

    [Tooltip("안내창·설정창이 열려 있는 동안 잠글 타이틀 화면 요소")]
    [SerializeField] private CanvasGroup titleGroup;

    [Header("New Game")]
    [SerializeField] private BossProgressSO bossProgress;
    [SerializeField] private string tutorialSceneName;

    [Header("Opening (튜토리얼을 끝내지 않은 첫 시작에만 재생)")]
    [SerializeField] private Sprite[] openingSlides;
    [SerializeField, Min(0f)] private float openingFadeDuration = 0.35f;
    [SerializeField] private int openingSortingOrder = 500;

    private bool isLeaving;

    private void Awake()
    {
        // 타이틀로 돌아오면 이전 진입 방식을 남기지 않는다.
        TutorialSceneController.RequestEntry(false);

        if (startButton != null)
            startButton.onClick.AddListener(StartGame);

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);

        if (tutorialButton != null)
            tutorialButton.onClick.AddListener(StartTutorial);

        TitleSettingsUI.ApplySavedSettings();
        if (settingsButton != null && settings != null)
        {
            settingsButton.onClick.AddListener(OpenSettings);
            settings.Closed += HandleSettingsClosed;
        }
    }

    private void OnDestroy()
    {
        if (startButton != null)
            startButton.onClick.RemoveListener(StartGame);

        if (quitButton != null)
            quitButton.onClick.RemoveListener(QuitGame);

        if (tutorialButton != null)
            tutorialButton.onClick.RemoveListener(StartTutorial);

        if (settingsButton != null)
            settingsButton.onClick.RemoveListener(OpenSettings);

        if (settings != null)
            settings.Closed -= HandleSettingsClosed;
    }

    public void OpenSettings()
    {
        SetTitleInteractable(false);
        settings.Open();
    }

    private void HandleSettingsClosed()
    {
        SetTitleInteractable(true);
        EventSystem.current?.SetSelectedGameObject(settingsButton.gameObject);
    }

    private void SetTitleInteractable(bool value)
    {
        if (titleGroup != null)
            titleGroup.interactable = value;
    }

    // 튜토리얼을 끝낸 적이 있으면 보스 선택으로 바로, 처음이면 오프닝 → 튜토리얼 순서로 들어간다.
    public void StartGame()
    {
        if (isLeaving || string.IsNullOrWhiteSpace(tutorialSceneName))
            return;

        isLeaving = true;
        GameAudio.Play("BookPullIn");
        bossProgress?.ResetProgress();

        if (TutorialSceneController.HasCompletedTutorial)
        {
            LoadTutorialScene(skipTutorial: true);
            return;
        }

        StartCoroutine(PlayOpeningThenTutorial());
    }

    // 타이틀의 튜토리얼 버튼은 완료 기록과 관계없이 오프닝 없이 튜토리얼을 연다.
    public void StartTutorial()
    {
        if (isLeaving || string.IsNullOrWhiteSpace(tutorialSceneName))
            return;

        isLeaving = true;
        GameAudio.Play("butten");
        bossProgress?.ResetProgress();
        LoadTutorialScene(skipTutorial: false);
    }

    private void LoadTutorialScene(bool skipTutorial)
    {
        TutorialSceneController.RequestEntry(skipTutorial);
        SceneManager.LoadScene(tutorialSceneName);
    }

    private IEnumerator PlayOpeningThenTutorial()
    {
        if (openingSlides != null && openingSlides.Length > 0)
        {
            // 오프닝 동안 타이틀 버튼이 보이거나 눌리지 않게 한다.
            if (titleGroup != null)
            {
                titleGroup.interactable = false;
                titleGroup.blocksRaycasts = false;
                titleGroup.alpha = 0f;
            }

            EventSystem.current?.SetSelectedGameObject(null);
            yield return PlayOpening();
        }

        LoadTutorialScene(skipTutorial: false);
    }

    // 검은 화면 위에 오프닝을 원본 비율로 한 장씩 띄우고, 클릭·Space 한 번에 한 장만 넘긴다.
    private IEnumerator PlayOpening()
    {
        GameObject root = new("Opening", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        // 타이틀 캔버스 안에 넣으면 크기 조정이 적용되지 않으므로 씬 최상위 캔버스로 둔다.
        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = openingSortingOrder;
        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // 바탕은 클릭을 받아 아래 타이틀로 입력이 새지 않게 한다.
        Image backdrop = CreateFullScreenImage(root.transform, "Backdrop");
        backdrop.color = Color.black;
        Image slide = CreateFullScreenImage(root.transform, "Slide");
        slide.preserveAspect = true;
        slide.raycastTarget = false;

        for (int i = 0; i < openingSlides.Length; i++)
        {
            if (i > 0)
                GameAudio.Play("TurnThePage");
            slide.sprite = openingSlides[i];
            slide.enabled = slide.sprite != null;
            yield return FadeImage(slide, 0f, 1f);

            // 화면에 다 뜬 다음 프레임부터 새로 눌린 입력만 받는다.
            yield return null;
            while (!WasAdvancePressed())
                yield return null;

            yield return FadeImage(slide, 1f, 0f);
        }
    }

    private static Image CreateFullScreenImage(Transform parent, string objectName)
    {
        GameObject child = new(objectName, typeof(RectTransform), typeof(Image));
        RectTransform rect = (RectTransform)child.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return child.GetComponent<Image>();
    }

    private IEnumerator FadeImage(Image image, float from, float to)
    {
        Color color = image.color;
        for (float t = 0f; t < openingFadeDuration; t += Time.unscaledDeltaTime)
        {
            color.a = Mathf.Lerp(from, to, t / openingFadeDuration);
            image.color = color;
            yield return null;
        }

        color.a = to;
        image.color = color;
    }

    private static bool WasAdvancePressed()
    {
        return (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) ||
               (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame);
    }

    public void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        Debug.Log("빌드에서는 게임이 종료됩니다.", this);
#endif
    }
}
