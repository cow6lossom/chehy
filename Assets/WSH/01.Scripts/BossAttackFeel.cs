using System;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using UnityEngine;

[Serializable]
public sealed class BossAttackFeel
{
    public static readonly Color Shell = new Color(0.86f, 0.72f, 1f);
    public static readonly Color Water = new Color(0.58f, 0.95f, 1f);

    [SerializeField] private bool showDefaultEffects = true;
    [SerializeField] private MMF_Player extraWarning;
    [SerializeField] private MMF_Player extraImpact;

    private static Sprite warningSprite;
    private static Sprite impactSprite;

    public void Warning(MonoBehaviour owner, Vector3 position, Vector2 size, Color color, float duration)
    {
        Play(owner, position, size, color, duration, true, extraWarning);
    }

    public void Impact(MonoBehaviour owner, Vector3 position, Vector2 size, Color color)
    {
        Play(owner, position, size, color, 0.24f, false, extraImpact);
    }

    private void Play(MonoBehaviour owner, Vector3 position, Vector2 size, Color color,
        float duration, bool warning, MMF_Player extraFeedback)
    {
        if (duration <= 0f)
            return;

        if (extraFeedback != null)
            extraFeedback.PlayFeedbacks(position);

        if (!showDefaultEffects)
            return;

        GameObject effect = new GameObject(warning ? "Boss FEEL Warning" : "Boss FEEL Impact");
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(effect, owner.gameObject.scene);
        effect.transform.position = position;

        GameObject visual = new GameObject("Pixel Ripple");
        visual.transform.SetParent(effect.transform, false);
        visual.transform.localScale = new Vector3(Mathf.Max(0.3f, size.x), Mathf.Max(0.3f, size.y), 1f);
        SpriteRenderer sprite = visual.AddComponent<SpriteRenderer>();
        sprite.sprite = GetSprite(warning);
        sprite.sortingOrder = warning ? -1 : 8;

        Color transparent = new Color(color.r, color.g, color.b, 0f);
        Color visible = new Color(color.r, color.g, color.b, warning ? 0.65f : 0.9f);
        sprite.color = warning ? transparent : visible;

        Gradient fade = new Gradient();
        fade.SetKeys(
            new[] { new GradientColorKey(color, 0f), new GradientColorKey(color, 1f) },
            warning
                ? new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(visible.a, 0.18f),
                    new GradientAlphaKey(visible.a, 0.76f), new GradientAlphaKey(0f, 1f) }
                : new[] { new GradientAlphaKey(visible.a, 0f), new GradientAlphaKey(0f, 1f) });

        MMF_Player feedbacks = effect.AddComponent<MMF_Player>();
        feedbacks.AutoInitialization = false;
        Vector3 startScale = Vector3.one * (warning ? 1.18f : 0.64f);
        effect.transform.localScale = startScale;
        feedbacks.AddFeedback(new MMF_Scale
        {
            Mode = MMF_Scale.Modes.ToDestination,
            AnimateScaleTarget = effect.transform,
            AnimateScaleDuration = duration,
            RemapCurveZero = 0f,
            RemapCurveOne = 1f,
            AnimateScaleTweenX = new MMTweenType(AnimationCurve.EaseInOut(0f, 0f, 1f, 1f), "Ripple progress"),
            UniformScaling = true,
            DestinationScale = Vector3.one * (warning ? 1f : 1.14f)
        });
        feedbacks.AddFeedback(new MMF_SpriteRenderer
        {
            BoundSpriteRenderer = sprite,
            Duration = duration,
            ColorOverTime = fade
        });
        feedbacks.Initialization();
        feedbacks.PlayFeedbacks(position);
        UnityEngine.Object.Destroy(effect, duration + 0.04f);
    }

    private static Sprite GetSprite(bool warning)
    {
        Sprite cached = warning ? warningSprite : impactSprite;
        if (cached != null)
            return cached;

        const int resolution = 40;
        Texture2D texture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };
        Color32[] pixels = new Color32[resolution * resolution];
        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                Vector2 offset = new Vector2(x + 0.5f, y + 0.5f) - Vector2.one * (resolution * 0.5f);
                float distance = offset.magnitude;
                float angle = Mathf.Atan2(offset.y, offset.x);
                bool ring = distance >= 15f && distance <= 17f;
                bool shard = !warning && distance > 17f && distance < 19.5f &&
                    Mathf.Abs(Mathf.Sin(angle * 6f)) < 0.28f;
                if (ring || shard)
                    pixels[y * resolution + x] = new Color32(255, 255, 255, 255);
            }
        }
        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        cached = Sprite.Create(texture, new Rect(0, 0, resolution, resolution), Vector2.one * 0.5f, 34f);
        if (warning)
            warningSprite = cached;
        else
            impactSprite = cached;
        return cached;
    }
}
