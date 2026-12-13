using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(Button))]
public sealed class MenuButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler, ISelectHandler, ISubmitHandler
{
    [Header("Hover Scale")]
    [SerializeField] private bool enableHoverScale = true;
    [SerializeField, Range(0f, 50f)] private float hoverScalePercent = 4f;
    [SerializeField, Min(0.01f)] private float hoverDuration = 0.16f;

    [Header("Click Shake")]
    [SerializeField] private bool enableClickShake = true;
    [SerializeField, Range(0f, 20f)] private float shakeDegrees = 3f;
    [SerializeField, Min(0.01f)] private float shakeDuration = 0.22f;

    [Header("Press Scale")]
    [SerializeField] private bool enablePressScale = true;
    [SerializeField, Range(0f, 50f)] private float pressScalePercent = 6f;

    private Button button;
    private bool feedbackAvailable = true;
    private bool pressed;
    private bool poseApplied;
    private float hoverTime;
    private float shakeTime;
    private float pressAmount;
    private Vector3 restScale;
    private Quaternion restRotation;

    public static MenuButtonFeedback Attach(Button target)
    {
        if (target == null)
            return null;

        return target.TryGetComponent(out MenuButtonFeedback feedback)
            ? feedback
            : target.gameObject.AddComponent<MenuButtonFeedback>();
    }

    public static void AttachToChildren(GameObject root)
    {
        foreach (Button target in root.GetComponentsInChildren<Button>(true))
            Attach(target);
    }

    public void SetAvailable(bool value) => feedbackAvailable = value;

    private bool CanAnimate => feedbackAvailable && button.isActiveAndEnabled && button.IsInteractable();

    private void Awake() => button = GetComponent<Button>();

    private void OnDisable() => ResetFeedback();

    private void LateUpdate()
    {
        if (!CanAnimate)
        {
            ResetFeedback();
            return;
        }

        float delta = Time.unscaledDeltaTime;
        if (!enableHoverScale)
            hoverTime = 0f;
        if (!enableClickShake)
            shakeTime = 0f;

        pressAmount = enablePressScale
            ? Mathf.MoveTowards(pressAmount, pressed ? 1f : 0f, delta * 18f)
            : 0f;
        if (hoverTime <= 0 && shakeTime <= 0 && pressAmount <= 0)
        {
            RestorePose();
            return;
        }

        if (!poseApplied)
        {
            restScale = transform.localScale;
            restRotation = transform.localRotation;
            poseApplied = true;
        }

        float hoverProgress = 1f - Mathf.Clamp01(hoverTime / Mathf.Max(0.01f, hoverDuration));
        float shakeProgress = 1f - Mathf.Clamp01(shakeTime / Mathf.Max(0.01f, shakeDuration));
        float bounce = hoverTime > 0f ? Mathf.Sin(hoverProgress * Mathf.PI) * hoverScalePercent / 100f : 0f;
        float wobble = Mathf.Sin(shakeProgress * Mathf.PI * 5f) * (1f - shakeProgress) * shakeDegrees;
        transform.localScale = restScale * (1f + bounce - pressScalePercent / 100f * pressAmount);
        transform.localRotation = restRotation * Quaternion.Euler(0f, 0f, wobble);

        hoverTime = Mathf.Max(0, hoverTime - delta);
        shakeTime = Mathf.Max(0, shakeTime - delta);
    }

    public void OnPointerEnter(PointerEventData eventData) => PlayBounce();

    public void OnPointerExit(PointerEventData eventData) => pressed = false;

    public void OnSelect(BaseEventData eventData)
    {
        if (eventData is not PointerEventData)
            PlayBounce();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || !CanAnimate)
            return;

        pressed = enablePressScale;
        if (enableClickShake)
            shakeTime = Mathf.Max(0.01f, shakeDuration);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            pressed = false;
    }

    public void OnSubmit(BaseEventData eventData)
    {
        if (!CanAnimate)
            return;

        if (enablePressScale)
            pressAmount = 1f;
        if (enableClickShake)
            shakeTime = Mathf.Max(0.01f, shakeDuration);
    }

    private void PlayBounce()
    {
        if (CanAnimate && enableHoverScale)
            hoverTime = Mathf.Max(0.01f, hoverDuration);
    }

    private void ResetFeedback()
    {
        pressed = false;
        pressAmount = 0f;
        hoverTime = 0f;
        shakeTime = 0f;
        RestorePose();
    }

    private void RestorePose()
    {
        if (!poseApplied)
            return;

        transform.localScale = restScale;
        transform.localRotation = restRotation;
        poseApplied = false;
    }
}
