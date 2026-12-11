using System.Collections;
using UnityEngine;

public abstract class SkillBase : MonoBehaviour
{
    [field: SerializeField] public float CoolTime { get; private set; } = 3f;

    [field: SerializeField] public string DisplayName { get; private set; }
    [field: SerializeField] public string Description { get; private set; }

    //해당 스킬의 종류 = 어떤 스킬인지 확인하기 위해서
    public abstract Skill SkillType { get; }

    //스킬 실행 SkillContext 이동,공격,체력,애니매이션 사용하기위해서 받아오기(매개변수로)
    public abstract IEnumerator Excute(SkillContext context);
}
