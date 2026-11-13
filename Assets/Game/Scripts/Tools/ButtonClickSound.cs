using Assets.Game.Scripts.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Tools
{
    public class ButtonClickSound : ClickSound
    {
        [SerializeField] private Button _button;

        private void Awake()
        {
            _button.Subscribe(PlaySound);
        }

        private void OnDestroy()
        {
            if (_button != null)
            {
                _button.Unsubscribe(PlaySound);
            }
        }
    }
}
