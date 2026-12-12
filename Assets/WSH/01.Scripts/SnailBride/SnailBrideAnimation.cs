using System;
using UnityEngine;

namespace WSH._01.Scripts.SnailBride
{
    public class SnailBrideAnimation : MonoBehaviour
    {
        private Animator _aniCompo;

        [Header("Hash")] [SerializeField] private int _idleHash = Animator.StringToHash("IDLE");
        [SerializeField] private int _oneSkillHash = Animator.StringToHash("ONESKILL");
        [SerializeField] private int _twoSkillHash = Animator.StringToHash("TWOSKILL");
        [SerializeField] private int _threeSkillHash = Animator.StringToHash("THREESKILL");
        [SerializeField] private int _fourSkillHash = Animator.StringToHash("FOURSKILL");
        [SerializeField] private int _fiveSkillHash = Animator.StringToHash("FIVESKILL");
        [SerializeField] private int _secondPhaseHash = Animator.StringToHash("Phase2");

        private void Awake()
        {
            _aniCompo = GetComponent<Animator>();
        }

        public void Flip(Transform target, bool flip)
        {
            if (flip)
                target.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y,
                    transform.localScale.z);
            else
                target.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y,
                    transform.localScale.z);
        }

        public void Idle()
        {
            Cancel();
            _aniCompo.SetBool(_idleHash, true);
        }

        public void OneSkill()
        {
            Cancel();
            _aniCompo.SetBool(_oneSkillHash, true);
        }

        public void TwoSkill()
        {
            Cancel();
            _aniCompo.SetBool(_twoSkillHash, true);
        }

        public void ThreeSkill()
        {
            Cancel();
            _aniCompo.SetBool(_threeSkillHash, true);
        }

        public void FourSkill()
        {
            Cancel();
            _aniCompo.SetBool(_fourSkillHash, true);
        }

        public void FiveSkill()
        {
            Cancel();
            _aniCompo.SetBool(_fiveSkillHash, true);
        }

        public void EnterSecondPhaseIdle()
        {
            SetSecondPhase(true);
            Idle();
            _aniCompo.Play("Base Layer.P2_Idle", 0, 0f);
            _aniCompo.Update(0f);
        }

        public void SetSecondPhase(bool isSecondPhase)
        {
            _aniCompo.SetBool(_secondPhaseHash, isSecondPhase);
        }

        public void Cancel()
        {
            _aniCompo.SetBool(_idleHash, false);
            _aniCompo.SetBool(_oneSkillHash, false);
            _aniCompo.SetBool(_twoSkillHash, false);
            _aniCompo.SetBool(_threeSkillHash, false);
            _aniCompo.SetBool(_fourSkillHash, false);
            _aniCompo.SetBool(_fiveSkillHash, false);
        }
    }
}
