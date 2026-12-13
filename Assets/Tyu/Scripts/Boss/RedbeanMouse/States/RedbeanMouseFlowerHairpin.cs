using Key._00.Scripts.Skill;
using Tyu.Scripts.Boss.FSM;
using Tyu.Scripts.Modules;
using Tyu.Scripts.SO;
using UnityEngine;

namespace Tyu.Scripts.Boss.RedbeanMouse
{
    public class RedbeanMouseFlowerHairpin : HavingAnimeState
    {
        private readonly RedbeanController _owner;
        private readonly AttackSettingSO _data;
        private readonly FlowerHairpinAttack _attacker;
        private float _phaseEndsAt;
        private RigidbodyConstraints2D _previousConstraints;
        protected BossStateMachine stateMachine;

        public RedbeanMouseFlowerHairpin(BossStateMachine stateMachine, string anim, RenderModule renderMd,
            RedbeanController owner, AttackSettingSO data, FlowerHairpinAttack attacker) : base(stateMachine, anim, renderMd)
        {
            _data = data;
            _owner = owner;
            _attacker = attacker;
            this.stateMachine = stateMachine;
            _owner.CoolTimeChecker.AddCoolTimer(_data.AttackType, _data);
        }

        public override void Enter()
        {
            base.Enter();
            _owner.moveMd.StopMove();
            
        }

        private void AttackEnd()
        {
            _renderMd.PlayAnimation();
        }

        public override void AnimationEndCallback()
        {
            base.AnimationEndCallback();
            _owner.CoolTimeChecker.ResetLastAtk(_data.AttackType);
            stateMachine.ChangeToDealTime(_data.AttackType, _data.DealTime);
        }

        public override void AnimationCallback()
        {
            _renderMd.PauseAnimation();
            _attacker.OnAttackEnd += AttackEnd;
            _attacker.Initialize(_data);
        }
        public override void Exit()
        {
            base.Exit();
        }
    }
}
