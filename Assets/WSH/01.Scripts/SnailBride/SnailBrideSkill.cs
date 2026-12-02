using UnityEngine;
using WSH._01.Scripts.SnailBride.Skills;
using WSH._01.Scripts.SO;

namespace WSH._01.Scripts.SnailBride
{
    public class SnailBrideSkill : MonoBehaviour
    {
        [Header("Page 1")]
        [SerializeField] private SnailBrideHandActive _handActive;
        [SerializeField] private SnailBrideRoll _roll;
        [SerializeField] private SnailBrideRotation _rotation;

        private void Awake()
        {
            _handActive = GetComponentInChildren<SnailBrideHandActive>();
            _roll = GetComponentInChildren<SnailBrideRoll>();
            _rotation = GetComponentInChildren<SnailBrideRotation>();
        }

        public void SetValue(SnailBrideListSO stat)
        {
            _handActive.GetStat(stat.BachelorList[0]);
            _roll.GetStat(stat.BachelorList[1]);
            _rotation.GetStat(stat.BachelorList[2]);
        }
    }
}
