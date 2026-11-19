using System;
using Unity.Cinemachine;
using UnityEngine;

namespace Assets.Game.Scripts.Settings
{
    [Serializable]
    public class CameraFactorySettings
    {
        [field: SerializeField] public CinemachineCamera CameraPrefab { get; private set; }

        [field: Min(30f)]
        [field: SerializeField]
        public float FOV { get; private set; } = 60f;

        [field: Min(30f)]
        [field: SerializeField]
        public Vector3 GameCameraRotation { get; private set; } = new(52f, 0f, 0f);
    }
}
