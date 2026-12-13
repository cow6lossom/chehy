using Tyu.Scripts.Modules;
using UnityEngine;

namespace WSH._01.Scripts.BootsLotusBoss
{
    public class LotusBoss : HealthModule, Tyu.Scripts.IDamageable
    {
        [SerializeField] private BootsLotusHealth _healthCompo;
            
        private static readonly int Idle = Animator.StringToHash("Base Layer.Idle");
        private static readonly int Submerge = Animator.StringToHash("Base Layer.Submerge");
        private static readonly int Swim = Animator.StringToHash("Base Layer.Swim");
        private static readonly int Emerge = Animator.StringToHash("Base Layer.Emerge");
        private static readonly int Stomp = Animator.StringToHash("Base Layer.Stomp");
        private static readonly int Guard = Animator.StringToHash("Base Layer.Guard");

        public static readonly int WaterPath = Animator.StringToHash("Base Layer.WaterPath");
        public static readonly int WaterPillar = Animator.StringToHash("Base Layer.WaterPillar");
        public static readonly int PondWarning = Animator.StringToHash("Base Layer.PondWarning");
        public static readonly int PondHand = Animator.StringToHash("Base Layer.PondHand");

        private Animator animator;
        private SpriteRenderer spriteRenderer;
        public event System.Action<SpriteRenderer> WaterEffectCreated;

        private void Awake()
        {
            _healthCompo = transform.parent.GetComponentInChildren<BootsLotusHealth>();
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void PlayIdle() => Play(Idle);
        public void PlaySubmerge() => Play(Submerge);
        public void PlaySwim() => Play(Swim);
        public void PlayEmerge() => Play(Emerge);
        public void PlayStomp() => Play(Stomp);
        public float PlayGuard()
        {
            if (animator == null || animator.runtimeAnimatorController == null)
                return 0f;

            Play(Guard);
            animator.Update(0f);
            return animator.GetCurrentAnimatorStateInfo(0).length;
        }

        private void Play(int state)
        {
            if (animator != null && animator.runtimeAnimatorController != null)
                animator.Play(state, 0, 0f);
        }

        public GameObject PlayEffect(int state, string effectName, Vector3 position, Color tint,
            int sortingOffset, float lifetime = 0f, float width = 0f, float speed = 1f)
        {
            if (animator == null || animator.runtimeAnimatorController == null ||
                spriteRenderer == null || !gameObject.activeInHierarchy)
                return null;

            GameObject effect = new(effectName);
            effect.transform.SetParent(transform.parent, false);
            effect.transform.position = position;
            SpriteRenderer renderer = effect.AddComponent<SpriteRenderer>();
            renderer.sharedMaterial = spriteRenderer.sharedMaterial;
            renderer.sortingLayerID = spriteRenderer.sortingLayerID;
            // World water effects stay below actors as they move across the pond.
            renderer.sortingOrder = short.MinValue + 8 + sortingOffset;
            renderer.color = tint;

            Animator effectAnimator = effect.AddComponent<Animator>();
            effectAnimator.runtimeAnimatorController = animator.runtimeAnimatorController;
            effectAnimator.speed = speed;
            effectAnimator.Play(state, 0, 0f);
            effectAnimator.Update(0f);

            if (width > 0f && renderer.sprite != null && renderer.sprite.bounds.size.x > 0f)
            {
                float widthScale = width / renderer.sprite.bounds.size.x;
                effect.transform.localScale = new Vector3(widthScale, state == PondHand ? widthScale : 1f, 1f);
            }

            WaterEffectCreated?.Invoke(renderer);

            float duration = lifetime > 0f ? lifetime : effectAnimator.GetCurrentAnimatorStateInfo(0).length / speed;
            Destroy(effect, Mathf.Max(0.05f, duration));
            return effect;
        }

        public override void GetDamage(float damage)
        {
            _healthCompo.GetDamage(damage);
        }
    }
}
