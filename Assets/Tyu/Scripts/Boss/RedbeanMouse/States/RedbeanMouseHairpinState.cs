using System.Collections.Generic;
using Tyu.Scripts.Boss.FSM;
using Tyu.Scripts.Modules;
using Tyu.Scripts.SO;
using UnityEngine;

namespace Tyu.Scripts.Boss.RedbeanMouse
{
    public class RedbeanMouseHairpinState : HavingAnimeState
    {
        private const float WarningDuration = 1f / 3f;
        private static readonly int ReturningHash = Animator.StringToHash("HairpinReturning");

        private readonly BossStateMachine _bossStateMachine;
        private readonly AttackSettingSO _data;
        private readonly RedbeanController _owner;
        private readonly RedbeanMouseHairpin _hairpin;

        private RigidbodyConstraints2D _previousConstraints;
        private Vector2 _throwDestination;
        private Vector2 _returnDestination;
        private float _warningUntil;
        private Phase _phase;

        private enum Phase
        {
            ThrowWarning,
            Throwing,
            ReturnWarning,
            Returning
        }

        public RedbeanMouseHairpinState(BossStateMachine stateMachine, string anim,
            RenderModule renderMd, List<AttackSettingSO> attacks, RedbeanController owner,
            RedbeanMouseHairpin hairpin) : base(stateMachine, anim, renderMd)
        {
            GetDatas.GetAttackData(attacks, AttackEnum.HairPin, ref _data);
            _bossStateMachine = stateMachine;
            _owner = owner;
            _hairpin = hairpin;
            _hairpin.Init(_data, _owner.TargetPlayer);
            _owner.CoolTimeChecker.AddCoolTimer(AttackEnum.HairPin, _data);
        }

        public override void Enter()
        {
            base.Enter();
            _owner.moveMd.StopMove();
            var body = _owner.moveMd.RbCompo;
            _previousConstraints = body.constraints;
            body.constraints = RigidbodyConstraints2D.FreezeAll;

            var origin = body.position;
            Vector2 direction = _owner.TargetPlayer.position;
            direction = (direction - origin).normalized;
            if (direction == Vector2.zero)
                direction = _owner.transform.right;

            _throwDestination = origin + direction * _hairpin.ShootingRange;
            _hairpin.PrepareThrow(origin, _throwDestination);
            _phase = Phase.ThrowWarning;
            _warningUntil = Time.time + WarningDuration;
        }

        public override void UpdateState()
        {
            if (Time.time < _warningUntil)
                return;

            if (_phase == Phase.ThrowWarning)
            {
                _phase = Phase.Throwing;
                _hairpin.Shoot(_throwDestination, WarnReturn);
            }
            else if (_phase == Phase.ReturnWarning)
            {
                _phase = Phase.Returning;
                _hairpin.Returning(_returnDestination, Returned);
            }
        }

        private void WarnReturn()
        {
            _returnDestination = _owner.moveMd.RbCompo.position;
            _hairpin.WarnReturn(_returnDestination);
            _renderMd.ChangeAnimBool(ReturningHash, true);
            _phase = Phase.ReturnWarning;
            _warningUntil = Time.time + WarningDuration;
        }

        private void Returned()
        {
            _bossStateMachine.ChangeToDealTime(_data.AttackType, _data.DealTime);
        }

        public override void Exit()
        {
            _hairpin.Hide();
            _owner.moveMd.RbCompo.constraints = _previousConstraints;
            _renderMd.ChangeAnimBool(ReturningHash, false);
            base.Exit();
            _owner.CoolTimeChecker.ResetLastAtk(_data.AttackType);
        }
    }
}
