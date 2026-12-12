using UnityEngine;

namespace WSH._01.Scripts.Tutorial
{
    public class TutorialInteraction : TutorialQuest
    {
        private InteractionAct _act;
        
        [SerializeField] private bool _interactionComplete; // 인터렉션하고 난 후에 활동
                                                            // 예시) 정비를 하기 위한 UI를 뛰우고 그것의 대한 활동
        
        public override void Awake()
        {
            base.Awake();

            _act = GetComponentInChildren<InteractionAct>();
        }

        public override void Mission()
        {
            base.Mission();
            
            if (_interactionComplete)
            {
                CompleteQuest();
            }
        }
    }
}
