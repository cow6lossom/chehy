using UnityEngine;

namespace Chahn._00.Scripts.BattleFeedback
{
    [DefaultExecutionOrder(500)]
    public sealed class CombatActorHitStop : MonoBehaviour
    {
        private Animator animator;
        private Rigidbody2D body;
        private RigidbodyConstraints2D constraints;
        private Input input;
        private float animatorSpeed;
        private float resumeAt;
        private Vector3 position;
        private bool paused;

        public static void Pause(Transform actor, Animator visual, float duration, Input playerInput = null)
        {
            if (actor == null || !actor.gameObject.activeInHierarchy)
                return;

            if (!actor.TryGetComponent(out CombatActorHitStop stop))
                stop = actor.gameObject.AddComponent<CombatActorHitStop>();
            stop.Begin(visual, duration, playerInput);
        }

        public static void SetAnimationSpeed(Animator target, float speed)
        {
            CombatActorHitStop stop = target.GetComponentInParent<CombatActorHitStop>();
            if (stop != null && stop.paused && stop.animator == target)
                stop.animatorSpeed = speed;
            else
                target.speed = speed;
        }

        private void Begin(Animator visual, float duration, Input playerInput)
        {
            resumeAt = Time.unscaledTime + duration;
            if (paused)
                return;

            paused = true;
            position = transform.position;
            animator = visual;
            if (animator != null)
            {
                animatorSpeed = animator.speed;
                animator.speed = 0f;
            }

            body = GetComponent<Rigidbody2D>();
            if (body != null)
            {
                constraints = body.constraints;
                body.constraints |= RigidbodyConstraints2D.FreezePosition;
            }

            input = playerInput;
            if (input != null)
                input.SetPanelOpen(this, true);
        }

        private void LateUpdate()
        {
            if (!paused)
                return;

            transform.position = position;
            if (Time.unscaledTime >= resumeAt)
                Resume();
        }

        private void OnDisable() => Resume();

        private void Resume()
        {
            if (!paused)
                return;

            paused = false;
            if (animator != null)
                animator.speed = animatorSpeed;
            if (body != null)
                body.constraints = constraints;
            if (input != null)
                input.SetPanelOpen(this, false);
        }
    }
}
