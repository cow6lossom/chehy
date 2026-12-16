using UnityEngine;

namespace Chahn._00.Scripts.BattleFeedback
{
    internal sealed class BossRecoveryFeedback
    {
        private const int ShardCount = 14;
        private const float BurstDuration = 0.28f;
        private static readonly Color Core = new(1f, 0.91f, 0.77f);

        private readonly GameObject root;
        private readonly SpriteRenderer halo;
        private readonly SpriteRenderer frame;
        private readonly SpriteRenderer core;
        private readonly LineRenderer ring;
        private readonly LineRenderer streak;
        private readonly LineRenderer[] shards = new LineRenderer[ShardCount];
        private readonly Vector2[] shardVelocities = new Vector2[ShardCount];
        private readonly Color accent;
        private readonly Texture2D markerTexture;
        private readonly Sprite markerSprite;
        private bool consumed;
        private float markerAge;
        private float burstAge = BurstDuration;
        private Vector3 burstPoint;
        private Vector2 hitDirection;

        public BossRecoveryFeedback(Transform owner, Material material, int sortingLayer, Color accent)
        {
            this.accent = accent;
            root = new GameObject("Boss Recovery FX");
            root.transform.SetParent(owner, false);
            markerTexture = CreatePixelDiamondTexture();
            markerSprite = Sprite.Create(markerTexture, new Rect(0f, 0f, markerTexture.width, markerTexture.height),
                new Vector2(0.5f, 0.5f), markerTexture.width, 0, SpriteMeshType.FullRect);
            halo = CreateMarker("Pixel seal glow", 0);
            frame = CreateMarker("Pixel seal frame", 1);
            core = CreateMarker("Pixel seal core", 2);
            ring = CreateLine("Shock ring", 24, true, 0);
            streak = CreateLine("Impact streak", 3, false, 3);
            streak.widthCurve = new AnimationCurve(new Keyframe(0f, 0f),
                new Keyframe(0.43f, 1f), new Keyframe(1f, 0f));
            for (int i = 0; i < shards.Length; i++)
                shards[i] = CreateLine("Flying fragment", 2, false, 2);
            Clear();

            SpriteRenderer CreateMarker(string name, int depth)
            {
                GameObject item = new(name);
                item.transform.SetParent(root.transform, false);
                SpriteRenderer marker = item.AddComponent<SpriteRenderer>();
                marker.sprite = markerSprite;
                marker.sharedMaterial = material;
                marker.sortingLayerID = sortingLayer;
                marker.sortingOrder = 12000 + depth;
                return marker;
            }

            LineRenderer CreateLine(string name, int points, bool loop, int depth)
            {
                GameObject item = new(name);
                item.transform.SetParent(root.transform, false);
                LineRenderer line = item.AddComponent<LineRenderer>();
                line.sharedMaterial = material;
                line.useWorldSpace = true;
                line.textureMode = LineTextureMode.Stretch;
                line.sortingLayerID = sortingLayer;
                line.sortingOrder = 12000 + depth;
                line.positionCount = points;
                line.loop = loop;
                return line;
            }
        }

        public void Tick(bool inRecovery, Vector3 point, float delta)
        {
            if (!inRecovery)
            {
                consumed = false;
                markerAge = 0f;
            }

            bool showMarker = inRecovery && !consumed;
            halo.enabled = frame.enabled = core.enabled = showMarker;
            if (showMarker)
            {
                markerAge += delta;
                float reveal = 1f - Mathf.Pow(1f - Mathf.Clamp01(markerAge / 0.13f), 3f);
                float settle = Mathf.Exp(-markerAge * 12f);
                float radius = 0.31f + 0.13f * settle + 0.018f * Mathf.Sin(markerAge * 9f);
                DrawMarker(halo, point, radius * 2.2f, radius * 2.2f, accent, reveal * 0.22f);
                DrawMarker(frame, point, radius * 2f, radius * 2f, accent, reveal * 0.9f);
                DrawMarker(core, point, radius * 0.54f, radius * 0.76f, Core, reveal);
            }

            if (burstAge < BurstDuration)
            {
                burstAge += delta;
                DrawBurst();
            }
        }

