using System;
using System.Collections;
using UnityEngine;

public class PlayerDash : MonoBehaviour
{
    [SerializeField] private float dashDelay = 0.25f;
    private PlayerMovment moveCompo;

    private Coroutine dashRoutine;

    private float previousSpeed;

    private int count;

    private PlayerAnimation animationCompo;

    public bool IsDashing => dashRoutine != null;
    public bool HasAvailableDash => count < 2;

    public void Init(PlayerMovment moveCompo,PlayerAnimation animationn)
    {
        this.moveCompo = moveCompo;
        this.animationCompo = animationn;
    }

    public void Dash(Vector2 direction)
    {
        if (!HasAvailableDash) return;

        if (dashRoutine == null)
            previousSpeed = moveCompo.Speed;
        else
            StopCoroutine(dashRoutine);

        animationCompo.Play(direction);

        count++;

        dashRoutine = StartCoroutine(DashUse());
    }

    private IEnumerator DashUse()
    {
        moveCompo.Speed = 17f;

        yield return new WaitForSeconds(dashDelay);

        moveCompo.Speed = previousSpeed;
        count = 0;
        dashRoutine = null;
    }

    public void CancelDash()
    {
        if (dashRoutine == null) return;

        StopCoroutine(dashRoutine);

        moveCompo.Speed = previousSpeed;

        dashRoutine = null;
        count = 0;
    }
}
