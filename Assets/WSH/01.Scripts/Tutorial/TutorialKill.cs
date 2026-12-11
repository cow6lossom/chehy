using System;
using UnityEngine;

namespace WSH._01.Scripts.Tutorial
{
    public class TutorialKill : TutorialQuest
    {
        [SerializeField] private Transform _dummyParent;
        
        [SerializeField] private DummyEnemy[] _dummyEnemy;

        public override void Mission()
        {
            base.Mission();

            foreach (DummyEnemy dummy in _dummyEnemy)
            {
                if (dummy.IsLive)
                    return;
            } 
            
            CompleteQuest();
        }

        private void OnValidate()
        {
            if (_dummyParent == null)
                return;

            _dummyEnemy = _dummyParent.GetComponentsInChildren<DummyEnemy>();
        }
    }
}
