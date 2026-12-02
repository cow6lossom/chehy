using UnityEngine;

[CreateAssetMenu(fileName = "SkillDataSO", menuName = "Scriptable Objects/SkillDataSO")]
public class SkillDataSO : ScriptableObject
{
    [SerializeField] private string skillName;

    [SerializeField] private int attackGauge;

    [SerializeField] private int attackArea;

    [SerializeField] private int coolTime;

    public string SkillName => skillName;

    public int AttackGauge => attackGauge;

    public int AttackArea => attackArea;

    public int CoolTime => coolTime;

    public bool IsSkillHave {  get;  set; }
}
