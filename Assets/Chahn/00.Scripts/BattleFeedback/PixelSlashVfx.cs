using System.Collections;
using UnityEngine;

namespace Chahn._00.Scripts.BattleFeedback
{
    // Aseprite로 그린 픽셀 참격(몸을 감싸는 반원 스미어)을 조준 방향 8방향에 맞춰 재생한다.
    // 가로·세로는 기본 그림, 대각선은 대각선 그림을 90° 단위로만 돌리고 뒤집어 픽셀이 깨지지 않게 한다.
    public static class PixelSlashVfx
    {
        // 그림 기준: 기본 그림은 오른쪽(0°), 대각선 그림은 오른쪽 위(45°)를 보고 반시계로 휘두른다.
        // 1타는 위에서 아래로 내려베고, 2타는 반대로 올려벤다. 스미어는 anchor(무기 위치)를 따라간다.
        public static IEnumerator Play(Transform anchor, Vector3 offset, Vector2 aim, bool secondStrike, float lifetime,
            Sprite[] straightFrames, Sprite[] diagonalFrames, int sortingLayerId, int sortingOrder, string effectName)
        {
            float aimAngle = Mathf.Round(Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg / 45f) * 45f;
            bool diagonal = Mathf.Abs(Mathf.Repeat(aimAngle, 90f) - 45f) < 1f && diagonalFrames is { Length: > 0 };
            bool clockwise = (Mathf.Cos(aimAngle * Mathf.Deg2Rad) > -0.01f) != secondStrike;
            Sprite[] frames = diagonal ? diagonalFrames : straightFrames;

            float rotation;
            Vector3 scale;
            if (diagonal)
            {
                // 45° 축 기준 반전 = 가로 반전 뒤 -90° 회전.
                rotation = clockwise ? aimAngle - 135f : aimAngle - 45f;
                scale = clockwise ? new Vector3(-1f, 1f, 1f) : Vector3.one;
            }
            else
            {
                rotation = aimAngle;
                scale = clockwise ? new Vector3(1f, -1f, 1f) : Vector3.one;
            }

            GameObject slashObject = new(effectName);
            slashObject.transform.SetPositionAndRotation(anchor.position + offset, Quaternion.Euler(0f, 0f, rotation));
            slashObject.transform.localScale = scale;
            Object.Destroy(slashObject, lifetime + 0.1f);

            SpriteRenderer slashRenderer = slashObject.AddComponent<SpriteRenderer>();
            slashRenderer.sortingLayerID = sortingLayerId;
            slashRenderer.sortingOrder = sortingOrder;

            for (float elapsed = 0f; elapsed < lifetime && slashRenderer != null; elapsed += Time.unscaledDeltaTime)
            {
                if (anchor != null)
                    slashObject.transform.position = anchor.position + offset;

                slashRenderer.sprite = frames[Mathf.Min(frames.Length - 1, (int)(elapsed / lifetime * frames.Length))];
                yield return null;
            }
        }
    }
}