        public bool TryShatter(bool inRecovery, Vector3 point, Vector2 direction)
        {
            if (!inRecovery || consumed)
                return false;

            consumed = true;
            halo.enabled = frame.enabled = core.enabled = false;
            burstAge = 0f;
            burstPoint = point;
            hitDirection = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.right;
            Vector2 perpendicular = Vector2.Perpendicular(hitDirection);
            for (int i = 0; i < shards.Length; i++)
            {
                // Alternate forward splinters with shorter fragments cast across the impact.
                float angle = i * 2.399963f;
                Vector2 radial = hitDirection * Mathf.Cos(angle) + perpendicular * Mathf.Sin(angle);
                shardVelocities[i] = radial * (1.2f + (i % 4) * 0.39f) + hitDirection * 0.75f;
            }
            DrawBurst();
            return true;
        }

        private void DrawBurst()
        {
            float t = Mathf.Clamp01(burstAge / BurstDuration);
            float fade = 1f - t;
            float travel = 1f - fade * fade;
            float angle = Mathf.Atan2(hitDirection.y, hitDirection.x);
            ring.enabled = streak.enabled = t < 1f;
            DrawLoop(ring, burstPoint, 0.19f + travel * 0.84f, 0.16f + travel * 0.52f, angle);
            Style(ring, accent, 0.048f * fade, 0.78f * fade * fade);

            Vector3 axis = hitDirection;
            streak.SetPosition(0, burstPoint - axis * (0.41f + travel * 0.25f));
            streak.SetPosition(1, burstPoint);
            streak.SetPosition(2, burstPoint + axis * (0.68f + travel * 0.48f));
            Style(streak, Core, 0.145f * fade * fade, fade * fade * fade);

            for (int i = 0; i < shards.Length; i++)
            {
                LineRenderer shard = shards[i];
                shard.enabled = t < 1f;
                Vector2 velocity = shardVelocities[i];
                Vector3 tip = burstPoint + (Vector3)(velocity * (0.05f + travel * 0.44f));
                shard.SetPosition(0, tip - (Vector3)(velocity.normalized * (0.07f + 0.19f * fade)));
                shard.SetPosition(1, tip);
                Style(shard, i % 3 == 0 ? Core : accent, (0.018f + (i % 3) * 0.009f) * fade, fade);
            }
        }

        private static void DrawLoop(LineRenderer line, Vector3 point, float radiusX, float radiusY,
            float rotation, float innerScale = 1f)
        {
            float cosine = Mathf.Cos(rotation);
            float sine = Mathf.Sin(rotation);
            for (int i = 0; i < line.positionCount; i++)
            {
                float angle = Mathf.PI * 2f * i / line.positionCount;
                float scale = i % 2 == 0 ? 1f : innerScale;
                float x = Mathf.Cos(angle) * radiusX * scale;
                float y = Mathf.Sin(angle) * radiusY * scale;
                line.SetPosition(i, point + new Vector3(x * cosine - y * sine, x * sine + y * cosine, 0f));
            }
        }

        private static void Style(LineRenderer line, Color color, float width, float opacity)
        {
            color.a *= opacity;
            line.startColor = line.endColor = color;
            line.widthMultiplier = width;
        }

        private static void DrawMarker(SpriteRenderer marker, Vector3 point, float width, float height,
            Color color, float opacity)
        {
            marker.transform.position = SnapToPixel(point);
            marker.transform.localScale = new Vector3(width, height, 1f);
            color.a *= opacity;
            marker.color = color;
        }

        private static Vector3 SnapToPixel(Vector3 point)
        {
            const float pixelsPerUnit = 32f;
            point.x = Mathf.Round(point.x * pixelsPerUnit) / pixelsPerUnit;
            point.y = Mathf.Round(point.y * pixelsPerUnit) / pixelsPerUnit;
            return point;
        }

        private static Texture2D CreatePixelDiamondTexture()
        {
            const int size = 16;
            Texture2D texture = new(size, size, TextureFormat.RGBA32, false)
            {
                name = "Pixel Diamond Marker",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int distance = Mathf.Abs(x * 2 - (size - 1)) + Mathf.Abs(y * 2 - (size - 1));
                    bool outline = distance >= 12 && distance <= 16;
                    pixels[y * size + x] = outline ? Color.white : Color.clear;
                }
            }
            texture.SetPixels(pixels);
            texture.Apply(false, true);
            return texture;
        }

        public void Clear()
        {
            consumed = false;
            markerAge = 0f;
            burstAge = BurstDuration;
            halo.enabled = frame.enabled = core.enabled = ring.enabled = streak.enabled = false;
            foreach (LineRenderer shard in shards)
                shard.enabled = false;
        }

        public void Dispose()
        {
            Object.Destroy(root);
            Object.Destroy(markerSprite);
            Object.Destroy(markerTexture);
        }
    }
}
