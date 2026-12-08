using Tyu.Scripts.Modules.Item;
using UnityEngine;

public class SsambapItem : AbstractItem
{
    [SerializeField, Range(0f, 1f)]
    private float healRatio = 0.1f;

 
    public override bool UseItem()
    {
        if (Owner == null)
            return false;

        float healAmount = Owner.MaxHp * healRatio;
        Owner.HealHp(healAmount);
        
        return true;
    }
}
