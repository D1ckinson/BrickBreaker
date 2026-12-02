using UnityEngine;

namespace Assets.Game.Scripts.MenuWaveLogic
{
    public readonly struct Wave
    {
        public readonly float Speed;
        public readonly float Decay;
        public readonly float Amplitude;
        public readonly float Frequency;
        public readonly float StartTime;

        public readonly Vector3 Origin;

        public Wave(
            float speed,
            float decay,
            float amplitude,
            float frequency,
            float startTime,
            Vector3 origin)
        {
            Speed = speed;
            Decay = decay;
            Amplitude = amplitude;
            Frequency = frequency;
            StartTime = startTime;

            Origin = origin;
        }
    }
}
