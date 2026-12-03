using System.Net.Http.Headers;
using Unity.Cinemachine;
using UnityEngine;

public class PlayerMovment : MovementModule
{
    [SerializeField] private float speed = 5;
    private void Start()
    {
       Init();
    }

    private void FixedUpdate()
    {
        TryMove();
    }

    public override void Init()
    {
        base.Init();
        Speed = speed;
    }

    public override void SetMoveDir(Vector2 dir)
    {
        base.SetMoveDir(dir);
    }

    public override void TryMove()
    {
        base.TryMove();
    }

    public override void StopMove()
    {
        base.StopMove();
    }
}
