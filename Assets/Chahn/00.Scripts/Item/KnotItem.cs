using Tyu.Scripts.Modules.Item;
using UnityEngine;

public class KnotItem : AbstractItem
{
    private PlayerItemEffect playerItemEffect => Owner.ItemEffect;
    public override bool UseItem()
    {
        if (Owner == null) return false;

        if (playerItemEffect == null) return false;
        
        playerItemEffect.ActivateOneHitShield();
        return true;
    }
}
