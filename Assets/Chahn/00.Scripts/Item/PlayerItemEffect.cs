using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerItemEffect : MonoBehaviour
{
    [SerializeField] private GameObject playerKnotEffect;
    [SerializeField] private Animator playerKnotAnim;
    [SerializeField] private float animationLength;
    public bool HasOneHitShield {get; private set;}
    public event Action OnShieldBlocked;
    
    private void Awake()
    {
        // 게임 시작 시 표시되지 않게 한다.
        playerKnotEffect.SetActive(false);
    }

    public void ResetEffects()
    {
        HasOneHitShield = false;
        playerKnotEffect.SetActive(false);
    }
    public void ActivateOneHitShield()
    {
        HasOneHitShield = true;
        StartCoroutine(ActivateKnotEffectRoutine());
    }

    public bool TryBlockDamage()
    {
        if (!HasOneHitShield) return false;
        
        HasOneHitShield = false;
        OnShieldBlocked?.Invoke();
        return true;

    }

    private IEnumerator ActivateKnotEffectRoutine()
    {
        playerKnotEffect.SetActive(true);
        playerKnotAnim.SetTrigger("ActivateEffect");

        yield return new WaitForSeconds(animationLength);
        
        playerKnotEffect.SetActive(false);
    }
}
