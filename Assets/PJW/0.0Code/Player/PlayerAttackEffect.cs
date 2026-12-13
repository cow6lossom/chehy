using System.Collections;
using Tyu.Scripts.SO;
using UnityEngine;

/// <summary>
/// 별도 프리팹 없이 플레이어 공격 방향에 검광과 불꽃을 생성한다.
/// </summary>
public sealed class PlayerAttackEffect : MonoBehaviour
{
    private const int ArcPoints = 18;

    public static void Play(Transform attackTransform, AttackSettingSO attackData)
    {
        if (attackTransform == null || attackData == null)
            return;

        GameObject effectObject = new("Player Slash Effect");
        effectObject.transform.SetPositionAndRotation(attackTransform.position, attackTransform.rotation);

        PlayerAttackEffect effect = effectObject.AddComponent<PlayerAttackEffect>();
        effect.CreateSlash(Mathf.Max(0.9f, attackData.Size.magnitude * 0.72f));
        effect.CreateSparks();
    }

    private void CreateSlash(float radius)
    {
        LineRenderer line = gameObject.AddComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.positionCount = ArcPoints;
        line.numCapVertices = 4;
        line.numCornerVertices = 3;
        line.startWidth = 0.18f;
        line.endWidth = 0.035f;
        line.sortingOrder = 120;
        line.material = new Material(Shader.Find("Sprites/Default"));

        Gradient gradient = new();
        gradient.SetKeys(
            new[]
            {
                new GradientColorKey(new Color(1f, 0.2f, 0.12f), 0f),
                new GradientColorKey(Color.white, 0.52f),
                new GradientColorKey(new Color(1f, 0.08f, 0.03f), 1f)
            },
            new[]
            {
                new GradientAlphaKey(0.05f, 0f),
                new GradientAlphaKey(1f, 0.25f),
                new GradientAlphaKey(0f, 1f)
            });
        line.colorGradient = gradient;

        for (int i = 0; i < ArcPoints; i++)
        {
            float t = i / (ArcPoints - 1f);
            float angle = Mathf.Lerp(-62f, 62f, t) * Mathf.Deg2Rad;
            float taperedRadius = radius * Mathf.Lerp(0.72f, 1f, Mathf.Sin(t * Mathf.PI));
            line.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * taperedRadius);
        }

        StartCoroutine(FadeAndDestroy(line));
    }

    private void CreateSparks()
    {
        ParticleSystem particles = gameObject.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = particles.main;
        main.duration = 0.2f;
        main.loop = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.12f, 0.3f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(2.5f, 6f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.035f, 0.11f);
        main.startColor = new ParticleSystem.MinMaxGradient(Color.white, new Color(1f, 0.12f, 0.03f));
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.enabled = false;

        ParticleSystem.ShapeModule shape = particles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 22f;
        shape.radius = 0.08f;

        ParticleSystemRenderer renderer = particles.GetComponent<ParticleSystemRenderer>();
        renderer.sortingOrder = 121;
        renderer.material = new Material(Shader.Find("Sprites/Default"));
        particles.Emit(14);
    }

    private IEnumerator FadeAndDestroy(LineRenderer line)
    {
        const float lifetime = 0.22f;
        float elapsed = 0f;
        float startWidth = line.startWidth;

        while (elapsed < lifetime)
        {
            elapsed += Time.unscaledDeltaTime;
            float remaining = 1f - Mathf.Clamp01(elapsed / lifetime);
            line.startWidth = startWidth * remaining;
            line.endWidth = 0.035f * remaining;
            transform.localScale = Vector3.one * Mathf.Lerp(0.82f, 1.18f, 1f - remaining);
            yield return null;
        }

        Destroy(gameObject);
    }
}
