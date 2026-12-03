using Tyu.Scripts.Boss.FSM;
using Tyu.Scripts.Boss.RedbeanMouse;
using Tyu.Scripts.Modules;
using Tyu.Scripts.SO;
using UnityEngine;

public class WantedLegCurseState : HavingAnimeState
{
    private AttackSettingSO curseAttackData;
    private WantedLegController _owner;
    public WantedLegCurseState(AbstractStateMachine _stateMachine, string anim, RenderModule renderMd, AttackSettingSO attackData, WantedLegController owner) : base(_stateMachine, anim, renderMd)
    {
        curseAttackData = attackData;
        _owner = owner;
    }

    public override void Enter()
    {
        _owner.moveMd.StopMove();
        Vector2 direction = _owner.GetDirDistanceToPlayer().normalized;
        _renderMd.FlipX(direction);
        base.Enter();
    }
    public override void AnimationCallback()
    {
        _owner.ApplyCurseToPlayer();
    }
    

    public override void AnimationEndCallback()
    {
        _owner.CoolTimeChecker.ResetLastAtk(curseAttackData.AttackType);

        if (curseAttackData.DealTime <= 0f)
        {
            stateMachine.ChangeState(StateEnum.Chase);
            return;
        }
        
        _owner.StartRecovery(curseAttackData.DealTime);
    }
    

    public override void Exit()
    {
        base.Exit();
    }
    
    
}
