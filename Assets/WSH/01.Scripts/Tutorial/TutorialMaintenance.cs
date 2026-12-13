using UnityEngine;
using UnityEngine.InputSystem;

namespace WSH._01.Scripts.Tutorial
{
    public class TutorialMaintenance : InteractionAct
    {
        [SerializeField] private float _range;
        
        public override void Update()
        {
            base.Update();

            Collider2D range = Physics2D.OverlapCircle(transform.position, _range, tutorialInteraction.WhatIsPlayer);
            
            if (Keyboard.current.fKey.wasPressedThisFrame && range != null )
            {
                
            }
        }
    }
}
