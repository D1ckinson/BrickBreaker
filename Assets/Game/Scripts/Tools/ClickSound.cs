using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Services;
using UnityEngine;
using VContainer;

namespace Assets.Game.Scripts.Tools
{
    public abstract class ClickSound : MonoBehaviour
    {
        private AudioPlayer _audioPlayer;

        [Inject]
        public void Construct(AudioPlayer audioPlayer)
        {
            _audioPlayer = audioPlayer.ThrowIfNull();
        }

        protected void PlaySound()
        {
            _audioPlayer?.Play(Sound.ButtonClick);
        }
    }
}
