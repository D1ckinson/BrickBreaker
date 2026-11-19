using System;
using UnityEngine;

namespace Assets.Game.Scripts.Settings
{
    [Serializable]
    public class BallSpeedNormalizerSettings
    {
        [field: Min(0f)]
        [field: SerializeField]
        public float SmoothingRate { get; private set; } = 12f;

        [field: Min(0f)]
        [field: SerializeField]
        public float SpeedTolerance { get; private set; } = 0.01f;
    }
}
