using System.Collections.Generic;
using Tyu.Scripts.Boss.FSM;
using Tyu.Scripts.Boss.RedbeanMouse;
using Tyu.Scripts.Modules;
using Tyu.Scripts.SO;
using UnityEngine;

public class WantedLegIdleState : MovementState
{
    private WantedLegController _owner;
    
    public WantedLegIdleState(AbstractStateMachine _stateMachine, string anim, RenderModule _renderMd
        ,WantedLegController owner)
     : base(_stateMachine, anim,_renderMd)
    {
        _owner = owner;
    }
    

    public override void UpdateState()
    {
        base.UpdateState();
    }
}
