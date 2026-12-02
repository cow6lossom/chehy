using Tyu.Scripts;

namespace WSH._01.Scripts.SnailBride
{
    public class SnailBrideMovement : BossMoveModule
    {
        private void Start()
        {
            StopMove();
        }

        public void Initialize(float speed)
        {
            Speed = speed;
        }
    }
}
