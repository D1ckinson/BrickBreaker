using Assets.Game.Scripts.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Tools
{
    public class ToggleClickSound : ClickSound
    {
        [SerializeField] private Toggle _toggle;

        private void Awake()
        {
            _toggle.Subscribe(PlaySound);
        }

        private void OnDestroy()
        {
            if (_toggle != null)
            {
                _toggle.Unsubscribe(PlaySound);
            }
        }

        private void PlaySound(bool _)
        {
            PlaySound();
        }
    }
}
