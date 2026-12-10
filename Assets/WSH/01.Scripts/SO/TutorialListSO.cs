using UnityEngine;

namespace WSH._01.Scripts.SO
{
    [CreateAssetMenu(fileName = "TutorialListSO", menuName = "SO/TutorialListSO")]
    public class TutorialListSO : ScriptableObject
    {
        [field: SerializeField] public TutorialDataSO[] Lists { get; private set; }
    }
}
