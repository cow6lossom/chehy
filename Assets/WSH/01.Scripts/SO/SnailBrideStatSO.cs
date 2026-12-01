using UnityEngine;

namespace WSH._01.Scripts.SO
{
    [CreateAssetMenu(fileName = "SnailBrideStatSO", menuName = "SO/SnailBrideStatSO")]
    public class SnailBrideStatSO : ScriptableObject
    {
        public float Damage { get; set; } // 공격력
        public float Range { get; set; } // 범위
        public float ReadyTime { get; set; } // 예고 시간
        public float RecoveryTime { get; set; } // 공격 후 회복 시간
    }
}
