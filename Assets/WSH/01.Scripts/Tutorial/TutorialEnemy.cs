using System;
using UnityEngine;

namespace WSH._01.Scripts.Tutorial
{
    public class TutorialEnemy : TutorialQuest
    {
        [SerializeField] private Transform _dummyParent;
        
        [SerializeField] private DummyEnemy[] _dummys;

        private void OnEnable()
        {
            _dummyParent.gameObject.SetActive(true);
        }

        private void OnDisable()
        {
            _dummyParent.gameObject.SetActive(false);
        }

        public override void Mission()
        {
            base.Mission();

            foreach (DummyEnemy dummy in _dummys)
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
            
            _dummys = _dummyParent.GetComponentsInChildren<DummyEnemy>();
        }
    }
}
