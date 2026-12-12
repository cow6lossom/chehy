using System.Collections;
using UnityEngine;

namespace WSH._01.Scripts.Tutorial
{
    public abstract class InteractionAct : MonoBehaviour
    {
        public TutorialInteraction tutorialInteraction;

        public bool wasClick;
        
        private void Awake()
        {
            tutorialInteraction = GetComponentInParent<TutorialInteraction>();
        }

        public virtual void Update()
        {
            if (wasClick)
                return;
        }

        public virtual IEnumerator Active()
        {
            yield return new WaitForSeconds(0);
        }
    }
}
