using System;
using UnityEngine;

namespace Assets.Game.Scripts.Settings
{
    [Serializable]
    public class CameraTiltSettings
    {
        [field: Min(0f)]
        [field: SerializeField]
        public float Sensitivity { get; private set; } = 3f;

        [field: Min(0f)]
        [field: SerializeField]
        public float SmoothSpeed { get; private set; } = 10f;

        [field: Min(0f)]
        [field: SerializeField]
        public float MaxTiltAngle { get; private set; } = 15f;
    }
}
