using System;
using System.Collections;
using UnityEngine;

public class PlayerDash : MonoBehaviour
{
    private PlayerMovment moveCompo;

    private Coroutine dashRoutine;

    private float previousSpeed;

    private int count;

    public void Init(PlayerMovment moveCompo)
    {
        this.moveCompo = moveCompo;   
    }

    public void Dash()
    {
        if (count >= 2) return;

        if (dashRoutine == null)
            previousSpeed = moveCompo.Speed;
        else
            StopCoroutine(dashRoutine);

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
}
