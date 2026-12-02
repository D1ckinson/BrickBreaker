using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Game.Scripts.MenuWaveLogic
{
    [Serializable]
    public class WaveGenerator
    {
        private const float SpeedFactor = 0.6f;
        private const float DecayFactor = 1.5f;
        private const float TwoPi = 2f * Mathf.PI;
        private const float FrequencyFactor = 0.6f;
        private const float AmplitudeFactor = 0.12f;
        private const float GeneralJitterMin = 0.8f;
        private const float GeneralJitterMax = 1.2f;
        private const float IntervalJitterMin = 0.7f;
        private const float IntervalJitterMax = 1.3f;
        private const float FrequencyJitterMin = 0.9f;
        private const float FrequencyJitterMax = 1.1f;

        private readonly List<Wave> _waves = new();

        [SerializeField][Range(0.2f, 4f)] private float _fadeOut = 1f;
        [SerializeField][Range(0.5f, 8f)] private float _waveWidth = 2f;
        [SerializeField][Range(0.1f, 3f)] private float _waveStrength = 1f;
        [SerializeField][Range(2f, 40f)] private float _waveLifetime = 12f;
        [SerializeField][Range(0.2f, 10f)] private float _waveInterval = 2f;

        private float _extent;
        private float _nextSpawnTime;

        public IReadOnlyList<Wave> ActiveWaves => _waves;

        public void Initialize(float extent, float startTime)
        {
            _extent = extent;
            _nextSpawnTime = startTime;
            _waves.Clear();
        }

        public void Update(float time)
        {
            if (time >= _nextSpawnTime)
            {
                SpawnWave(time);
                _nextSpawnTime = time + (_waveInterval * Random.Range(IntervalJitterMin, IntervalJitterMax));
            }

            for (int i = _waves.Count - 1; i >= 0; i--)
            {
                if (time - _waves[i].StartTime > _waveLifetime)
                {
                    _waves.RemoveAt(i);
                }
            }
        }

        private void SpawnWave(float time)
        {
            float baseSpeed = _extent * SpeedFactor;
            float baseAmplitude = _extent * AmplitudeFactor * _waveStrength;
            float baseFrequency = TwoPi * FrequencyFactor * _waveWidth;
            float baseDecay = _fadeOut * DecayFactor;

            _waves.Add(new Wave(
                baseSpeed * Random.Range(GeneralJitterMin, GeneralJitterMax),
                baseDecay * Random.Range(GeneralJitterMin, GeneralJitterMax),
                baseAmplitude * Random.Range(GeneralJitterMin, GeneralJitterMax),
                baseFrequency * Random.Range(FrequencyJitterMin, FrequencyJitterMax),
                time,
                PickOrigin()));
        }

        private Vector3 PickOrigin()
        {
            return new Vector3(Random.Range(-_extent, _extent), 0f, Random.Range(-_extent, _extent));
        }
    }
}
