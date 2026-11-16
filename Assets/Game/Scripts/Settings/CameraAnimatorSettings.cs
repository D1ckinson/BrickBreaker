using System;
using DG.Tweening;
using UnityEngine;

namespace Assets.Game.Scripts.Settings
{
    [Serializable]
    public class CameraAnimatorSettings
    {
        [field: Min(0.1f)]
        [field: SerializeField]
        public float AnimationDuration { get; private set; } = 1f;

        [field: SerializeField] public Ease Ease { get; private set; } = Ease.InOutSine;

        [field: Space]
        [field: SerializeField] public Vector3 StartOffset { get; private set; }
        [field: SerializeField] public Vector3 StartRotation { get; private set; }

        [field: Space]
        [field: SerializeField] public Vector3 EndOffset { get; private set; }
        [field: SerializeField] public Vector3 EndRotation { get; private set; }
    }
}
