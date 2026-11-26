using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;
using Unity.Cinemachine;
using UnityEngine;

namespace Assets.Game.Scripts.Bonuses
{
    public sealed class VisionFailureEffect : BonusEffect
    {
        private readonly CinemachineBasicMultiChannelPerlin _noise;

        public VisionFailureEffect(Bonus bonus, BonusSettings settings, CinemachineCamera camera)
            : base(bonus, settings)
        {
            camera.ThrowIfNull();

            if (camera.TryGetComponent(out _noise) == false)
            {
                throw new MissingComponentException();
            }
        }

        public override void OnApply()
        {
            _noise.AmplitudeGain = 1f;
        }

        public override void OnCancel()
        {
            _noise.AmplitudeGain = 0f;
        }
    }
}
