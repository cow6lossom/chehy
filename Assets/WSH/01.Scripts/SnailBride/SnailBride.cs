using UnityEngine;
using WSH._01.Scripts.SO;

namespace WSH._01.Scripts.SnailBride
{
    public class SnailBride : MonoBehaviour
    {
        [SerializeField] private SnailBrideListSO _skillList;
        
        [SerializeField] private SnailBrideSkill _skills;
        [SerializeField] private SnailBrideMovement _movement;
        [SerializeField] private SnailBrideHealth _health;
        [SerializeField] private SnailBrideAnimation _animation;
        
        [SerializeField] private bool _secondPage;
        
        [Header("Bachelor")]
        

        [SerializeField] private int _isLiveBachelorCount;

        private void Awake()
        {
            _isLiveBachelorCount = transform.GetChild(0).childCount;

            _skills = GetComponentInChildren<SnailBrideSkill>();
            _movement = GetComponentInChildren<SnailBrideMovement>();
            _health = GetComponentInChildren<SnailBrideHealth>();
            _animation = GetComponent<SnailBrideAnimation>();
            
            _skills.SetValue(_skillList);
        }

        private void Update()
        {
            if (_secondPage)
                return;
            
            if (_isLiveBachelorCount <= 0 && _health._currentHp <= 2501)
            {
                AllDieBachelor();
            }
        }

        private void OnEnable()
        {
            EnableTarget();
        }

        private void OnDisable()
        {
            DisableTarget();
        }

        public void DieCount()
        {
            _isLiveBachelorCount--;
        }
        
        void AllDieBachelor()
        {
            if(_health._currentHp <= 2501)
                _secondPage = true;
        }

        void DisableTarget()
        {
            
        }

        void EnableTarget()
        {
            
        }
    }
}
