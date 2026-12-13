using System.Collections;
using System;
using UnityEngine;

public abstract class SkillBase : MonoBehaviour
{
    [field: SerializeField] public float CoolTime { get; private set; } = 3f;

    [field: SerializeField] public string DisplayName { get; private set; }
    [field: SerializeField] public string Description { get; private set; }

    //해당 스킬의 종류 = 어떤 스킬인지 확인하기 위해서
    public abstract Skill SkillType { get; }

    // A1처럼 명중 결과에 따라 쿨타임이 달라지는 스킬만 true로 재정의한다.
    public virtual bool HandlesOwnCooldown => false;

    public event Action<Skill, float> CooldownRequested;

    protected void RequestCooldown(float seconds)
    {
        CooldownRequested?.Invoke(SkillType, Mathf.Max(0f, seconds));
    }

    //스킬 실행 SkillContext 이동,공격,체력,애니매이션 사용하기위해서 받아오기(매개변수로)
    public abstract IEnumerator Excute(SkillContext context);
}
