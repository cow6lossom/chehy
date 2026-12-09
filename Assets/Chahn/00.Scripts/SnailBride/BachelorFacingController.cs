using UnityEngine;

namespace Chahn._00.Scripts.SnailBride
{
    [DisallowMultipleComponent]
    public sealed class BachelorFacingController : MonoBehaviour
    {
        [SerializeField] private MovementModule movement;
        [SerializeField] private SpriteRenderer targetRenderer;
        [SerializeField] private bool facesLeftByDefault = true;
        [SerializeField, Min(0f)] private float horizontalDeadZone = 0.02f;

        private void Awake()
        {
            if (movement == null)
                movement = GetComponentInChildren<MovementModule>(true);

            if (targetRenderer == null)
                targetRenderer = GetComponentInChildren<SpriteRenderer>(true);
        }

        private void LateUpdate()
        {
            if (movement == null || targetRenderer == null)
                return;

            float horizontalDirection = movement.Dir.x;
            if (Mathf.Abs(horizontalDirection) <= horizontalDeadZone)
                return;

            targetRenderer.flipX = facesLeftByDefault
                ? horizontalDirection > 0f
                : horizontalDirection < 0f;
        }
    }
}
