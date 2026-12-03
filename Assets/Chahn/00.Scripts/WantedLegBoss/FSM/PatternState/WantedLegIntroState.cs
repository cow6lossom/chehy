using Tyu.Scripts.Boss.FSM;
using Tyu.Scripts.Boss.RedbeanMouse;
using Tyu.Scripts.Modules;
using UnityEngine;

public class WantedLegIntroState : MovementState
{
    private WantedLegController _owner;
  
    public WantedLegIntroState(AbstractStateMachine stateMachine, string anim, RenderModule renderMd, WantedLegController owner) : base(stateMachine, anim, renderMd)
    {
        _owner = owner;
    }

    public override void AnimationEndCallback()
    {
        _owner.CompleteIntro();
        stateMachine.ChangeState(StateEnum.Chase);
    }
}
