using System.Collections;
using Tyu.Scripts.Modules;
using UnityEngine;
using WSH._01.Scripts.BootsLotusBoss;
using WSH._01.Scripts.SnailBride.Bachelor;
using SnailBrideController = WSH._01.Scripts.SnailBride.SnailBride;

namespace Chahn._00.Scripts.BattleFeedback
{
    public sealed partial class BossCombatPresentation
    {
        private readonly RaycastHit2D[] knockbackHits = new RaycastHit2D[8];
        private AudioSource impactAudio;
        private AudioClip impactClip;
        private AudioClip parryClip;
        private Sprite bloodPixelSprite;
        private Texture2D bloodPixelTexture;

        private void PauseActor(Transform actor, SpriteRenderer sprite, float duration, Input input = null)
        {
            Animator animator = sprite != null ? sprite.GetComponentInParent<Animator>() : null;
            CombatActorHitStop.Pause(actor, animator, duration, input);
        }

        private void ShowEnemyImpact(Transform actor, SpriteRenderer sprite, float strength, bool lethal = false,
            bool showBlood = true)
        {
            if (sprite == null)
                return;

            Bounds bounds = sprite.bounds;
            Transform source = HealthModule.HitSource;
            Vector2 incoming = source != null
                ? ((Vector2)(bounds.center - source.position)).normalized : Vector2.right;
            if (incoming.sqrMagnitude < 0.001f)
                incoming = Vector2.right;
            Vector3 contact = bounds.center + Vector3.up * bounds.extents.y * 0.18f
                - (Vector3)incoming * Mathf.Min(bounds.extents.x * 0.45f, 0.28f);

            if (lethal)
            {
                PlayImpactSound(false);
                if (showBlood)
                    StartCoroutine(Scatter(contact, new Color(0.94f, 0.035f, 0.075f), 18, false, true, incoming));
                return;
            }

            PauseActor(actor, sprite, 0.1f);
            StartCoroutine(PlayEnemyImpact(sprite, strength, contact, incoming, showBlood));
        }

        private IEnumerator PlayEnemyImpact(SpriteRenderer sprite, float strength, Vector3 contact, Vector2 incoming,
            bool showBlood)
        {
            yield return new WaitForSecondsRealtime(0.1f);
            if (sprite == null || !sprite.gameObject.activeInHierarchy || defeatFreeze != null)
                yield break;

            StartCoroutine(FlashSprite(sprite, Color.white, duration: 0.12f));
            AddShake(strength, 0.15f);
            PlayImpactSound(false);
            if (showBlood)
                StartCoroutine(Scatter(contact, new Color(0.94f, 0.035f, 0.075f), 18, false, true, incoming));
        }

        private IEnumerator PlayPlayerImpact(Player hurtPlayer, Vector2 source)
        {
            yield return new WaitForSecondsRealtime(0.08f);
            if (hurtPlayer == null || !hurtPlayer.isActiveAndEnabled)
                yield break;

            PlayImpactSound(false);
            PlayPlayerDamageFlash();
            Vector2 direction = (hurtPlayer.GroundPosition - source).normalized;
            if (direction == Vector2.zero)
                direction = Vector2.down;
            yield return KnockBackPlayer(hurtPlayer, direction);
        }

        private IEnumerator KnockBackPlayer(Player target, Vector2 direction)
        {
            if (!target.TryGetComponent(out Rigidbody2D body) || !target.TryGetComponent(out Collider2D shape))
                yield break;

            const float duration = 0.08f;
            float distance = 0.24f;
            ContactFilter2D filter = new() { useTriggers = false };
            filter.SetLayerMask(Physics2D.GetLayerCollisionMask(target.gameObject.layer));
            int hits = shape.Cast(direction, filter, knockbackHits, distance);
            for (int i = 0; i < hits; i++)
                if (Vector2.Dot(knockbackHits[i].normal, direction) < -0.01f)
                    distance = Mathf.Min(distance, Mathf.Max(0f, knockbackHits[i].distance - 0.02f));

            Vector2 start = body.position;
            for (float elapsed = 0f; elapsed < duration && body != null && target.isActiveAndEnabled; )
            {
                yield return new WaitForFixedUpdate();
                if (body == null || !target.isActiveAndEnabled)
                    yield break;
                elapsed += Time.fixedDeltaTime;
                body.position = start + direction * (distance * Mathf.Clamp01(elapsed / duration));
            }
        }

        private void HandleParrySucceeded(Transform source)
        {
            if (player == null || externalCameraControl)
                return;

            SpriteRenderer playerSprite = playerFramingRenderer as SpriteRenderer;
            PauseActor(player.transform, playerSprite, 0.1f, player.InputCompo);

            Transform enemy = ResolveAttackingActor(source);
            if (enemy != null)
                PauseActor(enemy, enemy.GetComponentInChildren<SpriteRenderer>(), 0.1f);

            Vector2 direction = source != null
                ? (Vector2)source.position - player.GroundPosition
                : player.InputCompo.LastDir;
            StartCoroutine(PlayParryResponse(player, direction));
        }

