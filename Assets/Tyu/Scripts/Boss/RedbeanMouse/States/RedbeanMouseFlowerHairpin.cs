using System.Collections.Generic;
using Key._00.Scripts.Skill;
using Tyu.Scripts.Boss.FSM;
using Tyu.Scripts.Modules;
using Tyu.Scripts.SO;

namespace Tyu.Scripts.Boss.RedbeanMouse
{
    public class RedbeanMouseFlowerHairpin : HavingAnimeState
    {
        private RedbeanController _owner;
        private AttackSettingSO _data;
        private  BossStateMachine  stateMachine;
        private FlowerHairpin _attacker;
        public RedbeanMouseFlowerHairpin(AbstractStateMachine _stateMachine, string anim, RenderModule renderMd, 
            RedbeanController owner,List<AttackSettingSO> attacks, FlowerHairpin attacker) :
            base(_stateMachine, anim, renderMd)
        {
            
            stateMachine = _stateMachine as  BossStateMachine;
            GetDatas.GetAttackData(attacks, AttackEnum.FlowerHairpin, ref _data);
            _owner = owner;
            _attacker = attacker;
            _owner.CoolTimeChecker.AddCoolTimer(AttackEnum.FlowerHairpin, _data);
        }

        public override void Enter()
        {
            base.Enter();
        }

        public override void AnimationCallback()
        {
            base.AnimationCallback();
            _renderMd.PauseAnimation();
            _attacker.Initialize();
            _attacker.OnAttackend += EndAction;
        }

        public override void AnimationEndCallback()
        {
            base.AnimationEndCallback();
            stateMachine.ChangeToDealTime(AttackEnum.FlowerHairpin, _data.DealTime);
        }

        public override void Exit()
        {
            base.Exit();
            _owner.CoolTimeChecker.ResetLastAtk(AttackEnum.FlowerHairpin);
        }

        private void EndAction()
        {
            _renderMd.PauseAnimation();
            _attacker.OnAttackend -= EndAction;
        }
    }
}