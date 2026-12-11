using UnityEngine;

namespace WSH._01.Scripts.Tutorial
{
    public class TutorialKill : TutorialQuest
    {
        [SerializeField] private DummyEnemy dummyEnemy;

        public override void Mission()
        {
            base.Mission();

            if (!dummyEnemy.IsLive)
                CompleteQuest();
        }
    }
}
