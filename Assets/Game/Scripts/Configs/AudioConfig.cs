using System.Collections.Generic;
using Assets.Game.Scripts.Enums;
using AYellowpaper.SerializedCollections;
using UnityEngine;
using UnityEngine.Audio;

namespace Assets.Game.Scripts.Configs
{
    [CreateAssetMenu(menuName = "Configs/Audio Config")]
    public class AudioConfig : ScriptableObject
    {
        [SerializeField] private SerializedDictionary<Sound, AudioClip> _sound;
        [SerializeField] private SerializedDictionary<Ambient, AudioClip> _ambient;

        [field: SerializeField] public AudioMixer AudioMixer { get; private set; }
        [field: SerializeField] public AudioMixerGroup SoundGroup { get; private set; }
        [field: SerializeField] public AudioMixerGroup AmbientGroup { get; private set; }

        public IReadOnlyDictionary<Sound, AudioClip> Sound => _sound;
        public IReadOnlyDictionary<Ambient, AudioClip> Ambient => _ambient;
    }
}
