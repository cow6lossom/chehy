using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 씬이 바뀌어도 유지되는 검정 화면을 생성해 Fade In -> 씬 로드 -> Fade Out을 처리합니다.
/// </summary>
public sealed class SceneFadeTransition : MonoBehaviour
{
    private const int FadeSortingOrder = 32767;

    private CanvasGroup fadeGroup;

    public static bool IsTransitioning { get; private set; }

    public static bool LoadScene(
        int buildIndex,
        float fadeInDuration,
        float fadeOutDuration,
        Action beforeSceneLoad = null)
    {
        return BeginTransition(
            () => SceneManager.LoadScene(buildIndex),
            fadeInDuration,
            fadeOutDuration,
            beforeSceneLoad);
    }

    public static bool LoadScene(
        string sceneName,
        float fadeInDuration,
        float fadeOutDuration,
        Action beforeSceneLoad = null)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
            return false;

        return BeginTransition(
            () => SceneManager.LoadScene(sceneName),
            fadeInDuration,
            fadeOutDuration,
            beforeSceneLoad);
    }

    private static bool BeginTransition(
        Action loadScene,
        float fadeInDuration,
        float fadeOutDuration,
        Action beforeSceneLoad)
    {
        if (IsTransitioning || loadScene == null)
            return false;

        IsTransitioning = true;

        GameObject transitionObject = new("Scene Fade Transition");
        DontDestroyOnLoad(transitionObject);

        SceneFadeTransition transition =
            transitionObject.AddComponent<SceneFadeTransition>();

        transition.CreateFadePanel();
        transition.StartCoroutine(transition.RunTransition(
            loadScene,
            beforeSceneLoad,
            Mathf.Max(0f, fadeInDuration),
            Mathf.Max(0f, fadeOutDuration)));

        return true;
    }

    private void CreateFadePanel()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = FadeSortingOrder;

        gameObject.AddComponent<CanvasScaler>();
        gameObject.AddComponent<GraphicRaycaster>();

        fadeGroup = gameObject.AddComponent<CanvasGroup>();
        fadeGroup.alpha = 0f;
        fadeGroup.blocksRaycasts = true;
        fadeGroup.interactable = false;

        GameObject panel = new("Black Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(transform, false);

        RectTransform rectTransform = panel.GetComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;

        Image image = panel.GetComponent<Image>();
        image.color = Color.black;
        image.raycastTarget = true;
    }

    private IEnumerator RunTransition(
        Action loadScene,
        Action beforeSceneLoad,
        float fadeInDuration,
        float fadeOutDuration)
    {
        yield return FadeTo(1f, fadeInDuration);

        beforeSceneLoad?.Invoke();
        loadScene.Invoke();

        // 새 씬의 Awake/OnEnable/Start와 StageSceneContext 초기화가 진행될 시간을 확보합니다.
        yield return null;
        yield return null;

        yield return FadeTo(0f, fadeOutDuration);

        IsTransitioning = false;
        Destroy(gameObject);
    }

    private IEnumerator FadeTo(float targetAlpha, float duration)
    {
        if (fadeGroup == null)
            yield break;

        float startAlpha = fadeGroup.alpha;
        if (duration <= 0f)
        {
            fadeGroup.alpha = targetAlpha;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            fadeGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                Mathf.Clamp01(elapsed / duration));
            yield return null;
        }

        fadeGroup.alpha = targetAlpha;
    }

    private void OnDestroy()
    {
        IsTransitioning = false;
    }
}
