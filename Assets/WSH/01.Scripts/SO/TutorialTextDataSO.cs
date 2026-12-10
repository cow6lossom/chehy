using TMPro;
using UnityEngine;

[CreateAssetMenu(fileName = "TutorialTextDataSO", menuName = "SO/TutorialTextDataSO")]
public class TutorialTextDataSO : ScriptableObject
{
    [field:SerializeField, TextArea] private string Message { get; set; }
}
