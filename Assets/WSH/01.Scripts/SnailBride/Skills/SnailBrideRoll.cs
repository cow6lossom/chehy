using UnityEngine;
using WSH._01.Scripts.SO;

namespace WSH._01.Scripts.SnailBride.Skills
{
    public class SnailBrideRoll : MonoBehaviour
    {
        [SerializeField] private float _damage;
        [SerializeField] private float _range;
        [SerializeField] private float _readyTime;
        [SerializeField] private float _recoverlyTime;
        
        
        
        public void GetStat(SnailBrideStatSO stat)
        {
            _damage = stat.Damage;
            _range = stat.Range;
            _readyTime = stat.ReadyTime;
            _recoverlyTime = stat.RecoveryTime;
        }
    }
}
