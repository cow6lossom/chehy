using PrimeTween;
using UnityEngine;
using WSH._01.Scripts.BootsLotusBoss;

public class BootsLotusMovement : MonoBehaviour
{
    [SerializeField] private BossAnimation _animation;

    [SerializeField] private Transform _bootsBossTrm;
    [SerializeField] private Transform _lotusBossTrm;

    private LotusBoss lotusBoss;

    private void Awake()
    {
        _bootsBossTrm = transform.parent.GetComponentInChildren<BootsBoss>().transform;
        lotusBoss = transform.parent.GetComponentInChildren<LotusBoss>();
        _lotusBossTrm = lotusBoss.transform;

        _animation = transform.parent.GetComponentInChildren<BossAnimation>();
    }

    public void BossEnter(Transform bossTrm)
    {
        if (bossTrm == _lotusBossTrm)
            lotusBoss.PlaySubmerge();
        else
            _animation.Enter();
        Tween.Position(bossTrm, new Vector3(bossTrm.position.x, -5, bossTrm.position.z), 2f, ease: Ease.InOutBack);
    }

    public void BossExit(Transform bossTrm, Vector3 pos)
    {
        bossTrm.position = pos;
        Vector3 destination = new(pos.x, 0f, pos.z);
        if (bossTrm == _lotusBossTrm)
        {
            lotusBoss.PlaySwim();
            Tween.Position(bossTrm, destination, 1f).OnComplete(lotusBoss.PlayEmerge);
        }
        else
        {
            _animation.Out();
            Tween.Position(bossTrm, destination, 1f);
        }
    }
    
    public void DontTouchMove()
    {
        lotusBoss.PlayGuard();
        _lotusBossTrm.position =
            _bootsBossTrm.position.x > 0 ? _bootsBossTrm.position - new Vector3(5, 0, 0) : _bootsBossTrm.position + new Vector3(5, 0, 0);
    }
}
