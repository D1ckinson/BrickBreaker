using System;
using UnityEngine;

namespace Assets.Game.Scripts.Settings
{
    [Serializable]
    public class PaddleControllerSettings
    {
        [field: Min(0f)]
        [field: SerializeField]
        public float OffsetZ { get; private set; }

        [field: SerializeField]
        public Vector2 LockX { get; private set; }

        [field: SerializeField]
        public Vector2 LockZ { get; private set; }
    }
}
