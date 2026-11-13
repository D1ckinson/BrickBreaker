using Assets.Game.Scripts.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.UI.Elements
{
    public class TextToggle : MonoBehaviour
    {
        [SerializeField] private string _onText = "On";
        [SerializeField] private string _offText = "Off";

        [SerializeField] private Toggle _toggle;
        [SerializeField] private TMP_Text _text;

        private void Awake()
        {
            _toggle.Subscribe(OnClick);
        }

        private void OnDestroy()
        {
            if (_toggle != null)
            {
                _toggle.Unsubscribe(OnClick);
            }
        }

        private void OnClick(bool isOn)
        {
            string text = isOn ? _onText : _offText;
            _text.SetText(text);
        }
    }
}
