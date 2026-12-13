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

    public void DirectionalWaterWave(MonoBehaviour owner, Vector3 origin, Vector2 direction,
        float radius, float angleDegrees)
    {
        if (owner == null || radius <= 0f)
            return;

        if (direction.sqrMagnitude <= 0.001f)
            direction = Vector2.right;
        direction.Normalize();

        // 판정 범위는 유지하고 물결 연출만 크게 보이도록 확장합니다.
        float visualRadius = radius * 4f;

        const float duration = 0.58f;
        GameObject effect = new GameObject("Grudge FEEL Water Wave");
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(effect, owner.gameObject.scene);
        effect.transform.position = origin;
        effect.transform.rotation = Quaternion.Euler(
            0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
        effect.transform.localScale = Vector3.one * 0.08f;

        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null)
        {
            UnityEngine.Object.Destroy(effect);
            return;
        }

        Material material = new Material(shader) { name = "Runtime Grudge Water Wave" };
        SpriteRenderer sourceRenderer = owner.transform.root.GetComponentInChildren<SpriteRenderer>();
        int sortingLayerId = sourceRenderer != null ? sourceRenderer.sortingLayerID : 0;
        int sortingOrder = sourceRenderer != null ? sourceRenderer.sortingOrder - 2 : 6;

        MMF_Player feedbacks = effect.AddComponent<MMF_Player>();
        feedbacks.AutoInitialization = false;
        feedbacks.AddFeedback(new MMF_Scale
        {
            Mode = MMF_Scale.Modes.ToDestination,
            AnimateScaleTarget = effect.transform,
            AnimateScaleDuration = duration,
            RemapCurveZero = 0f,
            RemapCurveOne = 1f,
            AnimateScaleTweenX = new MMTweenType(
                new AnimationCurve(
                    new Keyframe(0f, 0f, 0f, 4.5f),
                    new Keyframe(0.72f, 1.05f),
                    new Keyframe(1f, 1f)),
                "Water wave spread"),
            UniformScaling = true,
            DestinationScale = Vector3.one
        });

        Color deepWater = new Color(0.04f, 0.56f, 0.68f, 0.8f);
        Color foam = new Color(0.76f, 1f, 1f, 0.95f);
        float clampedAngle = Mathf.Clamp(angleDegrees, 18f, 110f);
        float[] arcRadii = { 0.32f, 0.52f, 0.73f, 0.9f, 1f };
        for (int i = 0; i < arcRadii.Length; i++)
        {
            float width = Mathf.Lerp(0.16f, 0.07f, i / (arcRadii.Length - 1f));
            Color color = Color.Lerp(deepWater, foam, i / (arcRadii.Length - 1f));
            LineRenderer arc = CreateWaterArc(
                effect.transform,
                material,
                sortingLayerId,
                sortingOrder + i,
                visualRadius * arcRadii[i],
                clampedAngle,
                width,
                color,
                i * 0.9f);
            AddLineFade(feedbacks, arc, duration, color);
        }

        int foamCount = Mathf.Clamp(Mathf.RoundToInt(clampedAngle / 7f), 7, 15);
        for (int i = 0; i < foamCount; i++)
        {
            float normalized = foamCount <= 1 ? 0.5f : i / (foamCount - 1f);
            float angle = Mathf.Lerp(-clampedAngle * 0.48f, clampedAngle * 0.48f, normalized);
            float radians = angle * Mathf.Deg2Rad;
            Vector3 rayDirection = new Vector3(Mathf.Cos(radians), Mathf.Sin(radians), 0f);
            float innerRadius = visualRadius * Mathf.Lerp(0.5f, 0.72f, Mathf.PingPong(i * 0.37f, 1f));
            float outerRadius = Mathf.Min(
                visualRadius,
                innerRadius + visualRadius * (0.12f + (i % 3) * 0.035f));

            LineRenderer streak = CreateWaterStreak(
                effect.transform,
                material,
                sortingLayerId,
                sortingOrder + arcRadii.Length + i,
                rayDirection * innerRadius,
                rayDirection * outerRadius,
                0.055f + (i % 2) * 0.025f,
                foam);
            AddLineFade(feedbacks, streak, duration * 0.86f, foam);
        }

        feedbacks.Initialization();
        feedbacks.PlayFeedbacks(origin);
        UnityEngine.Object.Destroy(effect, duration + 0.08f);
        UnityEngine.Object.Destroy(material, duration + 0.1f);
    }

    private static LineRenderer CreateWaterArc(Transform parent, Material material,
        int sortingLayerId, int sortingOrder, float radius, float angleDegrees,
        float width, Color color, float wavePhase)
    {
        GameObject arcObject = new GameObject("Expanding Water Arc");
        arcObject.transform.SetParent(parent, false);
        LineRenderer line = arcObject.AddComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.sharedMaterial = material;
        line.sortingLayerID = sortingLayerId;
        line.sortingOrder = sortingOrder;
        line.numCapVertices = 3;
        line.numCornerVertices = 2;
        line.widthMultiplier = width;
        line.startColor = color;
        line.endColor = color;

        const int points = 31;
        line.positionCount = points;
        for (int i = 0; i < points; i++)
        {
            float progress = i / (points - 1f);
            float angle = Mathf.Lerp(-angleDegrees * 0.5f, angleDegrees * 0.5f, progress) * Mathf.Deg2Rad;
            float wave = Mathf.Sin(progress * Mathf.PI * 5f + wavePhase) * radius * 0.018f;
            float currentRadius = radius + wave;
            line.SetPosition(i, new Vector3(
                Mathf.Cos(angle) * currentRadius,
                Mathf.Sin(angle) * currentRadius,
                0f));
        }

        return line;
    }

    private static LineRenderer CreateWaterStreak(Transform parent, Material material,
        int sortingLayerId, int sortingOrder, Vector3 start, Vector3 end,
        float width, Color color)
    {
        GameObject streakObject = new GameObject("Water Foam Streak");
        streakObject.transform.SetParent(parent, false);
        LineRenderer line = streakObject.AddComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.sharedMaterial = material;
        line.sortingLayerID = sortingLayerId;
        line.sortingOrder = sortingOrder;
        line.numCapVertices = 3;
        line.widthMultiplier = width;
        line.startColor = color;
        line.endColor = color;
        line.positionCount = 3;
        line.SetPosition(0, start);
        line.SetPosition(1, Vector3.Lerp(start, end, 0.55f) + Vector3.up * width * 0.75f);
        line.SetPosition(2, end);
        return line;
    }

    private static void AddLineFade(MMF_Player feedbacks, LineRenderer line,
        float duration, Color color)
    {
        Gradient transparent = new Gradient();
        transparent.SetKeys(
            new[]
            {
                new GradientColorKey(color, 0f),
                new GradientColorKey(color, 1f)
            },
            new[]
            {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(0f, 1f)
            });

        feedbacks.AddFeedback(new MMF_LineRenderer
        {
            TargetLineRenderer = line,
            Mode = MMF_LineRenderer.Modes.OverTime,
            Duration = duration,
            ModifyWidth = true,
            NewWidth = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f)),
            ModifyColor = true,
            NewColor = transparent,
            Transition = new MMTweenType(
                new AnimationCurve(
                    new Keyframe(0f, 0f),
                    new Keyframe(0.5f, 0.12f),
                    new Keyframe(1f, 1f)),
                "Foam fade")
        });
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
