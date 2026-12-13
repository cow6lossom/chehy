using System.Collections.Generic;
using PrimeTween;
using Tyu.Modules;
using Tyu.Scripts.Boss.FSM;
using Tyu.Scripts.Modules;
using Tyu.Scripts.SO;
using UnityEngine;

namespace Tyu.Scripts.Boss.RedbeanMouse
{
    public class RedbeanMouseManyStab : HavingAnimeState
    {
        private RedbeanController _owner;
        private AttackSettingSO _firStab;
        private AttackSettingSO _dashStab;
        private AttackMoveSO _firMove;
        private AttackMoveSO _dashMove;
        private Vector2 _dir;
        private int _attackCount;
        private bool _isDashAttacking;
        private BossStateMachine stateMachine;
        
        public RedbeanMouseManyStab(AbstractStateMachine _stateMachine, string anim,RenderModule renderMd, 
            RedbeanController owner,List<AttackSettingSO> attacks, List<AttackMoveSO> moves)
            : base(_stateMachine, anim, renderMd)
        {
            _owner = owner;
            GetDatas.GetAttackData(attacks, AttackEnum.Stab, ref _firStab);
            GetDatas.GetAttackData(attacks, AttackEnum.DashStab, ref _dashStab);
            GetDatas.GetMoveData(moves, AttackEnum.Stab, ref _firMove);
            GetDatas.GetMoveData(moves, AttackEnum.DashStab, ref _dashMove);
            _owner.CoolTimeChecker.AddCoolTimer(AttackEnum.Stab, _firStab);
            stateMachine = _stateMachine as BossStateMachine;
        }


        public override void Enter()
        {
            base.Enter();
            _dir = _owner.GetDirToPlayer();
            _renderMd.FlipX(_dir);
            _isDashAttacking = false;
            _attackCount = 0;
            _owner.moveMd.OnTweenEnd -= EndAction;
            _owner.moveMd.OnTweenEnd += EndAction;

        }

        public override void UpdateState()
        {
            base.UpdateState();
            if (_isDashAttacking)
            {
                _owner.attackMd.TryAttack(_dashStab);
                _isDashAttacking = false;
            }
        }

        public override void AnimationCallback()
        {
            base.AnimationCallback();
            switch (_attackCount)
            {
                case 0: 
                case 1: 
                    _owner.attackMd.TryAttack(_firStab);
                    _renderMd.PauseAnimation();
                    _owner.moveMd.UseTween(_firMove, _dir);
                    break;
                case 2:
                    _isDashAttacking = true;
                    _renderMd.PauseAnimation();
                    _owner.moveMd.UseTween(_dashMove, _dir);
                    break;
            }

            _attackCount++;
        }

        public override void AnimationEndCallback()
        {
            base.AnimationEndCallback();
            stateMachine.ChangeToDealTime(AttackEnum.Stab, _firStab.DealTime);
        }

        private void EndAction()
        {
            _isDashAttacking = false;
            _renderMd.PlayAnimation();
        }

        public override void Exit()
        {
            _owner.moveMd.OnTweenEnd -= EndAction;
            base.Exit();
            _owner.CoolTimeChecker.ResetLastAtk(AttackEnum.Stab);
        }
    }
}
