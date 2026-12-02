using System.Collections.Generic;
using Key._00.Scripts.Skill;
using Tyu.Scripts.Boss.FSM;
using Tyu.Scripts.Modules;
using Tyu.Scripts.SO;

namespace Tyu.Scripts.Boss.RedbeanMouse
{
    public class RedBeanMouseLotusTwo: HavingAnimeState
    {
        private RedbeanController _owner;
        private AttackSettingSO _data;
        private LotusFlower2 _usingFlower;
        private RedBeanLotusMaker _maker;
        private BossStateMachine stateMachine;
        
        public RedBeanMouseLotusTwo(AbstractStateMachine _stateMachine, string anim, RenderModule renderMd, 
            RedbeanController owner,List<AttackSettingSO> attacks, RedBeanLotusMaker maker) : base(_stateMachine, anim, renderMd)
        {
            _maker = maker;
            _owner = owner;
            stateMachine = _stateMachine as BossStateMachine; 
            GetDatas.GetAttackData(attacks, AttackEnum.Lotus, ref _data);
            GetDatas.GetAttackData(_data.RandomPatterns, AttackEnum.Lotus2, ref _data);
            _owner.CoolTimeChecker.AddCoolTimer(AttackEnum.Lotus2, _data);
        }
        
        public override void AnimationCallback()
        {
            base.AnimationCallback();
        }

        public override void AnimationEndCallback()
        {
            base.AnimationEndCallback();
            _usingFlower = _maker.MakeLotus2(_owner.transform.position);
            _usingFlower.gameObject.SetActive(true);
            _usingFlower.Initialize(_owner.GetDirToPlayer(), _data, _owner.transform.position);
            _usingFlower.OnAttackEnd += EndAttack;
        }

        private void EndAttack()
        {
            _usingFlower.OnAttackEnd -= EndAttack;
        }
        
        
    }
}
