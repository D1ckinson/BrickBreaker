using System;
using UnityEngine;

namespace Assets.Game.Scripts.Settings
{
    [Serializable]
    public class SettingApplierSettings
    {
        [field: SerializeField]
        [field: Range(-80f, 20f)]
        public float EnableSoundValue { get; private set; } = 0f;

        [field: SerializeField]
        [field: Range(-80f, 20f)]
        public float DisableSoundValue { get; private set; } = -80f;
    }
}
