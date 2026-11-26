using Assets.Game.Scripts.Components;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;

namespace Assets.Game.Scripts.Bonuses
{
    public sealed class GravityEffect : BonusEffect
    {
        private readonly Gravity _gravity;

        public GravityEffect(Bonus bonus, BonusSettings settings, Gravity gravity)
            : base(bonus, settings)
        {
            _gravity = gravity.ThrowIfNull();
        }

        public override void OnApply()
        {
            _gravity.enabled = true;
        }

        public override void OnCancel()
        {
            _gravity.enabled = false;
        }
    }
}
