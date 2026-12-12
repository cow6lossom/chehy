using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class TitleMenuUI : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;

    [Header("Title Intro")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Sprite introStillSprite;
    [SerializeField] private Sprite introImpactSprite;
    [SerializeField] private RectTransform presentationRoot;
    [SerializeField, Min(0f)] private float introHoldDuration = 2f;
    [SerializeField, Min(0f)] private float shakeDuration = 0.35f;
    [SerializeField] private Vector2 shakeOffset = new(-22f, -14f);
    [SerializeField, Min(0f)] private float shakeJitter = 4f;

    [Header("New Game")]
    [SerializeField] private BossProgressSO bossProgress;
    [SerializeField] private string tutorialSceneName;
    [SerializeField] private Sprite[] openingSlides;

    private const float SlideHoldDuration = 1f;
    private const float SlideFadeDuration = 0.35f;

    private bool startingGame;
    private Vector2 presentationStartPosition;

    private void Awake()
    {
        if (presentationRoot != null)
            presentationStartPosition = presentationRoot.anchoredPosition;

        SetMenuVisible(false);

        if (backgroundImage != null && introStillSprite != null)
            backgroundImage.sprite = introStillSprite;

        if (startButton != null)
            startButton.onClick.AddListener(StartGame);

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);

        StartCoroutine(PlayTitleIntro());
    }

    private void OnDestroy()
    {
        if (startButton != null)
            startButton.onClick.RemoveListener(StartGame);

        if (quitButton != null)
            quitButton.onClick.RemoveListener(QuitGame);
    }

    private void StartGame()
    {
        if (startingGame || string.IsNullOrWhiteSpace(tutorialSceneName))
            return;

        startingGame = true;
        startButton.interactable = false;
        if (quitButton != null)
            quitButton.interactable = false;

        bossProgress?.ResetProgress();
        StartCoroutine(PlayOpening());
    }

    private IEnumerator PlayTitleIntro()
    {
        yield return new WaitForSecondsRealtime(introHoldDuration);

        if (backgroundImage != null && introImpactSprite != null)
            backgroundImage.sprite = introImpactSprite;

        yield return ShakePresentation();
        SetMenuVisible(true);
    }

    private IEnumerator ShakePresentation()
    {
        if (presentationRoot == null || shakeDuration <= 0f)
            yield break;

        for (float elapsed = 0f; elapsed < shakeDuration; elapsed += Time.unscaledDeltaTime)
        {
            float progress = Mathf.Clamp01(elapsed / shakeDuration);
            float remaining = 1f - progress;
            float recovery = Mathf.SmoothStep(0f, 1f, progress);
            Vector2 impact = Vector2.Lerp(shakeOffset, Vector2.zero, recovery);
            Vector2 jitter = new Vector2(
                Mathf.Sin(elapsed * 62f),
                Mathf.Cos(elapsed * 47f)) * (shakeJitter * remaining);

            presentationRoot.anchoredPosition = presentationStartPosition + impact + jitter;
            yield return null;
        }

        presentationRoot.anchoredPosition = presentationStartPosition;
    }

    private void SetMenuVisible(bool visible)
    {
        SetButtonVisible(startButton, visible);
        SetButtonVisible(quitButton, visible);
    }

    private static void SetButtonVisible(Button button, bool visible)
    {
        if (button == null)
            return;

        button.interactable = visible;
        button.gameObject.SetActive(visible);
    }

    private IEnumerator PlayOpening()
    {
        if (openingSlides != null && openingSlides.Length > 0)
        {
            Image backdrop = CreateFullscreenImage("Opening Backdrop", transform);
            backdrop.color = Color.black;

            Image slide = CreateFullscreenImage("Opening Slide", backdrop.transform);
            slide.preserveAspect = true;
            slide.raycastTarget = false;
            slide.color = new Color(1f, 1f, 1f, 0f);

            foreach (Sprite sprite in openingSlides)
            {
                if (sprite == null)
                    continue;

                slide.sprite = sprite;
                yield return FadeSlide(slide, 1f);
                yield return new WaitForSecondsRealtime(SlideHoldDuration);
                yield return FadeSlide(slide, 0f);
            }
        }

        SceneManager.LoadScene(tutorialSceneName);
    }

    private static Image CreateFullscreenImage(string objectName, Transform parent)
    {
        GameObject imageObject = new(objectName, typeof(RectTransform), typeof(Image));
        RectTransform rect = (RectTransform)imageObject.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return imageObject.GetComponent<Image>();
    }

    private static IEnumerator FadeSlide(Image slide, float targetAlpha)
    {
        Color color = slide.color;
        float startAlpha = color.a;
        for (float elapsed = 0f; elapsed < SlideFadeDuration; elapsed += Time.unscaledDeltaTime)
        {
            color.a = Mathf.Lerp(startAlpha, targetAlpha, elapsed / SlideFadeDuration);
            slide.color = color;
            yield return null;
        }

        color.a = targetAlpha;
        slide.color = color;
    }

    private void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        Debug.Log("빌드에서는 게임이 종료됩니다.", this);
#endif
    }
}
