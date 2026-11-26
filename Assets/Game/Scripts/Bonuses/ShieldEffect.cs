using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Settings;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.Bonuses
{
    [Preserve]
    public class ShieldEffect : BonusEffect
    {
        private readonly Transform _shield;

        public ShieldEffect(
            Bonus bonus,
            BonusSettings settings,
            Transform shield)
            : base(bonus, settings)
        {
            _shield = shield;
        }

        public override void OnApply()
        {
            _shield.Enable();
        }

        public override void OnCancel()
        {
            _shield.Disable();
        }
    }
}
