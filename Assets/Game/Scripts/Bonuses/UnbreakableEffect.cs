using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;

namespace Assets.Game.Scripts.Bonuses
{
    public sealed class UnbreakableEffect : BonusEffect
    {
        private readonly LevelCubes _levelCubes;

        public UnbreakableEffect(Bonus bonus, BonusSettings settings, LevelCubes levelCubes)
            : base(bonus, settings)
        {
            _levelCubes = levelCubes.ThrowIfNull();
        }

        public override void OnApply()
        {
            _levelCubes.SetUnbreakable(true);
        }

        public override void OnCancel()
        {
            _levelCubes.SetUnbreakable(false);
        }
    }
}
