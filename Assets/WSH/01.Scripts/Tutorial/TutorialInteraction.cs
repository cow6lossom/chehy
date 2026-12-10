using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace WSH._01.Scripts.Tutorial
{
    public class TutorialInteraction : TutorialQuest
    {
        [SerializeField] private Transform _pos;
        
        [SerializeField] private float _range;
        
        [SerializeField] private bool _onInteraction;

        public override void Mission()
        {
            base.Mission();
            
            Collider2D range = Physics2D.OverlapCircle(_pos.position, _range, WhatIsPlayer);

            if (range != null)
            {
                // 아마 바뀔듯
                
                // if (Keyboard.current.fKey.wasPressedThisFrame)
                // {
                //     CompleteQuest();
                // }
            }
        }
    }
}
