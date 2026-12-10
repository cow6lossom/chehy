using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace WSH._01.Scripts.Tutorial
{
    public class Popup : MonoBehaviour
    {
        private GameObject _popup;
        
        private bool _end;

        private string _text;
        
        private TextMeshProUGUI _textUI;

        private void Awake()
        {
            _popup = transform.GetChild(0).gameObject;
            _textUI =  _popup.GetComponentInChildren<TextMeshProUGUI>();
            Time.timeScale = 1;
        }

        private void OnEnable()
        {
            _end = false;
        }

        private void Update()
        {
            if (!_end && Mouse.current.leftButton.wasPressedThisFrame)
            {
                StopCoroutine(Typing(0));
                _textUI.text = _text;
            }
            else if (_end && Mouse.current.rightButton.wasPressedThisFrame)
            {
                Time.timeScale = 1;
            }
        }

        public void OnPopup(string text, bool typing) // text = 글자, typing = 한글자씩 나오게 할 것인가?
        {
            _text = text;
            _popup.SetActive(true);
            Time.timeScale = 0;

            if (typing)
                AddText();
            else
            {
                _end = true;
                _textUI.text = text;
            }
        }

        void AddText()
        {
            for (int i = 0; i < _text.Length; i++)
            {
                StartCoroutine(Typing(i));
            }
        }

        IEnumerator Typing(int i)
        {
            yield return new WaitForSecondsRealtime(0.1f);
            _textUI.text += _text[i];

            if (_textUI.text == _text)
            {
                _end = true;
            }
        }
    }
}
