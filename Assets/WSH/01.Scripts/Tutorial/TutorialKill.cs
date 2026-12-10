using UnityEngine;

namespace WSH._01.Scripts.Tutorial
{
    public class TutorialKill : TutorialQuest
    {
        [SerializeField] private EnemyDummy _dummy;

        public override void Mission()
        {
            base.Mission();

            if (!_dummy.IsLive)
            {
                CompleteQuest();
            }
        }
    }
}
