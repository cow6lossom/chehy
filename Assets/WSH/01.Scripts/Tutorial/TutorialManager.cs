using System;
using Unity.Tutorials.Editor;
using UnityEngine;
using WSH._01.Scripts.SO;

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
                Debug.Log(1);
                _currentQuest++;

                if (_currentQuest >= _tutorial.Length)
                {
                    _end = true;
                }
                else if (!_tutorial[_currentQuest].Message.IsNullOrEmpty())
                {
                    _popup.OnPopup(_tutorial[_currentQuest].Message);
                }
            }
        }

        private void OnValidate()
        {
            _tutorial = new TutorialQuest[transform.childCount];

            _tutorial = GetComponentsInChildren<TutorialQuest>();
        }
    }
}
