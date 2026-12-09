using System;
using UnityEngine;

public class PlayerItemEffect : MonoBehaviour
{
    public bool HasOneHitShield {get; private set;}
    public event Action OnShieldBlocked;

    public void ResetEffects()
    {
        HasOneHitShield = false;
    }
    public void ActivateOneHitShield()
    {
        HasOneHitShield = true;
    }

    public bool TryBlockDamage()
    {
        if (!HasOneHitShield) return false;
        
        HasOneHitShield = false;
        OnShieldBlocked?.Invoke();
        return true;

    }
    
    
    
}
