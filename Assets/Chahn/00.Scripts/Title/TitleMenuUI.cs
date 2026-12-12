using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class TitleMenuUI : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;

    [Header("New Game")]
    [SerializeField] private BossProgressSO bossProgress;
    [SerializeField] private string tutorialSceneName;
    [SerializeField] private Sprite[] openingSlides;

    private const float SlideHoldDuration = 1f;
    private const float SlideFadeDuration = 0.35f;

    private bool startingGame;

    private void Awake()
    {
        if (startButton != null)
            startButton.onClick.AddListener(StartGame);

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);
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
