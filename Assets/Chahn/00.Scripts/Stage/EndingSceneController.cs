using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed class EndingSceneController : MonoBehaviour
{
    [SerializeField] private Sprite[] endingFrames;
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

        for (int i = 0; i < endingFrames.Length; i++)
        {
            Sprite frame = endingFrames[i];
            if (frame == null)
                continue;

            if (i > 0)
                GameAudio.Play("TurnThePage");

            endingImage.sprite = frame;
            endingImage.enabled = true;
            yield return FadeImage(0f, 1f);

            // 이미지가 완전히 나타난 다음 프레임부터 새 클릭만 받아 한 장씩 넘긴다.
            yield return null;
            while (!WasAdvancePressed())
                yield return null;

            yield return FadeImage(1f, 0f);
        }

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

        GameObject backdropObject = CreateFullScreenImage(canvasObject.transform, "Backdrop");
        Image backdrop = backdropObject.GetComponent<Image>();
        backdrop.color = Color.black;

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
        endingImage.color = new Color(1f, 1f, 1f, 0f);
        endingImage.raycastTarget = false;
        endingImage.preserveAspect = true;
    }

    private IEnumerator FadeImage(float from, float to)
    {
        Color color = endingImage.color;
        for (float elapsed = 0f; elapsed < fadeDuration; elapsed += Time.unscaledDeltaTime)
        {
            color.a = Mathf.Lerp(from, to, elapsed / fadeDuration);
            endingImage.color = color;
            yield return null;
        }

        color.a = to;
        endingImage.color = color;
    }

    private static bool WasAdvancePressed()
    {
        return (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) ||
               (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame);
    }

    private static GameObject CreateFullScreenImage(Transform parent, string objectName)
    {
        GameObject imageObject = new(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        imageObject.transform.SetParent(parent, false);
        RectTransform rect = imageObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return imageObject;
    }

    private void LoadTitle()
    {
        if (!SceneFadeTransition.LoadScene(titleSceneName, fadeDuration, fadeDuration))
            Debug.LogWarning($"엔딩에서 '{titleSceneName}' 씬으로 전환하지 못했습니다.", this);
    }
}
