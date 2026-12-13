using System;
using System.Collections.Generic;
using UnityEngine;

namespace Chahn._00.Scripts.BattleFeedback
{
    // 대시하는 동안 지나간 자리에 현재 프레임 모양 그대로의 단색 잔상을 남긴다.
    // 색은 pop-pixel-illust 팔레트(옷깃 계열)에서 고르고, 매끈한 페이드 대신 3단계로 끊어 픽셀 느낌을 지킨다.
    public sealed class DashAfterimageTrail : MonoBehaviour
    {
        private const float Spacing = 0.5f;
        private const float Lifetime = 0.21f;
        private const int PoolSize = 10;

        private static readonly Color[] Steps =
        {
            new(0.902f, 0.902f, 0.902f, 0.85f), // #e6e6e6
            new(0.820f, 0.824f, 0.847f, 0.6f),  // #d1d2d8
            new(0.820f, 0.824f, 0.847f, 0.3f),
        };

        private static Material silhouetteMaterial;

        private sealed class Ghost
        {
            public SpriteRenderer Renderer;
            public float Age;
        }

        private readonly List<Ghost> ghosts = new();
        private SpriteRenderer source;
        private Func<bool> isDashing;
        private Vector3 lastSpawn;
        private bool wasDashing;
        private Transform ghostRoot;

        // 같은 렌더러에 여러 번 불러도 하나만 붙고, 대시 판정만 새로 바뀐다.
        public static void Attach(SpriteRenderer source, Func<bool> isDashing)
        {
            if (source == null || isDashing == null)
                return;

            if (!source.TryGetComponent(out DashAfterimageTrail trail))
                trail = source.gameObject.AddComponent<DashAfterimageTrail>();

            trail.source = source;
            trail.isDashing = isDashing;
        }

        private void Awake()
        {
            // 텍스처 알파 × 렌더러 색으로만 그리는 단색 실루엣 재질(GUI/Text Shader).
            if (silhouetteMaterial == null)
                silhouetteMaterial = Resources.Load<Material>("DashAfterimageMaterial");
        }

        private void LateUpdate()
        {
            if (source == null || silhouetteMaterial == null)
                return;

            // 플레이어는 씬을 넘어가 유지되지만 잔상 묶음은 씬과 함께 지워진다.
            if (ghostRoot == null && ghosts.Count > 0)
                ghosts.Clear();

            bool dashing = isDashing != null && isDashing() && source.enabled && source.sprite != null;
            Vector3 position = source.transform.position;
            if (dashing && (!wasDashing || (position - lastSpawn).sqrMagnitude >= Spacing * Spacing))
            {
                // 첫 잔상은 출발 지점에 남긴다.
                Spawn();
                lastSpawn = position;
            }

            wasDashing = dashing;

            foreach (Ghost ghost in ghosts)
            {
                if (!ghost.Renderer.enabled)
                    continue;

                ghost.Age += Time.deltaTime;
                int step = (int)(ghost.Age / Lifetime * Steps.Length);
                if (step >= Steps.Length)
                    ghost.Renderer.enabled = false;
                else
                    ghost.Renderer.color = Steps[step];
            }
        }

        private void Spawn()
        {
            Ghost ghost = ghosts.Find(g => !g.Renderer.enabled);
            if (ghost == null)
            {
                if (ghosts.Count >= PoolSize)
                    return;

                if (ghostRoot == null)
                    ghostRoot = new GameObject("Dash Afterimages").transform;

                GameObject ghostObject = new("Dash Afterimage");
                ghostObject.transform.SetParent(ghostRoot, false);
                ghost = new Ghost { Renderer = ghostObject.AddComponent<SpriteRenderer>() };
                ghost.Renderer.sharedMaterial = silhouetteMaterial;
                ghosts.Add(ghost);
            }

            SpriteRenderer renderer = ghost.Renderer;
            renderer.sprite = source.sprite;
            renderer.flipX = source.flipX;
            renderer.flipY = source.flipY;
            renderer.sortingLayerID = source.sortingLayerID;
            renderer.sortingOrder = source.sortingOrder - 1;
            renderer.color = Steps[0];
            renderer.transform.SetPositionAndRotation(source.transform.position, source.transform.rotation);
            renderer.transform.localScale = source.transform.lossyScale;

            ghost.Age = 0f;
            renderer.enabled = true;
        }

        private void OnDestroy()
        {
            if (ghostRoot != null)
                Destroy(ghostRoot.gameObject);
        }
    }
}
