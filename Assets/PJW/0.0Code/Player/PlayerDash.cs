using System;
using System.Collections;
using UnityEngine;

public class PlayerDash : MonoBehaviour
{
    [SerializeField] private float dashDelay = 0.5f;
    [SerializeField, Min(0f)] private float rechargeDelay = 2f;
    public const float ParryWindow = 0.16f;
    private float parryExpiresAt = float.NegativeInfinity;
    private PlayerMovment moveCompo;

    private Coroutine dashRoutine;

    private float previousSpeed;

    private int count;
    private float rechargeAt;

    private PlayerAnimation animationCompo;

    public bool IsDashing => dashRoutine != null;
    public bool HasAvailableDash => count < 2 || Time.time >= rechargeAt;

    public void Init(PlayerMovment moveCompo,PlayerAnimation animationn)
    {
        this.moveCompo = moveCompo;
        this.animationCompo = animationn;
    }

    public void Dash(Vector2 direction)
    {
        if (!HasAvailableDash) return;

        if (Time.time >= rechargeAt)
            count = 0;

        if (dashRoutine == null)
            previousSpeed = moveCompo.Speed;
        else
            StopCoroutine(dashRoutine);

        animationCompo.Play(direction);

        count++;
        parryExpiresAt = Time.time + ParryWindow;
        rechargeAt = Time.time + rechargeDelay;

        dashRoutine = StartCoroutine(DashUse());
    }

    private IEnumerator DashUse()
    {
        moveCompo.Speed = 13f;

        yield return new WaitForSeconds(dashDelay);

        moveCompo.Speed = previousSpeed;
        dashRoutine = null;
    }

    public void CancelDash()
    {
        if (dashRoutine != null)
        {
            StopCoroutine(dashRoutine);
            moveCompo.Speed = previousSpeed;
            dashRoutine = null;
        }

        count = 0;
        rechargeAt = 0f;
        parryExpiresAt = float.NegativeInfinity;
    }

    public bool TryParry()
    {
        if (!IsDashing || Time.time > parryExpiresAt)
            return false;

        parryExpiresAt = float.NegativeInfinity;
        count = 0;
        return true;
    }
}