        private Transform ResolveAttackingActor(Transform source)
        {
            if (source != null)
            {
                if (source.GetComponentInParent<Bachelor>() is Bachelor bachelor && bachelor != null)
                    return bachelor.transform;
                if (source.GetComponentInParent<BootsBoss>() is BootsBoss boots && boots != null)
                    return boots.transform;
                if (source.GetComponentInParent<LotusBoss>() is LotusBoss lotus && lotus != null)
                    return lotus.transform;
                if (source.GetComponentInParent<SnailBrideController>() is SnailBrideController bride && bride != null)
                    return bride.transform;
            }
            return GetCameraBossTarget();
        }

        private IEnumerator PlayParryResponse(Player target, Vector2 direction)
        {
            yield return new WaitForSecondsRealtime(0.1f);
            if (target == null || !target.isActiveAndEnabled || externalCameraControl)
                yield break;

            target.AnimationCompo.PlayAttack(direction, 2);
            AddShake(attackShakeStrength, 0.2f);
            PlayImpactSound(true);
            StartCoroutine(Scatter((Vector3)target.GroundPosition + Vector3.up * 0.45f,
                Color.white, 24, false, false));
        }

        private void HandlePlayerHealed()
        {
            if (player == null || !player.isActiveAndEnabled || externalCameraControl)
                return;

            Color healColor = new(1f, 0.16f, 0.28f);
            StartCoroutine(FlashSprite(playerFramingRenderer as SpriteRenderer, healColor, true));
            StartCoroutine(Scatter(player.GroundPosition, healColor, 14, true, false));
        }

        private IEnumerator FlashSprite(SpriteRenderer source, Color color, bool pulse = false, float duration = 0.3f)
        {
            if (source == null || characterShadowMaterial == null)
                yield break;

            SpriteRenderer overlay = new GameObject("Combat Flash").AddComponent<SpriteRenderer>();
            overlay.transform.SetParent(source.transform, false);
            overlay.sharedMaterial = characterShadowMaterial;
            MaterialPropertyBlock properties = new();
            properties.SetFloat(ShadowProjectionScaleId, 1f);
            properties.SetFloat(ShadowProjectionSkewId, 0f);
            for (float elapsed = 0f; elapsed < duration && source != null && overlay != null;
                 elapsed += Time.unscaledDeltaTime)
            {
                overlay.sprite = source.sprite;
                overlay.flipX = source.flipX;
                overlay.flipY = source.flipY;
                overlay.sortingLayerID = source.sortingLayerID;
                overlay.sortingOrder = source.sortingOrder + 2;
                overlay.maskInteraction = source.maskInteraction;
                properties.SetFloat(ShadowPivotYId, source.sprite != null ? source.sprite.bounds.min.y : 0f);
                overlay.SetPropertyBlock(properties);
                float fade = 1f - elapsed / duration;
                color.a = source.color.a * fade * (pulse ? 0.55f + 0.45f * Mathf.Cos(elapsed * 70f) : 1f);
                overlay.color = color;
                yield return null;
            }
            if (overlay != null)
                Destroy(overlay.gameObject);
        }

        private IEnumerator Scatter(Vector3 origin, Color color, int count, bool rising, bool streaks,
            Vector2 incoming = default)
        {
            const float duration = 0.3f;
            GameObject burst = new("Combat Impact Particles");
            burst.transform.SetParent(transform, true);
            burst.transform.position = origin;
            var particles = new (SpriteRenderer Renderer, Vector2 Start, Vector2 Travel)[count];

            for (int i = 0; i < count; i++)
            {
                SpriteRenderer dot = new GameObject("Particle").AddComponent<SpriteRenderer>();
                dot.transform.SetParent(burst.transform, false);
                dot.sprite = streaks ? GetBloodPixelSprite() : RuntimeSkillVfx.CircleSprite;
                dot.sharedMaterial = effectMaterial;
                dot.sortingLayerID = combatantSortingLayerId;
                dot.sortingOrder = 12001;
                float angle = (i + Random.value) * Mathf.PI * 2f / count;
                Vector2 radial = new(Mathf.Cos(angle), Mathf.Sin(angle));
                Vector2 travel = rising ? new Vector2(radial.x * 0.16f, Random.Range(0.5f, 1.05f))
                    : streaks ? (radial * 0.65f + incoming) * Random.Range(0.45f, 1.2f)
                    : radial * Random.Range(0.4f, 1.05f);
                Vector2 offset = rising ? new Vector2(radial.x * Random.Range(0.04f, 0.48f), radial.y * 0.10f)
                    : radial * 0.06f;
                float size = Random.Range(0.034f, 0.075f);
                if (streaks)
                {
                    // 피 조각이 부드러운 선처럼 보이지 않도록 크기와 회전을 일정 단위로 제한한다.
                    float pixelScale = Random.Range(3, 6) * 0.1f;
                    dot.transform.localScale = new Vector3(pixelScale, pixelScale, 1f);
                    dot.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0, 4) * 90f);
                }
                else
                {
                    dot.transform.localScale = new Vector3(size, size, 1f);
                }
                particles[i] = (dot, offset, travel);
            }

