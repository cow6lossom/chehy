using System.Collections;
using System.Collections.Generic;
using Tyu.Scripts;
using UnityEngine;

/// <summary>A3 쥐불놀이: 플레이어를 3회 공전하고 최대 3번 피해를 줍니다.</summary>
public sealed class OrbitingSkillProjectile : MonoBehaviour
{
    private static readonly float[] DamageMultipliers = { 0.8f, 1.2f, 2.8f };

    private readonly Dictionary<Component, float> nextHitTimes = new();

    private Transform owner;
    private float baseDamage;
    private float orbitRadius;
    private float hitRadius;
    private float duration;
    private int revolutions;
    private float elapsed;
    private int hitCount;
    private SpriteRenderer spriteRenderer;
    private Material trailMaterial;
    private bool isFinishing;

    public static void Create(
        Transform owner,
        float baseDamage,
        float orbitRadius,
        float hitRadius,
        float duration,
        int revolutions)
    {
        if (owner == null) return;

        GameObject projectile = new GameObject("FireOrbitSkillProjectile");
        OrbitingSkillProjectile controller = projectile.AddComponent<OrbitingSkillProjectile>();
        controller.Initialize(owner, baseDamage, orbitRadius, hitRadius, duration, revolutions);
    }

    private void Initialize(
        Transform newOwner,
        float newBaseDamage,
        float newOrbitRadius,
        float newHitRadius,
        float newDuration,
        int newRevolutions)
    {
        owner = newOwner;
        baseDamage = Mathf.Max(0f, newBaseDamage);
        orbitRadius = Mathf.Max(0.1f, newOrbitRadius);
        hitRadius = Mathf.Max(0.05f, newHitRadius);
        duration = Mathf.Max(0.1f, newDuration);
        revolutions = Mathf.Max(1, newRevolutions);

        spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = RuntimeSkillVfx.CircleSprite;
        spriteRenderer.color = new Color(1f, 0.28f, 0.06f, 1f);
        spriteRenderer.sortingOrder = 30;
        transform.localScale = Vector3.one * 0.55f;

        TrailRenderer trail = gameObject.AddComponent<TrailRenderer>();
        trail.time = 0.45f;
        trail.startWidth = 0.24f;
        trail.endWidth = 0f;
        trail.startColor = new Color(1f, 0.3f, 0.02f, 0.95f);
        trail.endColor = new Color(1f, 0.75f, 0.05f, 0f);
        trail.numCornerVertices = 4;
        trail.numCapVertices = 4;

        Shader shader = Shader.Find("Sprites/Default");
        if (shader != null)
        {
            trailMaterial = new Material(shader);
            trail.material = trailMaterial;
        }
    }

    private void Update()
    {
        if (isFinishing) return;

        if (owner == null)
        {
            Destroy(gameObject);
            return;
        }

        elapsed += Time.deltaTime;
        float normalized = Mathf.Clamp01(elapsed / duration);
        float angle = normalized * revolutions * Mathf.PI * 2f;
        Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * orbitRadius;
        transform.position = owner.position + offset;

        CheckHits();

        if (hitCount >= DamageMultipliers.Length || elapsed >= duration)
            StartCoroutine(FadeAndDestroy());
    }

    private void CheckHits()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, hitRadius);
        foreach (Collider2D hit in hits)
        {
            IDamageable target = hit.GetComponentInParent<IDamageable>();
            if (target == null || target is Player)
                continue;

            Component targetComponent = target as Component;
            if (targetComponent == null)
                continue;

            if (nextHitTimes.TryGetValue(targetComponent, out float nextTime) && Time.time < nextTime)
                continue;

            nextHitTimes[targetComponent] = Time.time + duration / revolutions * 0.6f;
            target.GetDamage(baseDamage * DamageMultipliers[hitCount]);
            hitCount++;

            if (hitCount >= DamageMultipliers.Length)
                return;
        }
    }

    private IEnumerator FadeAndDestroy()
    {
        if (isFinishing) yield break;
        isFinishing = true;

        Color start = spriteRenderer.color;
        const float fadeDuration = 0.25f;
        float fadeElapsed = 0f;
        while (fadeElapsed < fadeDuration)
        {
            fadeElapsed += Time.deltaTime;
            float alpha = 1f - Mathf.Clamp01(fadeElapsed / fadeDuration);
            spriteRenderer.color = new Color(start.r, start.g, start.b, alpha);
            yield return null;
        }

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (trailMaterial != null)
            Destroy(trailMaterial);
    }
}
