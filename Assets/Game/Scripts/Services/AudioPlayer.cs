using System;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.Services
{
    [Preserve]
    public class AudioPlayer : IDisposable
    {
        private readonly AudioConfig _audioConfig;

        private readonly GameObject _player;
        private readonly AudioSource _soundSource;
        private readonly AudioSource _ambientSource;

        public AudioPlayer(AudioConfig audioConfig)
        {
            _audioConfig = audioConfig.ThrowIfNull();

            _player = new(nameof(AudioPlayer));
            _player.DontDestroyOnLoad();

            _soundSource = _player.AddComponent<AudioSource>();
            _ambientSource = _player.AddComponent<AudioSource>();

            _soundSource.playOnAwake = false;
            _soundSource.outputAudioMixerGroup = _audioConfig.SoundGroup;

            _ambientSource.loop = true;
            _ambientSource.playOnAwake = false;
            _ambientSource.outputAudioMixerGroup = _audioConfig.AmbientGroup;
        }

        public void Play(Sound sound)
        {
            sound.ThrowIfDefault();

            _soundSource.PlayOneShot(_audioConfig.Sound[sound]);
        }

        public void Play(Ambient ambient)
        {
            ambient.ThrowIfDefault();

            AudioClip clip = _audioConfig.Ambient[ambient];

            if (_ambientSource.clip == clip && _ambientSource.isPlaying)
            {
                return;
            }

            _ambientSource.clip = clip;
            _ambientSource.Play();
        }

        public void Dispose()
        {
            if (_player != null)
            {
                _player.Destroy();
            }
        }
    }
}
