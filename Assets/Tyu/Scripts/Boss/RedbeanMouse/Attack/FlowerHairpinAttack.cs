using System;
using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

public class FlowerHairpinAttack : MonoBehaviour
{
    [SerializeField] private List<FlowerAttack> flowers;
    [SerializeField] private TweenAnimationComponent warningAnim;

    private void Awake()
    {
        warningAnim.animation.Trigger();
    }
    
    public void Test() => Debug.Log("Test");
}