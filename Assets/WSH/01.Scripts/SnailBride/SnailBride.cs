using System;
using UnityEngine;
using WSH._01.Scripts.SO;

namespace WSH._01.Scripts.SnailBride
{
    public class SnailBride : MonoBehaviour
    {
        [SerializeField] private SnailBrideListSO _skillList;
        
        [SerializeField] private SniailBrideSkill _skills;
        [SerializeField] private bool _secondPage;
        
        [Header("Bachelor")]
        

        [SerializeField] private int _isLiveBachelorCount;

        private void Awake()
        {
            _isLiveBachelorCount = transform.GetChild(0).childCount;
        }

        private void OnEnable()
        {
            
        }

        private void OnDisable()
        {
            
        }

        private void Update()
        {
            if (!_secondPage)
                return;
        }

        public void DieCount()
        {
            _isLiveBachelorCount--;
            
            if(_isLiveBachelorCount <= 0)
                AllDieBachelor();
        }
        
        void AllDieBachelor()
        {
            _secondPage = true;
        }

        void SkillDataSet(bool value)
        {
            
            
            if (!value)
                return;
            
            
        }

        void DisableTarget()
        {
            
        }

        void EnableTarget()
        {
            
        }
    }
}
