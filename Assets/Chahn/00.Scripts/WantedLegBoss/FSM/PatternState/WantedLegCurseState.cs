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

    public override void AnimationCallback()
    {
        //_owner.ApplyCurseToPlayer();
    }
}
