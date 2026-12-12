using Unity.Tutorials.Editor;
using UnityEngine;

namespace WSH._01.Scripts.Tutorial
{
    public class TutorialManager : MonoBehaviour
    {
        [SerializeField] private TutorialQuest[] _tutorial;

        [SerializeField] private Popup _popup;

        [SerializeField] private int _currentQuest;

        [SerializeField] private bool _end;

        private void OnEnable()
        {
            if (transform.childCount <= 0)
                return;
            
            _tutorial[0].gameObject.SetActive(true);

            for (int i = 1; i < transform.childCount; i++)
            {
                _tutorial[i].gameObject.SetActive(false);
            }

            if (!_tutorial[0].Message.IsNullOrEmpty())
            {
                _popup.OnPopup(_tutorial[0].Message);
            }
        }

        private void Update()
        {
            if (_end || _currentQuest >= _tutorial.Length)
                return;

            _tutorial[_currentQuest].Mission();

            if (_tutorial[_currentQuest].Complete)
            {
                _tutorial[_currentQuest].gameObject.SetActive(false);
                _currentQuest++;

                if (_currentQuest >= _tutorial.Length)
                {
                    _end = true;
                    return;
                }
                else if (!_tutorial[_currentQuest].Message.IsNullOrEmpty())
                {
                    _popup.OnPopup(_tutorial[_currentQuest].Message);
                }
            } 
            
            _tutorial[_currentQuest].gameObject.SetActive(true);
        }

        private void OnValidate()
        {
            if (transform.childCount <= 0)
                return;

            for (int i = 0; i < transform.childCount; i++)
            {
                transform.GetChild(i).gameObject.SetActive(true);
            }

            _tutorial = new TutorialQuest[transform.childCount];
            _tutorial = GetComponentsInChildren<TutorialQuest>();
        }
    }
}
