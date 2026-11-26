using Assets.Game.Scripts.Components;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Settings;

namespace Assets.Game.Scripts.Bonuses
{
    public sealed class LaserEffect : BonusEffect
    {
        private readonly Weapon _weapon;

        public LaserEffect(
            Bonus bonus,
            BonusSettings settings,
            Weapon weapon)
            : base(bonus, settings)
        {
            _weapon = weapon;
        }

        public override void OnApply()
        {
            _weapon.enabled = true;
        }

        public override void OnCancel()
        {
            _weapon.enabled = false;
        }
    }
}
