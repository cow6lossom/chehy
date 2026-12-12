using System.Collections.Generic;
using Tyu.Scripts.Boss.FSM;
using Tyu.Scripts.Modules;
using Tyu.Scripts.SO;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Tyu.Scripts.Boss.RedbeanMouse
{
    public class RedbeanMouseChaseState : MovementState
    {
        private bool _lastAttackWasFlowerHairpin;
        private RedbeanController _owner;
        private Vector2 dir => _owner.TargetPlayer.position - _owner.transform.position;
        private float distance => Mathf.Abs((dir).magnitude);
        private List<AttackSettingSO> _firAttacks;
        private List<AttackSettingSO> _secAttacks;

        public RedbeanMouseChaseState(AbstractStateMachine _stateMachine, string anim,RenderModule _renderMd
        ,RedbeanController owner,List<AttackSettingSO> firstAttacks, List<AttackSettingSO> secAttacks
        ) : base(_stateMachine, anim,_renderMd)
        {
            _owner = owner;
            _firAttacks = firstAttacks;
            _secAttacks = secAttacks;
        }

        public override void UpdateState()
        {
            if (_owner.ChaseEnter())
                return;
            
            renderMd.FlipX(dir);
            if(distance <= _owner.bossStat.FirDistance)
                _owner.moveMd.StopMove();
            else
            {
                _owner.moveMd.StartMove();
                _owner.moveMd.SetMoveDir(dir.normalized);
            }
            
            base.UpdateState();
            if (!_owner._isSecPhase)
            {
                if (_owner.GetNoneCoolAttack.TryGetAttackData(distance, _firAttacks, out var data))
                {
                    Debug.Log(7);
                    stateMachine.ChangeState(data.Type);
                }
            }
            else
            {
                var excluded = _lastAttackWasFlowerHairpin ? AttackEnum.FlowerHairpin : AttackEnum.None;
                if (_owner.GetNoneCoolAttack.TryGetAttackData(distance, _secAttacks, out var data, excluded))
                {
                    _lastAttackWasFlowerHairpin = data.AttackType == AttackEnum.FlowerHairpin;
                    stateMachine.ChangeState(data.Type);
                }
            }
        }

        public override void Enter()
        {
            base.Enter();
            _owner.moveMd.StartMove();
            _owner.ChaseEnter();
        }

        public override void Exit()
        {
            base.Exit();
            _owner.moveMd.StopMove();
        }
    }
}
