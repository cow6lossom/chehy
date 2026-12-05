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
        private readonly FlowerHairpin _attacker;

        private enum Phase
        {
            Planting,
            Warning,
            Recovering
        }

        private Phase _phase;
        private float _phaseEndsAt;
        private RigidbodyConstraints2D _previousConstraints;

        public RedbeanMouseFlowerHairpin(BossStateMachine stateMachine, string anim, RenderModule renderMd,
            RedbeanController owner, AttackSettingSO data, FlowerHairpin attacker) : base(stateMachine, anim, renderMd)
        {
            _data = data;
            _owner = owner;
            _attacker = attacker;
            _owner.CoolTimeChecker.AddCoolTimer(_data.AttackType, _data);
        }

        public override void Enter()
        {
            base.Enter();
            _owner.moveMd.StopMove();
            var body = _owner.moveMd.RbCompo;
            _previousConstraints = body.constraints;
            body.constraints = RigidbodyConstraints2D.FreezeAll;
            _phase = Phase.Planting;
        }

        public override void AnimationCallback()
        {
            if (_phase != Phase.Planting)
                return;

            _renderMd.PauseAnimation();
            _attacker.ShowWarning(_owner.transform.position);
            _phase = Phase.Warning;
            _phaseEndsAt = Time.time + _attacker.WarningDuration;
        }

        public override void UpdateState()
        {
            if (_phase == Phase.Planting || Time.time < _phaseEndsAt)
                return;

            if (_phase == Phase.Warning)
            {
                _phase = Phase.Recovering;
                _phaseEndsAt = Time.time + _data.DealTime;
                _owner.CoolTimeChecker.ResetLastAtk(_data.AttackType);
                _renderMd.PlayAnimation();
                _attacker.Strike(_owner.TargetPlayer, _data.Damage);
                return;
            }

            stateMachine.ChangeState(StateEnum.Chase);
        }

        public override void Exit()
        {
            if (_phase == Phase.Warning)
                _attacker.Clear();
            _owner.moveMd.RbCompo.constraints = _previousConstraints;
            _renderMd.PlayAnimation();
            base.Exit();
        }
    }
}
