using Tyu.Scripts.Boss.FSM;
using UnityEngine;

public class WantedLegRecoveryState : AbstractState
{
    private WantedLegController _owner;
    private float _recoveryEndTime;
    private bool isRecovering;
    public WantedLegRecoveryState(AbstractStateMachine _stateMachine, WantedLegController owner) : base(_stateMachine)
    {
        _owner = owner;
    }

    public void SetRecovery(float duration)
    {
        _recoveryEndTime = Time.time + duration;
    }

    public override void Enter()
    {
        _owner.moveMd.StopMove();
        isRecovering = true;
        base.Enter();
    }

    public override void UpdateState()
    {
        if (!isRecovering) return;

        if (Time.time >= _recoveryEndTime)
        {
            isRecovering = false;
            stateMachine.ChangeState(StateEnum.Chase);
        }
        base.UpdateState();
    }

    public override void Exit()
    {
        
        isRecovering = false;
        base.Exit();

    }


}
