using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace WSH._01.Scripts.Tutorial
{
    public class TutorialMessage : TutorialQuest
    {
        private void Update()
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                CompleteQuest();
            }
        }
    }
}
