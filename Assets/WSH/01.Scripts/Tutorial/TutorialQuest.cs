using System;
using UnityEngine;

namespace WSH._01.Scripts.Tutorial
{
    public abstract class TutorialQuest : MonoBehaviour
    {
        [field: SerializeField] public bool Complete { get; private set; }
        [field: SerializeField] public bool OnPopup { get; private set; }
        [field: SerializeField] public string Message { get; private set; }

        [field: SerializeField] public LayerMask WhatIsPlayer { get; private set; }

        public virtual void Awake()
        {
            WhatIsPlayer = LayerMask.GetMask("Player");
        
            Complete = false;
        }

        public virtual void Mission() // 미션
        {
            if (Complete)
                return;
        }
        
        public void CompleteQuest() // 퀘스트 클리어
        {
            Complete = true;
            Debug.Log("Mission Complete"); // 끝나고 지울 것
        }
    }
}
