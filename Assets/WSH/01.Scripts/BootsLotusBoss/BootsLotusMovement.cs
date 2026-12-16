using System.Collections;
using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using WSH._01.Scripts.BootsLotusBoss;

public class BootsLotusMovement : MonoBehaviour
{
    [SerializeField] private BossAnimation _animation;

    [SerializeField] private Transform _bootsBossTrm;
    [SerializeField] private Transform _lotusBossTrm;

    private LotusBoss lotusBoss;
    private Tween bootsMovementTween;
    private Tween lotusMovementTween;
    private readonly HashSet<Transform> submergedActors = new();
    [SerializeField, Min(0f)] private float appearanceCameraLeadTime = 0.35f;
    private readonly Dictionary<Transform, (Vector3 Position, float StartsAt)> pendingAppearances = new();
    public float AppearanceCameraLeadTime => appearanceCameraLeadTime;

    private void Awake()
    {
        _bootsBossTrm = transform.parent.GetComponentInChildren<BootsBoss>().transform;
        lotusBoss = transform.parent.GetComponentInChildren<LotusBoss>();
        _lotusBossTrm = lotusBoss.transform;

        _animation = transform.parent.GetComponentInChildren<BossAnimation>();
    }

    public void BossEnter(Transform bossTrm)
    {
        submergedActors.Add(bossTrm);
        if (bossTrm == _lotusBossTrm)
            lotusBoss.PlaySubmerge();
        else
            _animation.Enter();
        Tween movement = Tween.Position(bossTrm, new Vector3(bossTrm.position.x, -5, bossTrm.position.z), 2f, ease: Ease.InOutBack);
        if (bossTrm == _lotusBossTrm)
            lotusMovementTween = movement;
        else
            bootsMovementTween = movement;
    }

    public void BossExit(Transform bossTrm, Vector3 pos)
    {
        StartCoroutine(Emerge(bossTrm, pos));
    }

    private IEnumerator Emerge(Transform bossTrm, Vector3 pos)
    {
        yield return PrepareAppearance(bossTrm, pos);
        bossTrm.position = pos;
        Vector3 destination = new(pos.x, 0f, pos.z);
        if (bossTrm == _lotusBossTrm)
        {
            lotusBoss.PlaySwim();
            lotusMovementTween = Tween.Position(bossTrm, destination, 1f).OnComplete(() =>
            {
                lotusBoss.PlayEmerge();
                submergedActors.Remove(bossTrm);
            });
        }
        else
        {
            _animation.Out();
            bootsMovementTween = Tween.Position(bossTrm, destination, 1f)
                .OnComplete(() => submergedActors.Remove(bossTrm));
        }
    }

    public bool IsAboveWater(Transform actor)
    {
        return actor != null && !submergedActors.Contains(actor) && actor.position.y >= -0.05f;
    }

    public void StopForDefeat()
    {
        StopAllCoroutines();
        pendingAppearances.Clear();
        submergedActors.Clear();
        if (bootsMovementTween.isAlive)
            bootsMovementTween.Stop();
        if (lotusMovementTween.isAlive)
            lotusMovementTween.Stop();
    }
    
    public IEnumerator DontTouchMove()
    {
        Vector3 position =
            _bootsBossTrm.position.x > 0 ? _bootsBossTrm.position - new Vector3(5, 0, 0) : _bootsBossTrm.position + new Vector3(5, 0, 0);
        yield return PrepareAppearance(_lotusBossTrm, position);
        _lotusBossTrm.position = position;
    }

    private IEnumerator PrepareAppearance(Transform actor, Vector3 position)
    {
        if (appearanceCameraLeadTime <= 0f)
            yield break;

        pendingAppearances[actor] = (position, Time.time);
        yield return new WaitForSeconds(appearanceCameraLeadTime);
        pendingAppearances.Remove(actor);
    }

    public bool TryGetAppearancePreview(Transform actor, out Vector2 position, out float progress)
    {
        if (pendingAppearances.TryGetValue(actor, out var appearance))
        {
            position = appearance.Position;
            progress = Mathf.SmoothStep(0f, 1f, (Time.time - appearance.StartsAt) / appearanceCameraLeadTime);
            return true;
        }

        position = actor.position;
        progress = 0f;
        return false;
    }
}
