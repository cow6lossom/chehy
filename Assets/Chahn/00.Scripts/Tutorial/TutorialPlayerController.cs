using Chahn._00.Scripts.BattleFeedback;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Chahn._00.Scripts.Tutorial
{
    [RequireComponent(typeof(Animator), typeof(SpriteRenderer), typeof(PlayerAnimation))]
    public sealed class TutorialPlayerController : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D body;
        [SerializeField] private Animator animator;
        [SerializeField, Min(0f)] private float moveSpeed = 5f;
        [SerializeField] private BoxCollider2D leftBorder;
        [SerializeField] private BoxCollider2D rightBorder;
        [SerializeField] private BoxCollider2D bottomBorder;
        [SerializeField] private BoxCollider2D topBorder;
        [SerializeField, Min(0f)] private float borderClearance = 0.25f;

        private PlayerAnimation playerAnimation;
        private Vector2 moveInput;
        private Vector2 lastDirection = Vector2.down;
        private bool acceptsInput;
        private Rect? lockedRestArea;
        private float dashRemaining;
        private Vector2 dashDirection;
        private float attackUntil;
        private Material slashMaterial;
        private Vector3 weaponOffset;
        private SpriteRenderer playerSprite;
        private SpriteRenderer groundShadow;

        public Vector2 Position => transform.position;

        private void Awake()
        {
            playerSprite = GetComponent<SpriteRenderer>();
            groundShadow = new GameObject("Tutorial Player Ground Shadow").AddComponent<SpriteRenderer>();
            groundShadow.transform.SetParent(transform, false);
            if (body == null)
                body = GetComponent<Rigidbody2D>();
            if (animator == null)
                animator = GetComponent<Animator>();
            if (!TryGetComponent(out playerAnimation))
                playerAnimation = gameObject.AddComponent<PlayerAnimation>();
            playerAnimation.OnFirstAttackImpact += PlayFirstSlash;
            Shader slashShader = Shader.Find("Sprites/Default");
            if (slashShader != null)
                slashMaterial = new Material(slashShader);
        }

        private void LateUpdate()
        {
            Sprite sprite = playerSprite.sprite;
            groundShadow.enabled = playerSprite.enabled && sprite != null;
            if (!groundShadow.enabled)
                return;

            groundShadow.sprite = sprite;
            groundShadow.sharedMaterial = slashMaterial;
            groundShadow.color = new Color(0f, 0f, 0f, 0.42f * playerSprite.color.a);
            groundShadow.flipX = playerSprite.flipX;
            groundShadow.flipY = true;
            groundShadow.sortingLayerID = playerSprite.sortingLayerID;
            groundShadow.sortingOrder = playerSprite.sortingOrder - 1;
            groundShadow.transform.localScale = new Vector3(1f, 0.45f, 1f);
            groundShadow.transform.localPosition = new Vector3(0.08f, sprite.bounds.min.y * 1.45f + 0.12f, 0f);
        }

        public void MatchCombatVisual(Player source)
        {
            PlayerAnimation combatAnimation = source != null
                ? source.GetComponentInChildren<PlayerAnimation>(true) : null;
            if (combatAnimation == null ||
                !combatAnimation.TryGetComponent(out Animator combatAnimator) ||
                !combatAnimation.TryGetComponent(out SpriteRenderer combatSprite))
                return;

            SpriteRenderer renderer = GetComponent<SpriteRenderer>();
            renderer.sprite = combatSprite.sprite;
            renderer.sharedMaterial = combatSprite.sharedMaterial;
            renderer.color = combatSprite.color;
            transform.localScale = combatSprite.transform.lossyScale;
            if (source.AttackCompo != null)
                weaponOffset = source.AttackCompo.transform.position - source.transform.position;
            animator.runtimeAnimatorController = combatAnimator.runtimeAnimatorController;
            animator.updateMode = combatAnimator.updateMode;
            playerAnimation.ResetAnimation();
            playerAnimation.ForceIdle(lastDirection);
        }

        public void SetLockedRestArea(Rect? area) => lockedRestArea = area;

        public void PlayPracticeDash()
        {
            dashDirection = moveInput.sqrMagnitude > 0.01f ? moveInput : AimDirection();
            dashRemaining = 0.17f;
            playerAnimation.SetMoveAnimation(Vector2.zero, lastDirection);
            playerAnimation.Play(dashDirection);
        }

        public bool PlayPracticeAttack(int attackNumber)
        {
            if (!acceptsInput || Time.time < attackUntil)
                return false;

            attackUntil = Time.time + 0.35f;
            playerAnimation.SetMoveAnimation(Vector2.zero, lastDirection);
            Vector2 direction = AimDirection();
            playerAnimation.PlayAttack(direction, attackNumber);
            if (attackNumber == 2)
                PlaySlash(direction, true);
            return true;
        }

        private void PlayFirstSlash(Vector2 direction) => PlaySlash(direction, false);

        private void PlaySlash(Vector2 direction, bool horizontal)
        {
            StartCoroutine(BossCombatPresentation.PlayPracticeBasicSlash(transform, slashMaterial,
                GetComponent<SpriteRenderer>().sortingLayerID, transform.position + weaponOffset,
                direction, horizontal));
        }

        private Vector2 AimDirection()
        {
            if (Mouse.current == null || Camera.main == null)
                return lastDirection;

            Vector2 aim = (Vector2)Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue()) - Position;
            return aim.sqrMagnitude > 0.01f ? aim.normalized : lastDirection;
        }

        private void Update()
        {
            if (!acceptsInput || dashRemaining > 0f || Time.time < attackUntil)
                return;

            moveInput = ReadMoveInput();
            if (moveInput.sqrMagnitude > 0.01f)
                lastDirection = moveInput;
            playerAnimation.SetMoveAnimation(moveInput, lastDirection);
        }

        private void FixedUpdate()
        {
            if (!acceptsInput)
                return;

            Vector2 velocity = Time.time < attackUntil ? Vector2.zero : moveInput * moveSpeed;
            if (dashRemaining > 0f)
            {
                velocity = dashDirection * (moveSpeed * 2.7f);
                dashRemaining -= Time.fixedDeltaTime;
            }

            Vector2 current = body != null ? body.position : Position;
            Vector2 position = current + velocity * Time.fixedDeltaTime;
            if (leftBorder != null && rightBorder != null && bottomBorder != null && topBorder != null)
            {
                position.x = Mathf.Clamp(position.x,
                    leftBorder.bounds.max.x + borderClearance, rightBorder.bounds.min.x - borderClearance);
                position.y = Mathf.Clamp(position.y,
                    bottomBorder.bounds.max.y + borderClearance, topBorder.bounds.min.y - borderClearance);
            }

            if (lockedRestArea is Rect area && area.Contains(position))
            {
                if (current.x < area.xMin)
                    position.x = current.x;
                else
                    position.y = current.y;
            }
            if (body != null)
                body.MovePosition(position);
            else
                transform.position = new Vector3(position.x, position.y, transform.position.z);
        }

        public void SetInputEnabled(bool enabled)
        {
            acceptsInput = enabled;
            if (enabled)
                return;

            moveInput = Vector2.zero;
            dashRemaining = 0f;
            attackUntil = 0f;
            if (body != null)
                body.linearVelocity = Vector2.zero;
            if (playerAnimation != null)
                playerAnimation.SetMoveAnimation(Vector2.zero, lastDirection);
        }

        private static Vector2 ReadMoveInput()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return Vector2.zero;

            Vector2 direction = Vector2.zero;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                direction.x -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                direction.x += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
                direction.y -= 1f;
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
                direction.y += 1f;

            return direction.normalized;
        }

        private void OnDisable() => SetInputEnabled(false);

        private void OnDestroy()
        {
            if (playerAnimation != null)
                playerAnimation.OnFirstAttackImpact -= PlayFirstSlash;
            if (slashMaterial != null)
                Destroy(slashMaterial);
        }
    }
}
