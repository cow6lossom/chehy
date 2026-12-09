using UnityEngine;

namespace Tyu.Scripts.Modules.Item
{
    public abstract class AbstractItem : MonoBehaviour
    {
        protected Player Owner;
        public abstract bool UseItem();
      
        public virtual void GetItem(Player player)
        {
            Owner = player;
        }
        
    }
}