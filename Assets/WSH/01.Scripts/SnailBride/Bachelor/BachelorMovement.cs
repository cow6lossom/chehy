using System.Collections;
using Tyu.Scripts;
using UnityEngine;

namespace WSH._01.Scripts.SnailBride.Bachelor
{
    public class BachelorMovement : BossMoveModule
    {
        public void Initialize(float speed)
        {
            Speed = speed;
        }

        public IEnumerator Rush(float time)
        {
            yield return new WaitForSeconds(time);
        }
    }
}
