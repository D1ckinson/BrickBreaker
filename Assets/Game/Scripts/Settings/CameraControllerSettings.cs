using System;
using UnityEngine;

namespace Assets.Game.Scripts.Settings
{
    [Serializable]
    public class CameraControllerSettings
    {
        [field: Min(0.1f)]
        [field: SerializeField]
        public float MoveSpeed { get; private set; } = 5f;

        [field: Min(0.1f)]
        [field: SerializeField]
        public float DecayRate { get; private set; } = 0.3f;

        [field: Min(0f)]
        [field: SerializeField]
        public float StopSpeedSquared { get; internal set; } = 1e-6f;

        [field: Space]
        [field: SerializeField] public Vector2 BoundsX { get; private set; } = new(-10f, 10f);
        [field: SerializeField] public Vector2 BoundsZ { get; private set; } = new(-10f, 10f);
    }
}
