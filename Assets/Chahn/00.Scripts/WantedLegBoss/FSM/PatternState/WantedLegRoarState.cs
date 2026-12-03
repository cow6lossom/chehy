using Tyu.Scripts.Boss.FSM;
using Tyu.Scripts.Boss.RedbeanMouse;
using Tyu.Scripts.Modules;
using Tyu.Scripts.SO;
using UnityEngine;

public class WantedLegRoarState : HavingAnimeState
{
    
    private WantedLegController _owner;
    private AttackSettingSO _roarAttackData;
    public WantedLegRoarState(AbstractStateMachine _stateMachine, string anim, RenderModule renderMd, AttackSettingSO roarAttack, WantedLegController owner) : base(_stateMachine, anim, renderMd)
    {
        _roarAttackData = roarAttack;
        _owner = owner;
    }

    public override void Enter()
    {
        _owner.moveMd.StopMove();
        base.Enter();
    }


    public override void AnimationCallback()
    {
        _owner.attackMd.TryAttack(_roarAttackData);
        
        //플레이어 이동속도 감소
        //플레이어 대시 및 공격 금지
        //카메라 흔들림
    }

    public override void AnimationEndCallback()
    {
        _owner.CoolTimeChecker.ResetLastAtk(AttackEnum.Roar);
        stateMachine.ChangeState(StateEnum.Chase);
    }

    public override void Exit()
    {
        base.Exit();
    }
}
