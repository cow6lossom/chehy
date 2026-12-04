using UnityEngine;
using UnityEngine.InputSystem;

namespace Chahn._00.Scripts.Tutorial
{
    public sealed class TutorialPlayerController : MonoBehaviour
    {
        private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
        private static readonly int MoveXHash = Animator.StringToHash("MoveX");
        private static readonly int MoveYHash = Animator.StringToHash("MoveY");

        [SerializeField] private Rigidbody2D body;
        [SerializeField] private Animator animator;
        [SerializeField, Min(0f)] private float moveSpeed = 5f;

        private Vector2 moveInput;
        private Vector2 lastDirection = Vector2.down;
        private bool acceptsInput;

        public Vector2 Position => transform.position;
        
        public static TutorialPlayerController CreateFromPlayerVisual(Player source, Vector3 spawnPosition)
        {
            if (source == null)
                return null;

            GameObject tutorialObject = new("TutorialPlayer");
            tutorialObject.transform.SetPositionAndRotation(spawnPosition, source.transform.rotation);
            tutorialObject.transform.localScale = source.transform.localScale;

            SpriteRenderer sourceRenderer = source.GetComponent<SpriteRenderer>();
            SpriteRenderer renderer = tutorialObject.AddComponent<SpriteRenderer>();
            if (sourceRenderer != null)
            {
                renderer.sprite = sourceRenderer.sprite;
                renderer.sharedMaterial = sourceRenderer.sharedMaterial;
                renderer.color = sourceRenderer.color;
                renderer.sortingLayerID = sourceRenderer.sortingLayerID;
                renderer.sortingOrder = sourceRenderer.sortingOrder;
            }

            Animator sourceAnimator = source.GetComponent<Animator>();
            Animator newAnimator = tutorialObject.AddComponent<Animator>();
            if (sourceAnimator != null)
            {
                newAnimator.runtimeAnimatorController = sourceAnimator.runtimeAnimatorController;
                newAnimator.updateMode = sourceAnimator.updateMode;
            }

            Rigidbody2D newBody = tutorialObject.AddComponent<Rigidbody2D>();
            newBody.gravityScale = 0f;
            newBody.freezeRotation = true;
            newBody.interpolation = RigidbodyInterpolation2D.Interpolate;

            CapsuleCollider2D sourceCollider = source.GetComponent<CapsuleCollider2D>();
            CapsuleCollider2D newCollider = tutorialObject.AddComponent<CapsuleCollider2D>();
            if (sourceCollider != null)
            {
                newCollider.offset = sourceCollider.offset;
                newCollider.size = sourceCollider.size;
                newCollider.direction = sourceCollider.direction;
            }

            TutorialPlayerController controller = tutorialObject.AddComponent<TutorialPlayerController>();
            controller.body = newBody;
            controller.animator = newAnimator;
            return controller;
        }

        private void Awake()
        {
            if (body == null)
                body = GetComponent<Rigidbody2D>();

            if (animator == null)
                animator = GetComponent<Animator>();
        }

        private void Update()
        {
            moveInput = acceptsInput ? ReadMoveInput() : Vector2.zero;

            if (moveInput.sqrMagnitude > 0.01f)
                lastDirection = moveInput.normalized;

            UpdateAnimation();
        }

        private void FixedUpdate()
        {
            if (!acceptsInput)
                return;

            Vector2 movement = moveInput.normalized * (moveSpeed * Time.fixedDeltaTime);

            if (body != null)
                body.MovePosition(body.position + movement);
            else
                transform.position += (Vector3)movement;
        }

        public void SetInputEnabled(bool enabled)
        {
            acceptsInput = enabled;
            if (enabled)
                return;

            moveInput = Vector2.zero;
            if (body != null)
                body.linearVelocity = Vector2.zero;
            UpdateAnimation();
        }

        private static Vector2 ReadMoveInput()
        {
            if (Keyboard.current == null)
                return Vector2.zero;

            Vector2 direction = Vector2.zero;

            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                direction.x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                direction.x += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
                direction.y -= 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
                direction.y += 1f;

            return direction.normalized;
        }

        private void UpdateAnimation()
        {
            if (animator == null)
                return;

            bool isMoving = moveInput.sqrMagnitude > 0.01f;
            animator.SetBool(IsMovingHash, isMoving);

            if (!isMoving)
                return;

            animator.SetFloat(MoveXHash, lastDirection.x);
            animator.SetFloat(MoveYHash, lastDirection.y);
        }

        private void OnDisable()
        {
            SetInputEnabled(false);
        }
        
    }
}
