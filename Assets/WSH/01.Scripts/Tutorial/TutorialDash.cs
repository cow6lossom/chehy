using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace WSH._01.Scripts.Tutorial
{
    public class TutorialDash : InteractionAct
    {
        public override void Update()
        {
            base.Update();
         
            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                StartCoroutine(Active());
            }
        }

        public override IEnumerator Active()
        {
            wasClick = true;
            yield return new WaitForSeconds(1f);
            tutorialInteraction.CompleteQuest();
        }
    }
}
