using System.Collections;
using UnityEngine;

/// <summary>
/// 별도 이펙트 프리팹이 준비되기 전에도 스킬 피드백이 보이도록 만드는 공용 런타임 VFX입니다.
/// 추후 아트 이펙트 프리팹이 완성되면 이 클래스의 호출부만 교체하면 됩니다.
/// </summary>
public static class RuntimeSkillVfx
{
    private static Sprite circleSprite;

    public static Sprite CircleSprite
    {
        get
        {
            if (circleSprite == null)
                circleSprite = CreateCircleSprite();

            return circleSprite;
        }
    }

    public static void PlaySlash(
        MonoBehaviour host,
        Vector3 position,
        Vector2 direction,
        float length,
        Color color)
    {
        if (host == null) return;
        host.StartCoroutine(SlashRoutine(position, direction, length, color));
    }

    public static void PlayParry(MonoBehaviour host, Vector3 position)
    {
        if (host == null) return;
        host.StartCoroutine(BurstRoutine(position, new Color(1f, 0.9f, 0.45f), 1.8f, 0.22f));
    }

    public static void ShowShellAura(MonoBehaviour host, Transform target, float duration)
    {
        if (host == null || target == null) return;
        host.StartCoroutine(AuraRoutine(target, duration));
    }

    public static void PlayRisingLines(MonoBehaviour host, Transform target, float duration)
    {
        if (host == null || target == null) return;
        host.StartCoroutine(RisingLinesRoutine(target, duration));
    }

    private static IEnumerator SlashRoutine(
        Vector3 position,
        Vector2 direction,
        float length,
        Color color)
    {
        GameObject effect = new GameObject("SkillSlashVFX");
        LineRenderer line = effect.AddComponent<LineRenderer>();
        Material material = CreateSpriteMaterial();

        line.material = material;
        line.useWorldSpace = true;
        line.positionCount = 3;
        line.numCapVertices = 4;
        line.startWidth = 0.18f;
        line.endWidth = 0.05f;
        line.startColor = color;
        line.endColor = new Color(color.r, color.g, color.b, 0.15f);
        line.sortingOrder = 30;

        Vector2 forward = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.right;
        Vector2 side = new Vector2(-forward.y, forward.x);
        Vector3 center = position + (Vector3)(forward * length * 0.55f);

        line.SetPosition(0, center - (Vector3)(side * length * 0.45f));
        line.SetPosition(1, center + (Vector3)(forward * 0.2f));
        line.SetPosition(2, center + (Vector3)(side * length * 0.45f));

        const float duration = 0.18f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = 1f - Mathf.Clamp01(elapsed / duration);
            line.startColor = new Color(color.r, color.g, color.b, alpha);
            line.endColor = new Color(color.r, color.g, color.b, alpha * 0.15f);
            yield return null;
        }

        Object.Destroy(effect);
        if (material != null)
            Object.Destroy(material);
    }

    private static IEnumerator BurstRoutine(Vector3 position, Color color, float size, float duration)
    {
        GameObject effect = new GameObject("SkillParryVFX");
        effect.transform.position = position;
        SpriteRenderer renderer = effect.AddComponent<SpriteRenderer>();
        renderer.sprite = CircleSprite;
        renderer.color = color;
        renderer.sortingOrder = 29;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            effect.transform.localScale = Vector3.one * Mathf.Lerp(0.35f, size, t);
            renderer.color = new Color(color.r, color.g, color.b, 1f - t);
            yield return null;
        }

        Object.Destroy(effect);
    }

    private static IEnumerator AuraRoutine(Transform target, float duration)
    {
        GameObject effect = new GameObject("ShellParryAuraVFX");
        effect.transform.SetParent(target, false);
        effect.transform.localPosition = Vector3.zero;

        SpriteRenderer renderer = effect.AddComponent<SpriteRenderer>();
        renderer.sprite = CircleSprite;
        renderer.color = new Color(1f, 0.85f, 0.35f, 0.22f);
        renderer.sortingOrder = 28;

        float elapsed = 0f;
        while (elapsed < duration && target != null)
        {
            elapsed += Time.deltaTime;
            float pulse = 1f + Mathf.Sin(elapsed * 8f) * 0.08f;
            effect.transform.localScale = Vector3.one * (1.7f * pulse);
            yield return null;
        }

        if (effect != null)
            Object.Destroy(effect);
    }

    private static IEnumerator RisingLinesRoutine(Transform target, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration && target != null)
        {
            Vector3 start = target.position + new Vector3(Random.Range(-0.65f, 0.65f), -0.5f, 0f);
            yield return RisingLineRoutine(start);
            elapsed += 0.28f;
        }
    }

    private static IEnumerator RisingLineRoutine(Vector3 start)
    {
        GameObject effect = new GameObject("GinsengRisingVFX");
        LineRenderer line = effect.AddComponent<LineRenderer>();
        Material material = CreateSpriteMaterial();

        line.material = material;
        line.useWorldSpace = true;
        line.positionCount = 2;
        line.startWidth = 0.07f;
        line.endWidth = 0.02f;
        line.startColor = new Color(1f, 0.85f, 0.1f, 0.8f);
        line.endColor = new Color(1f, 1f, 0.55f, 0f);
        line.sortingOrder = 30;

        const float life = 0.28f;
        float elapsed = 0f;
        while (elapsed < life)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / life);
            Vector3 offset = Vector3.up * Mathf.Lerp(0f, 1.3f, t);
            line.SetPosition(0, start + offset);
            line.SetPosition(1, start + offset + Vector3.up * 0.45f);
            yield return null;
        }

        Object.Destroy(effect);
        if (material != null)
            Object.Destroy(material);
    }

    private static Material CreateSpriteMaterial()
    {
        Shader shader = Shader.Find("Sprites/Default");
        return shader != null ? new Material(shader) : null;
    }

    private static Sprite CreateCircleSprite()
    {
        const int size = 32;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "RuntimeSkillCircle",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.HideAndDontSave
        };

        Color[] pixels = new Color[size * size];
        Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
        float radius = size * 0.47f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                float alpha = Mathf.Clamp01((radius - distance) / 3f);
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0f, 0f, size, size),
            new Vector2(0.5f, 0.5f),
            size);
    }
}
