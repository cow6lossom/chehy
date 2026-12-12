using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Chahn._00.Scripts.BattleFeedback
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class BattlefieldOutsideDarkness : MonoBehaviour
    {
        [Header("Appearance")]
        [SerializeField, Range(0f, 1f)] private float darkness = 0.82f;
        [SerializeField, Min(0.01f)] private float featherDistance = 2.5f;
        [SerializeField, Min(1f)] private float outerMargin = 30f;
        [SerializeField, Range(128, 1024)] private int textureResolution = 512;
        [SerializeField] private int sortingOrder = 30000;

        [Header("Visible Area")]
        [Tooltip("이 CapsuleCollider2D의 안쪽은 보이고, 바깥쪽만 어둡게 표시됩니다.")]
        [SerializeField] private CapsuleCollider2D visibleAreaCollider;

        public bool TryGetArenaCenter(out Vector3 center)
        {
            if (visibleAreaCollider == null)
            {
                center = default;
                return false;
            }

            center = visibleAreaCollider.transform.TransformPoint(visibleAreaCollider.offset);
            return true;
        }

        private GameObject rendererObject;
        private SpriteRenderer darknessRenderer;
        private Texture2D generatedTexture;
        private Sprite generatedSprite;
        private int lastColliderStateHash;
#if UNITY_EDITOR
        private bool rebuildQueued;
#endif

        private void OnEnable()
        {
            lastColliderStateHash = GetColliderStateHash();
            Rebuild();
        }

        private void OnDisable()
        {
            ClearGeneratedObjects();
        }

        private void Update()
        {
#if UNITY_EDITOR
            if (Application.isPlaying || visibleAreaCollider == null)
                return;

            int currentHash = GetColliderStateHash();
            if (currentHash == lastColliderStateHash)
                return;

            lastColliderStateHash = currentHash;
            QueueRebuild();
#endif
        }

        private void OnValidate()
        {
            darkness = Mathf.Clamp01(darkness);
            featherDistance = Mathf.Max(0.01f, featherDistance);
            outerMargin = Mathf.Max(1f, outerMargin);

#if UNITY_EDITOR
            if (!isActiveAndEnabled)
                return;

            lastColliderStateHash = GetColliderStateHash();
            QueueRebuild();
#endif
        }

#if UNITY_EDITOR
        private void QueueRebuild()
        {
            if (rebuildQueued)
                return;

            rebuildQueued = true;
            EditorApplication.delayCall += RebuildAfterValidation;
        }

        private void RebuildAfterValidation()
        {
            rebuildQueued = false;

            if (this != null && isActiveAndEnabled)
                Rebuild();
        }
#endif

        [ContextMenu("Rebuild Outside Darkness")]
        public void Rebuild()
        {
            ClearGeneratedObjects();

            if (visibleAreaCollider == null || !visibleAreaCollider.enabled)
                return;

            Physics2D.SyncTransforms();
            CreateDarknessSprite(visibleAreaCollider);
        }

        private void CreateDarknessSprite(CapsuleCollider2D visibleCollider)
        {
            Bounds maskBounds = visibleCollider.bounds;
            maskBounds.Expand(outerMargin * 2f);

            int resolution = Mathf.Clamp(textureResolution, 128, 1024);
            generatedTexture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false)
            {
                name = "BattlefieldOutsideDarknessTexture",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };

            Color32[] pixels = new Color32[resolution * resolution];
            float maxAlpha = Mathf.Clamp01(darkness) * 255f;
            Vector2 min = maskBounds.min;
            Vector2 size = maskBounds.size;

            for (int y = 0; y < resolution; y++)
            {
                float normalizedY = (y + 0.5f) / resolution;

                for (int x = 0; x < resolution; x++)
                {
                    float normalizedX = (x + 0.5f) / resolution;
                    Vector2 worldPoint = min + Vector2.Scale(new Vector2(normalizedX, normalizedY), size);
                    int index = y * resolution + x;

                    if (visibleCollider.OverlapPoint(worldPoint))
                    {
                        pixels[index] = new Color32(0, 0, 0, 0);
                        continue;
                    }

                    Vector2 closestPoint = visibleCollider.ClosestPoint(worldPoint);
                    float distance = Vector2.Distance(worldPoint, closestPoint);
                    float feather = Mathf.SmoothStep(0f, 1f, distance / featherDistance);
                    pixels[index] = new Color32(0, 0, 0, (byte)(maxAlpha * feather));
                }
            }

            generatedTexture.SetPixels32(pixels);
            generatedTexture.Apply(false, true);

            generatedSprite = Sprite.Create(
                generatedTexture,
                new Rect(0f, 0f, resolution, resolution),
                new Vector2(0.5f, 0.5f),
                1f,
                0,
                SpriteMeshType.FullRect);
            generatedSprite.name = "BattlefieldOutsideDarknessSprite";
            generatedSprite.hideFlags = HideFlags.HideAndDontSave;

            rendererObject = new GameObject("BattlefieldOutsideDarknessRenderer")
            {
                hideFlags = HideFlags.HideAndDontSave
            };
            rendererObject.transform.SetPositionAndRotation(maskBounds.center, Quaternion.identity);
            rendererObject.transform.localScale = new Vector3(size.x / resolution, size.y / resolution, 1f);

            darknessRenderer = rendererObject.AddComponent<SpriteRenderer>();
            darknessRenderer.sprite = generatedSprite;
            darknessRenderer.sortingOrder = sortingOrder;
        }

        private int GetColliderStateHash()
        {
            if (visibleAreaCollider == null)
                return 0;

            Transform colliderTransform = visibleAreaCollider.transform;

            unchecked
            {
                int hash = 17;
                hash = hash * 31 + colliderTransform.position.GetHashCode();
                hash = hash * 31 + colliderTransform.rotation.GetHashCode();
                hash = hash * 31 + colliderTransform.lossyScale.GetHashCode();
                hash = hash * 31 + visibleAreaCollider.offset.GetHashCode();
                hash = hash * 31 + visibleAreaCollider.size.GetHashCode();
                hash = hash * 31 + visibleAreaCollider.direction.GetHashCode();
                hash = hash * 31 + visibleAreaCollider.enabled.GetHashCode();
                return hash;
            }
        }

        private void ClearGeneratedObjects()
        {
            DestroyGenerated(rendererObject);
            DestroyGenerated(generatedSprite);
            DestroyGenerated(generatedTexture);

            rendererObject = null;
            darknessRenderer = null;
            generatedSprite = null;
            generatedTexture = null;
        }

        private static void DestroyGenerated(Object target)
        {
            if (target == null)
                return;

            if (Application.isPlaying)
                Destroy(target);
            else
                DestroyImmediate(target);
        }
    }
}
