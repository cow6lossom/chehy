using System.Collections;
using Tyu.Scripts.SO;
using UnityEngine;

public class StabSKill:SkillBase
{
    [SerializeField] private AttackSettingSO attackData;
    [SerializeField] private AttackSettingSO sweepAttackData;

    [SerializeField] private float duration = 0.8f;
    [SerializeField] private float sweepWindow = 2f;
    [SerializeField] private float missCooldown = 5f;
    [SerializeField] private float sweepCooldown = 10f;

    private bool canSweep;
    public bool CanSweep => canSweep;
    private Coroutine sweepWindowRoutine;

    //스킬 지정하기  읽기용 프로퍼티
    public override Skill SkillType => Skill.A1;
    public override bool HandlesOwnCooldown => true;

    public override IEnumerator Excute(SkillContext context)
    {
        //마지막 이동 방향 가져오기 => Heatlh는 player이다.접근해서 가져오기
        Vector2 direction = context.Heatlh.GetAttackDirection();

        bool useSweep = canSweep && sweepWindowRoutine != null;
        canSweep = false;

        if (sweepWindowRoutine != null)
        {
            StopCoroutine(sweepWindowRoutine);
            sweepWindowRoutine = null;
        }

        // 찌르기는 1타, 연계 휩쓸기는 2타 애니메이션을 재사용한다.
        context.Animation.PlayAttack(direction, useSweep ? 2 : 1);

        //공격 시점까지 대시
        yield return new WaitForSeconds(0.3f);

        AttackSettingSO selectedAttack = useSweep && sweepAttackData != null
            ? sweepAttackData
            : attackData;

        float multiplier = useSweep ? 2f : 0.8f;
        bool didHit = context.Attack.SkillAttack(selectedAttack, multiplier);

        RuntimeSkillVfx.PlaySlash(
            this,
            context.Heatlh.transform.position,
            direction,
            useSweep ? 2.4f : 1.5f,
            useSweep ? new Color(1f, 0.75f, 0.2f) : Color.white);

        //후딜레이
        yield return new WaitForSeconds(duration);

        if (useSweep)
        {
            RequestCooldown(sweepCooldown);
        }
        else if (didHit)
        {
            // 플레이어가 다시 입력할 수 있게 된 시점부터 정확히 2초를 센다.
            canSweep = true;
            sweepWindowRoutine = StartCoroutine(SweepWindowRoutine());
        }
        else
        {
            RequestCooldown(missCooldown);
        }
    }

    private IEnumerator SweepWindowRoutine()
    {
        yield return new WaitForSeconds(sweepWindow);
        canSweep = false;
        sweepWindowRoutine = null;
        RequestCooldown(missCooldown);
    }

    private void OnDisable()
    {
        if (sweepWindowRoutine != null)
            StopCoroutine(sweepWindowRoutine);

        sweepWindowRoutine = null;
        canSweep = false;
    }
}
