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
        
        private TextMeshProUGUI _text;

        private void Awake()
        {
            _popup = transform.GetChild(0).gameObject;
            _text =  _popup.GetComponentInChildren<TextMeshProUGUI>();
            Time.timeScale = 1;
        }

        private void Update()
        {
            if (_popup.activeInHierarchy && Mouse.current.leftButton.wasPressedThisFrame)
            {
                _text.text = string.Empty;
                Time.timeScale = 1;
                _popup.SetActive(false);
            }
        }

        public void OnPopup(string text) // text = 글자, typing = 한글자씩 나오게 할 것인가?
        {
            _popup.SetActive(true);
            _text.text = text;
            Time.timeScale = 0;
        }
    }
}
