using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;

namespace Assets.Game.Scripts.Bonuses
{
    public sealed class PaddleBlockEffect : BonusEffect
    {
        private readonly PaddleState _state;

        public PaddleBlockEffect(Bonus bonus, BonusSettings settings, PaddleState state)
            : base(bonus, settings)
        {
            _state = state.ThrowIfNull();
        }

        public override void OnApply()
        {
            _state.AddBlock();
        }

        public override void OnCancel()
        {
            _state.RemoveBlock();
        }
    }
}
