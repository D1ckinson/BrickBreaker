using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Settings;

namespace Assets.Game.Scripts.Bonuses
{
    public sealed class TimedStatEffect : BonusEffect
    {
        private readonly StatsContainer _stats;
        private readonly Stat _stat;
        private readonly float _delta;
        private readonly bool _finishOnBallLost;

        private float _previous;

        public TimedStatEffect(
            Bonus bonus,
            BonusSettings settings,
            StatsContainer stats,
            Stat stat,
            float delta,
            bool finishOnBallLost)
            : base(bonus, settings)
        {
            _stats = stats;
            _stat = stat;
            _delta = delta;
            _finishOnBallLost = finishOnBallLost;
        }

        public override void OnApply()
        {
            _previous = _stats.Stats[_stat];
            _stats.Add(_stat, _delta);
        }

        public override void OnCancel()
        {
            _stats.Set(_stat, _previous);
        }

        public override void OnBallLost()
        {
            if (_finishOnBallLost)
            {
                Finish();
            }
        }
    }
}
