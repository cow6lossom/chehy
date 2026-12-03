using UnityEngine;

[CreateAssetMenu(fileName = "SkillDataList", menuName = "Skill/SkillDataList")]
public class SkillDataList : ScriptableObject
{
    [SerializeField]private SkillDataSO[] skillDataSOs;
}
