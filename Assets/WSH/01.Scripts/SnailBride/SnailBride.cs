using UnityEngine;
using WSH._01.Scripts.SO;

namespace WSH._01.Scripts.SnailBride
{
    public class SnailBride : MonoBehaviour
    {
        [SerializeField] private SnailBrideListSO _skillListSO;
        [SerializeField] private Transform _playerTrm;
        
        [SerializeField] private SnailBrideSkill _skills;
        [SerializeField] private SnailBrideMovement _movement;
        [SerializeField] private SnailBrideHealth _health;
        [SerializeField] private SnailBrideAnimation _animation;
        
        [SerializeField] private bool _secondPage;
        [SerializeField] private bool _allDie;
        
        [Header("Bachelor")]
        

        [SerializeField] private int _isLiveBachelorCount;

        private void Awake()
        {
            _isLiveBachelorCount = transform.GetChild(0).childCount;
            _playerTrm = GameObject.FindWithTag("Player").transform;

            _skills = GetComponentInChildren<SnailBrideSkill>();
            _movement = GetComponentInChildren<SnailBrideMovement>();
            _health = GetComponentInChildren<SnailBrideHealth>();
            _animation = GetComponent<SnailBrideAnimation>();
            
            _skills.SetValue(_skillListSO);
            _movement.Initialize(_skillListSO.Speed);
            _health.GetStat(_skillListSO.MaxHealth);
        }
        
        private void Update()
        {
            _movement.SetMoveDir(_playerTrm.position - transform.position);
            
            if (_secondPage)
                return;
            
            if (_isLiveBachelorCount <= 0 && _health._currentHp <= 2501)
            {
                AllDieBachelor();
            }

            if (_isLiveBachelorCount <= 0)
            {
                _skills.AllDie();
            }
        }

        private void OnEnable()
        {
            _health.OnDeath += Dead;
        }

        private void OnDisable()
        {
            _health.OnDeath -= Dead;
        }

        public void DieCount()
        {
            _isLiveBachelorCount--;
        }

        void AllDieBachelor()
        {
            _secondPage = true;
            _skills.SecondPage();
        }

        void Dead()
        {
            _skills.Dead();
        }
    }
}
