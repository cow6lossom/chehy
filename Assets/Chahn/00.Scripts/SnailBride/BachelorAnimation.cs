using UnityEngine;

namespace Chahn._00.Scripts.SnailBride
{
    [RequireComponent(typeof(Animator))]
    public sealed class BachelorAnimation : MonoBehaviour
    {
        private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
        private static readonly int NormalAttackHash = Animator.StringToHash("NormalAttack");
        private static readonly int ChargeReadyHash = Animator.StringToHash("ChargeReady");
        private static readonly int ChargeHash = Animator.StringToHash("Charge");
        private static readonly int StunHash = Animator.StringToHash("Stun");
        private static readonly int RecoverHash = Animator.StringToHash("Recover");
        private static readonly int DeathHash = Animator.StringToHash("Death");

        private Animator animator;

        private void Awake()
        {
            animator = GetComponent<Animator>();
        }

        public void SetMoving(bool isMoving) => animator.SetBool(IsMovingHash, isMoving);

        public void PlayNormalAttack()
        {
            SetMoving(false);
            animator.SetTrigger(NormalAttackHash);
        }

        public void PlayChargeReady()
        {
            SetMoving(false);
            animator.SetTrigger(ChargeReadyHash);
        }

        public void SetCharging(bool isCharging) => animator.SetBool(ChargeHash, isCharging);

        public void SetStunned(bool isStunned) => animator.SetBool(StunHash, isStunned);

        public void PlayRecover() => animator.SetTrigger(RecoverHash);

        public void PlayDeath()
        {
            SetMoving(false);
            SetCharging(false);
            SetStunned(false);
            animator.SetTrigger(DeathHash);
        }
    }
}
