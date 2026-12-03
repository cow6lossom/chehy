using Tyu.Scripts.Boss.FSM;
using Tyu.Scripts.Boss.RedbeanMouse;
using Tyu.Scripts.Modules;
using Tyu.Scripts.SO;
using UnityEngine;

public class WantedLegChargeState : HavingAnimeState //돌진 패턴
{

    private AttackMoveSO _moveSo;
    private AttackSettingSO _chargeA;
    private WantedLegController _owner;

    private Vector2 chargeDirection;
    public WantedLegChargeState(AbstractStateMachine stateMachine, string anim, AttackMoveSO moveSO, AttackSettingSO attackSetting, RenderModule renderMd, WantedLegController owner) : base(stateMachine, anim, renderMd)
    {
        _moveSo = moveSO;
        _chargeA = attackSetting;
        _owner = owner;
    }

    public override void Enter()
    {
        chargeDirection = _owner.GetDirDistanceToPlayer().normalized;
        _renderMd.FlipX(chargeDirection);
        _owner.moveMd.StopMove();
        
        base.Enter();
    }

    public override void UpdateState()
    {
        
    }

    public override void AnimationCallback()
    {
        _owner.moveMd.UseTween(_moveSo, chargeDirection);
        _owner.attackMd.TryAttack(_chargeA);
    }

    public override void AnimationEndCallback()
    {
        _owner.CoolTimeChecker.ResetLastAtk(_chargeA.AttackType);
        
        _owner.StartRecovery(_chargeA.DealTime);
    }
    
}
