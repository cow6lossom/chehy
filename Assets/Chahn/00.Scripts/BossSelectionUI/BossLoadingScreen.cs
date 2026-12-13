using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 보스 확정 뒤 전투 씬으로 넘어가는 동안 보스 이름과 먹 원상 로딩을 보여 주는 화면.
/// 씬이 바뀌어도 유지되며, 새 씬의 첫 프레임 뒤에 걷힌다.
/// </summary>
public sealed class BossLoadingScreen : MonoBehaviour
{
    [Serializable]
    public sealed class Settings
    {
        public TMP_FontAsset font;
        [Tooltip("먹 원상 로딩 프레임(왼쪽 위부터 순서대로)")]
        public Sprite[] loaderFrames;
        [Min(1f)] public float loaderFps = 20f;
        [Tooltip("로딩 스프라이트 정수 배율(화면 픽셀 기준)")]
        [Min(1)] public int loaderScale = 3;
        public Color background = new(0.075f, 0.075f, 0.075f);
        public Color nameColor = new(0.843f, 0.820f, 0.800f);
        public Color labelColor = new(0.745f, 0.694f, 0.643f);
        [Min(0f)] public float fadeIn = 0.28f;
        [Tooltip("로딩 화면을 최소한 이만큼 보여 준 뒤 씬을 바꾼다")]
        [Min(0f)] public float minimumDuration = 1.5f;
        [Min(0f)] public float fadeOut = 0.24f;
    }

    private const int SortingOrder = 32000;

    private Settings settings;
    private Action loadScene;
    private CanvasGroup group;
    private Image loader;

    public static bool IsShowing { get; private set; }

    public static bool Show(string bossName, Action loadScene, Settings settings)
    {
        if (IsShowing || loadScene == null || settings == null)
            return false;

        IsShowing = true;
        var go = new GameObject("Boss Loading Screen");
        DontDestroyOnLoad(go);
        var screen = go.AddComponent<BossLoadingScreen>();
        screen.settings = settings;
        screen.loadScene = loadScene;
        screen.Build(bossName);
        screen.StartCoroutine(screen.Run());
        return true;
    }

    private void OnDestroy()
    {
        IsShowing = false;
    }

    private void Build(string bossName)
    {
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = SortingOrder;
        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        gameObject.AddComponent<GraphicRaycaster>();
        group = gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;

        var background = Create<Image>("Background", transform);
        Stretch(background.rectTransform);
        background.color = settings.background;

        // 시안: 이름은 화면 위에서 46%, 로딩은 아래에서 9%
        var title = Create<TextMeshProUGUI>("BossName", transform);
        Place(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 1080f * 0.04f), new Vector2(1600f, 140f));
        Style(title, bossName, 94f);
        title.color = settings.nameColor;

        loader = Create<Image>("Loader", transform);
        Vector2 loaderSize = settings.loaderFrames != null && settings.loaderFrames.Length > 0
            ? settings.loaderFrames[0].rect.size * settings.loaderScale
            : new Vector2(96f, 96f);
        Place(loader.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 117f + loaderSize.y / 2f), loaderSize);
        loader.raycastTarget = false;
        if (settings.loaderFrames != null && settings.loaderFrames.Length > 0)
            loader.sprite = settings.loaderFrames[0];

        var label = Create<TextMeshProUGUI>("Label", transform);
        Place(label.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 107f), new Vector2(400f, 30f));
        Style(label, "Loading...", 20f);
        label.color = settings.labelColor;
    }

    private IEnumerator Run()
    {
        float start = Time.unscaledTime;
        yield return Fade(0f, 1f, settings.fadeIn);

        while (Time.unscaledTime - start < settings.minimumDuration)
        {
            Animate(Time.unscaledTime - start);
            yield return null;
        }

        loadScene();

        // 새 씬의 Awake·Start가 돈 다음 걷는다.
        yield return null;
        yield return null;
        yield return Fade(1f, 0f, settings.fadeOut);
        Destroy(gameObject);
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        float start = Time.unscaledTime;
        for (float time = 0f; time < duration; time = Time.unscaledTime - start)
        {
            group.alpha = Mathf.Lerp(from, to, time / duration);
            Animate(Time.unscaledTime);
            yield return null;
        }

        group.alpha = to;
    }

    private void Animate(float time)
    {
        Sprite[] frames = settings.loaderFrames;
        if (loader == null || frames == null || frames.Length == 0)
            return;

        loader.sprite = frames[Mathf.FloorToInt(time * settings.loaderFps) % frames.Length];
    }

    private void Style(TextMeshProUGUI text, string value, float size)
    {
        text.font = settings.font;
        text.fontSize = size;
        text.alignment = TextAlignmentOptions.Center;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.raycastTarget = false;
        text.SetText(value);
    }

    private static T Create<T>(string name, Transform parent) where T : Component
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.AddComponent<T>();
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }
}
