using System;
using Tyu.Scripts;
using UnityEngine;

namespace WSH._01.Scripts.SnailBride
{
    public class SnailBrideMovement : BossMoveModule
    {
        private void Start()
        {
            StopMove();
        }

        public void Initialize(float speed)
        {
            Speed = speed;
        }
        
        public void Rush(Vector2 dir, float speed)
        {
            RbCompo.linearVelocity = dir * speed;
        }
    }
}