            for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                float progress = elapsed / duration;
                float travelProgress = 1f - (1f - progress) * (1f - progress);
                foreach (var particle in particles)
                {
                    Vector3 position = origin + (Vector3)(particle.Start + particle.Travel * travelProgress);
                    if (streaks)
                    {
                        const float pixelsPerUnit = 32f;
                        position.x = Mathf.Round(position.x * pixelsPerUnit) / pixelsPerUnit;
                        position.y = Mathf.Round(position.y * pixelsPerUnit) / pixelsPerUnit;
                    }
                    particle.Renderer.transform.position = position;
                    Color tint = color;
                    tint.a = streaks ? (1f - progress) * (1f - progress) : 1f - progress;
                    particle.Renderer.color = tint;
                }
                yield return null;
            }
            Destroy(burst);
        }

        private void PlayImpactSound(bool parry)
        {
            if (impactAudio == null)
                impactAudio = gameObject.AddComponent<AudioSource>();

            if (parry && parryClip == null)
                parryClip = CreateImpactClip(true);
            if (!parry && impactClip == null)
                impactClip = CreateImpactClip(false);

            impactAudio.PlayOneShot(parry ? parryClip : impactClip, parry ? 0.42f : 0.35f);
        }

        private static AudioClip CreateImpactClip(bool parry)
        {
            const int rate = 22050;
            float duration = parry ? 0.22f : 0.11f;
            float[] samples = new float[Mathf.RoundToInt(rate * duration)];
            var noise = new System.Random(17);
            for (int i = 0; i < samples.Length; i++)
            {
                float time = (float)i / rate;
                float envelope = Mathf.Exp(-time * (parry ? 25f : 45f)) * Mathf.Clamp01(time * 750f);
                float transient = ((float)noise.NextDouble() * 2f - 1f) * (parry ? 0.11f : 0.38f);
                float tone = parry
                    ? 0.46f * Mathf.Sin(2f * Mathf.PI * 950f * time) + 0.25f * Mathf.Sin(2f * Mathf.PI * 1570f * time)
                    : 0.53f * Mathf.Sin(2f * Mathf.PI * (160f * time - 500f * time * time));
                samples[i] = (tone + transient) * envelope;
            }
            AudioClip clip = AudioClip.Create(parry ? "Parry Impact" : "Combat Hit", samples.Length, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private void ClearImpactAssets()
        {
            if (impactClip != null)
                Destroy(impactClip);
            if (parryClip != null)
                Destroy(parryClip);
            if (bloodPixelSprite != null)
                Destroy(bloodPixelSprite);
            if (bloodPixelTexture != null)
                Destroy(bloodPixelTexture);
        }

        private Sprite GetBloodPixelSprite()
        {
            if (bloodPixelSprite != null)
                return bloodPixelSprite;

            const int textureSize = 7;
            bloodPixelTexture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };

            // 회전해도 선처럼 보이지 않는 비대칭 픽셀 피 조각 모양이다.
            // 0 = 투명, 1 = 피 색상이 적용될 픽셀
            int[] pixelShape =
            {
                0, 0, 0, 1, 0, 0, 0,
                0, 1, 0, 1, 1, 0, 0,
                0, 0, 1, 1, 1, 0, 1,
                1, 1, 1, 1, 1, 1, 0,
                0, 1, 1, 1, 1, 0, 0,
                0, 0, 1, 1, 0, 0, 0,
                0, 0, 0, 1, 0, 0, 0
            };

            Color[] pixels = new Color[pixelShape.Length];
            for (int i = 0; i < pixelShape.Length; i++)
                pixels[i] = pixelShape[i] == 1 ? Color.white : Color.clear;

            bloodPixelTexture.SetPixels(pixels);
            bloodPixelTexture.Apply(false, true);
            bloodPixelSprite = Sprite.Create(bloodPixelTexture, new Rect(0, 0, textureSize, textureSize),
                new Vector2(0.5f, 0.5f), 16f, 0, SpriteMeshType.FullRect);
            return bloodPixelSprite;
        }
    }
}
