using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace WSH._01.Scripts.Tutorial
{
    public class TutorialInteraction : TutorialQuest
    {
        [SerializeField] private Transform _pos;
        [SerializeField] private float _range;

        public override void Awake()
        {
            base.Awake();
            
            _pos = transform.GetChild(0).transform;
        }

        public override void Mission()
        {
            base.Mission();
            
            Collider2D range = Physics2D.OverlapCircle(_pos.position, _range, WhatIsPlayer);

            if (range != null)
            {
                if (Keyboard.current.fKey.wasPressedThisFrame)
                {
                    
                    CompleteQuest();
                }
            }
        }
    }
}
