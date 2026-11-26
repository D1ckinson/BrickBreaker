using System;
using Assets.Game.Scripts.Enums;
using UnityEngine;

namespace Assets.Game.Scripts.Settings
{
    [Serializable]
    public class BonusSettings
    {
        private const string DurationTooltip =
            "Секунды. >0 — таймерный; 0 — мгновенный; <0 — до потери шара";

        [field: Min(0f)]
        [field: SerializeField]
        public float Weight { get; private set; } = 1f;

        [field: SerializeField]
        [field: Tooltip(DurationTooltip)]
        public float Duration { get; private set; }

        [field: SerializeField] public float Value { get; private set; }
        [field: SerializeField] public bool FinishOnBallLost { get; private set; }

        [field: SerializeField] public Stat Stat { get; private set; }
        [field: SerializeField] public BonusType Type { get; private set; }

        [field: SerializeField] public Sprite Icon { get; private set; }
    }
}
