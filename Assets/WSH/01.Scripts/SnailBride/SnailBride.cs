using UnityEngine;
using WSH._01.Scripts.SO;

namespace WSH._01.Scripts.SnailBride
{
    public class SnailBride : MonoBehaviour, IPlayerTransformReceiver
    {
        [SerializeField] private SnailBrideListSO _skillListSO;
        [SerializeField] private Transform _playerTrm;
        
        [SerializeField] private SnailBrideSkill _skills;
        [SerializeField] private SnailBrideMovement _movement;
        [SerializeField] private SnailBrideHealth _health;
        [SerializeField] private SnailBrideAnimation _animation;
        
        [SerializeField] private bool _secondPage;
        [SerializeField] private bool _allDie;
        private bool _initialized;
        
        [Header("Bachelor")]
        

        [SerializeField] private int _isLiveBachelorCount;

        private void Awake()
        {
            _isLiveBachelorCount = GetComponentsInChildren<Bachelor.Bachelor>(true).Length;

            _skills = GetComponentInChildren<SnailBrideSkill>();
            _movement = GetComponentInChildren<SnailBrideMovement>();
            _health = GetComponentInChildren<SnailBrideHealth>();
            _animation = GetComponent<SnailBrideAnimation>();
            
            _health.GetStat(_skillListSO.MaxHealth);
        }

        public void Initialize(Transform playerTransform)
        {
            if (_initialized || playerTransform == null)
                return;

            _playerTrm = playerTransform;
            _skills.SetValue(_skillListSO);
            _skills.Initialize(playerTransform);
            _movement.Initialize(_skillListSO.Speed);

            foreach (Bachelor.Bachelor bachelor in
                     GetComponentsInChildren<Bachelor.Bachelor>(true))
            {
                bachelor.Initialize(playerTransform);
            }

            _initialized = true;
        }
        
        private void Update()
        {
            if (!_initialized)
                return;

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
            _health.EnterSecondPhase();
            _skills.SecondPage();
        }

        void Dead()
        {
            _skills.Dead();
            gameObject.SetActive(false);
        }
    }
}
