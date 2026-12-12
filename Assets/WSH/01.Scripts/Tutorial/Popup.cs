using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace WSH._01.Scripts.Tutorial
{
    public class Popup : MonoBehaviour
    {
        [SerializeField] private GameObject _popup;
        
        [SerializeField] private TextMeshProUGUI _text;

        private void Awake()
        {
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

        public void OnPopup(string text)
        {
            _popup.SetActive(true);
            _text.text = text;
            Time.timeScale = 0;
        }
    }
}
