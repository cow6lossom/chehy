using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public sealed class EndingSceneController : MonoBehaviour
{
    [SerializeField] private Sprite[] endingFrames;
    [SerializeField, Min(0f)] private float frameHoldDuration = 1f;
    [SerializeField, Min(0f)] private float fadeDuration = 0.35f;
    [SerializeField] private string titleSceneName = "TitleScene(0)";

    private Image endingImage;

    private void Awake()
    {
        CreateEndingCanvas();
    }

    private IEnumerator Start()
    {
        if (endingFrames == null || endingFrames.Length == 0 || endingFrames[0] == null)
        {
            LoadTitle();
            yield break;
        }

        endingImage.sprite = endingFrames[0];
        yield return new WaitForSecondsRealtime(frameHoldDuration);

        if (endingFrames.Length > 1 && endingFrames[1] != null)
            endingImage.sprite = endingFrames[1];

        // 교체된 마지막 프레임이 최소 한 번 렌더링된 뒤 검게 페이드합니다.
        yield return null;
        LoadTitle();
    }

    private void CreateEndingCanvas()
    {
        GameObject canvasObject = new(
            "Ending Canvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler));

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject imageObject = new(
            "Ending Image",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));
        imageObject.transform.SetParent(canvasObject.transform, false);

        RectTransform rect = imageObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        endingImage = imageObject.GetComponent<Image>();
        endingImage.color = Color.white;
        endingImage.raycastTarget = false;
        endingImage.preserveAspect = false;
    }

    private void LoadTitle()
    {
        if (!SceneFadeTransition.LoadScene(titleSceneName, fadeDuration, fadeDuration))
            Debug.LogWarning($"엔딩에서 '{titleSceneName}' 씬으로 전환하지 못했습니다.", this);
    }
}
