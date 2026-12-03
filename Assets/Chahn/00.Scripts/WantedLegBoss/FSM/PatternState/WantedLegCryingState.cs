using Tyu.Scripts.Boss.FSM;
using Tyu.Scripts.Boss.RedbeanMouse;
using Tyu.Scripts.Modules;
using UnityEngine;

public class WantedLegCryingState : HavingAnimeState
{
    public WantedLegCryingState(AbstractStateMachine _stateMachine, string anim, RenderModule renderMd,  WantedLegController owner) : base(_stateMachine, anim, renderMd)
    {
       
    }

   
}
