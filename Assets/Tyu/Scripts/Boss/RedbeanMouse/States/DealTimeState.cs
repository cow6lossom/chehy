using System.Collections.Generic;
using Tyu.Scripts.Boss.FSM;
using Tyu.Scripts.Modules;
using Tyu.Scripts.SO;
using UnityEngine;

namespace Tyu.Scripts.Boss.RedbeanMouse
{
    public class DealTimeState : AbstractState
    {
        private Dictionary<AttackEnum, int> _dealTimeAnimDict;
        private RenderModule _renderMd;
        private BossMoveModule _moveMd;
        private int _currentHash;
        private float _startTime;
        private float _dealTime;
        private bool _isDealTime;
        private BossStateMachine stateMachine;
        private int idleHash =  Animator.StringToHash("Idle");
        
        public DealTimeState(AbstractStateMachine _stateMachine, RenderModule renderMd, BossMoveModule moveMd, DealTimeAnimListSO data) : base(_stateMachine)
        {
            _dealTimeAnimDict = new();
            _renderMd = renderMd;
            _moveMd = moveMd;
            foreach (var anim in data.DealTimeAnims)
                AddDealtTimeAnim(anim.Type, anim.dealTimeAnim);
            stateMachine = _stateMachine as BossStateMachine;
            stateMachine.GetDealTimeState(this);
        }

        private void AddDealtTimeAnim(AttackEnum key, string dealtTimeAnim) => _dealTimeAnimDict.TryAdd(key, Animator.StringToHash(dealtTimeAnim));
        public void StartDealTime(AttackEnum key, float dealTime)
        {
            _isDealTime = true;
            _startTime = Time.time;
            _dealTime = dealTime;
            _moveMd.StopMove();
            _currentHash = _dealTimeAnimDict[key];
            _renderMd.PlayAnimation();
            _renderMd.ChangeAnimBool(_currentHash, true);
        }

        public override void UpdateState()
        {
            if (_isDealTime && Time.time >= _startTime + _dealTime)
            {
                _isDealTime = false;
                if(_currentHash != idleHash)
                    _renderMd.ChangeAnimBool(_currentHash, false);
            }
            else if (!_isDealTime && Time.time >=  _startTime + _dealTime)
                stateMachine.ChangeState(StateEnum.Idle);
        }

        public override void AnimationEndCallback()
        {
            base.AnimationEndCallback();
            if (!_isDealTime)
            {
                stateMachine.ChangeState(StateEnum.Idle);
            }
        }

        public override void Exit()
        {
            base.Exit();
            if(_currentHash != idleHash)
                _renderMd.ChangeAnimBool(_currentHash, false);
        }
    }
}
