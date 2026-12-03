using UnityEngine;

[CreateAssetMenu(fileName = "SkillDataSO", menuName = "Skill/SkillDataSO")]
public class SkillDataSO : ScriptableObject
{
    [field:SerializeField]public ItemType itemType {  get;  set; }
    //아이템 타입

    [SerializeField] private string skillName;

    [SerializeField] private int coolTime;

    [SerializeField] private int attackGauge;
    [SerializeField] private int attackArea;
    [field:SerializeField]public bool IsSkillHave {  get;  set; }



    public string SkillName => skillName;

    public int AttackGauge => attackGauge;

    public int AttackArea => attackArea;

    public int CoolTime => coolTime;

}
public enum ItemType
{
    AttackType,HeelType
}
