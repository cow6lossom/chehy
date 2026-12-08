using System;
using System.Collections;
using UnityEngine;

public class PlayerDash : MonoBehaviour
{
    private PlayerMovment moveCompo;

    private Coroutine dashRoutine;

    private float previousSpeed;

    private int count;

    private PlayerAnimation animationCompo;

    public bool IsDashing => dashRoutine != null;

    public void Init(PlayerMovment moveCompo,PlayerAnimation animationn)
    {
        this.moveCompo = moveCompo;
        this.animationCompo = animationn;
    }

    public void Dash(Vector2 direction)
    {
        if (count >= 2) return;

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
        moveCompo.Speed = 20f;

        yield return new WaitForSeconds(2f);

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
