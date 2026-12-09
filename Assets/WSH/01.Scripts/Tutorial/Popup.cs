using System;
using TMPro;
using UnityEngine;

namespace WSH._01.Scripts.Tutorial
{
    public class PopupScreen : MonoBehaviour
    {
        //[SerializeField] private 
        
        private GameObject _popup;
        private TextMeshProUGUI _text;

        private void Awake()
        {
            _popup = transform.GetChild(0).gameObject;
            _text =  _popup.GetComponentInChildren<TextMeshProUGUI>();
        }

        void OnPopup(string text)
        {
            _popup.SetActive(true);
            UpdateText(text);
        }
        
        void UpdateText(string text)
        {
            _text.text = text;
        }
    }
}
