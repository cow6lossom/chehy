using System.Collections.Generic;
using Tyu.Scripts.Boss;
using Tyu.Scripts.Boss.FSM;
using Tyu.Scripts.Boss.RedbeanMouse;
using Tyu.Scripts.Modules;
using Tyu.Scripts.SO;
using UnityEngine;

public class WantedLegChaseState : MovementState
{
    private WantedLegController _owner;
    private List<AttackSettingSO> _attackSettingList;
    
    public WantedLegChaseState(AbstractStateMachine stateMachine, string anim, RenderModule renderMd, List<AttackSettingSO> attackSetting, WantedLegController owner) : base(stateMachine, anim, renderMd)
    {
        _owner = owner;
        _attackSettingList = attackSetting;
        
    }

    public override void Enter()
    {
        base.Enter();
        _owner.moveMd.StartMove();
    }

    public override void UpdateState()
    {
        base.UpdateState();
        
        Vector2 toPlayer = _owner.GetDirDistanceToPlayer();
        float distance = toPlayer.magnitude;
        Vector2 dir = toPlayer.normalized;
        
        renderMd.FlipX(dir);

        if (_owner.CanStartCrying)
        {
            _owner.MarkCryingStarted();
            stateMachine.ChangeState(StateEnum.Crying);
            return;
        }

        if (_owner.CanUseRoar())
        {
            stateMachine.ChangeState(StateEnum.Roar);
            return;
        }
        
        if (_owner.GetNoneCoolAttack.TryGetAttackData(distance, _attackSettingList, out AttackSettingSO attackData))
        {
            stateMachine.ChangeState(attackData.Type);
            return;
        }
        
        _owner.moveMd.SetMoveDir(dir);
    }

    public override void Exit()
    {
        base.Exit();
        _owner.moveMd.StopMove();
        
    }

   
}
