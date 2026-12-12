using System.Collections.Generic;
using Tyu.Scripts.Boss.FSM;
using Tyu.Scripts.Modules;
using Tyu.Scripts.SO;
using UnityEngine;

namespace Tyu.Scripts.Boss.RedbeanMouse
{
    enum HairpinState
    {
        Start,
        Targeting,
        Shoot,
        ReturnTargeting,
        Return,
    }
    
    
    public class RedbeanMouseHairpinState : HavingAnimeState
    {
        protected BossStateMachine stateMachine;
        private AttackSettingSO _data;
        private RedbeanController _owner;
        private RedbeanMouseHairpin _hairpin;
        private HairpinState _curState;
        
        public RedbeanMouseHairpinState(BossStateMachine _stateMachine, string anim,
            RenderModule renderMd, List<AttackSettingSO> attacks, RedbeanController owner,
            RedbeanMouseHairpin hairpin) : base(_stateMachine, anim, renderMd)
        {
            GetDatas.GetAttackData(attacks, AttackEnum.HairPin, ref _data);
            _curState = HairpinState.Start;
            stateMachine = _stateMachine;
            _owner = owner;
            _hairpin = hairpin;
            _owner.CoolTimeChecker.AddCoolTimer(AttackEnum.HairPin, _data);
        }

        public override void Enter()
        {
            base.Enter();
            _curState = HairpinState.Start;
            
            _owner.moveMd.StopMove();
        }
        public override void AnimationCallback()
        {
            base.AnimationCallback();
            switch (_curState)
            {
                case HairpinState.Start:
                    _renderMd.PauseAnimation();
                    _hairpin.ReplayAnim += PlayAnim;
                    _curState = HairpinState.Targeting;
                    _hairpin.Init(_data, _owner.TargetPlayer);
                    break;
                case  HairpinState.Targeting:
                    _hairpin.Shoot();
                    _curState = HairpinState.ReturnTargeting;
                    break;
                case HairpinState.ReturnTargeting:
                    _curState = HairpinState.Return;
                    if (_hairpin.FlightFinished)
                        break;
                    _hairpin.ReplayAnim += PlayAnim;
                    _renderMd.PauseAnimation();
                    break;
            }
        }

        private void PlayAnim()
        {
            _renderMd.PlayAnimation();
            _hairpin.ReplayAnim -=PlayAnim;
        }

        public override void AnimationEndCallback()
        {
            base.AnimationEndCallback();
            stateMachine.ChangeToDealTime(AttackEnum.HairPin, _data.DealTime);
        }

        public override void Exit()
        {
            _hairpin.ReplayAnim -= PlayAnim;
            base.Exit();
            _owner.CoolTimeChecker.ResetLastAtk(_data.AttackType);
        }
    }
}
