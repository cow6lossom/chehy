using System;
using PrimeTween;
using Tyu.Scripts.SO;
using UnityEngine;

namespace Tyu.Scripts
{
    public class BossMoveModule : MovementModule
    {
        private bool _isStopped = true;
        private Tween _moveTween;
        public event Action OnTweenEnd;

        private void FixedUpdate()
        {
            if(!_isStopped)
                TryMove();
        }

        public override void StopMove()
        {
            base.StopMove();
            _isStopped = true;
        }

        public void StartMove()
        {
            _isStopped = false;
        }

        public void UseTween(AttackMoveSO data, Vector2 dir)
        {
            // 이전 공격 이동이 남은 상태에서 새 Tween이 겹치지 않도록 먼저 정리한다
            CancelTween();

            Debug.Log(data.Distance);
            dir.Normalize();
            var twData = data.Setting;
            twData.startFromCurrent = true;
            twData.endValue = (RbCompo.position + dir * data.Distance);
            Debug.Log($"pos={RbCompo.position}, dir={dir}, distance={data.Distance}, end={twData.endValue}");
            _moveTween = Tween.RigidbodyMovePosition(RbCompo, twData)
                .OnComplete(this, moveModule => moveModule.HandleTweenCompleted());
        }

        public void CancelTween()
        {
            if (_moveTween.isAlive)
                _moveTween.Stop();

            _moveTween = default;
        }

        private void HandleTweenCompleted()
        {
            _moveTween = default;
            OnTweenEnd?.Invoke();
        }

        private void OnDisable()
        {
            CancelTween();
        }
    }
}
