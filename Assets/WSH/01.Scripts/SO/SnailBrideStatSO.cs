using UnityEngine;

namespace WSH._01.Scripts.SO
{
    [CreateAssetMenu(fileName = "SnailBrideStatSO", menuName = "SO/SnailBrideStatSO")]
    public class SnailBrideStatSO : ScriptableObject
    {
        [field:SerializeField] public float Damage { get; private set; } // 공격력
        [field:SerializeField] public float Range { get; private set; } // 범위
        [field:SerializeField] public float ReadyTime { get; private set; } // 예고 시간
        [field:SerializeField] public float RecoveryTime { get; private set; } // 공격 후 회복 시간
        [field:SerializeField] public float CoolTime { get; private set; } // 쿨타임
    }
}
