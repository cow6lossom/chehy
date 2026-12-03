using UnityEngine;
using WSH._01.Scripts.SO;

namespace WSH._01.Scripts.SnailBride.Skills
{
    public class SnailBrideRoll : MonoBehaviour
    {
        [SerializeField] private float _damage;
        [SerializeField] private float _range;
        public float readyTime;
        public float recoverlyTime;
        
        
        
        public void GetStat(SnailBrideStatSO stat)
        {
            _damage = stat.Damage;
            _range = stat.Range;
            readyTime = stat.ReadyTime;
            recoverlyTime = stat.RecoveryTime;
        }
    }
}
