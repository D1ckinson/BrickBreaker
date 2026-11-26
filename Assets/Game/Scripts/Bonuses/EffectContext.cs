using System;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.Views;

namespace Assets.Game.Scripts.Bonuses
{
    public class EffectContext
    {
        public Arena Arena { get; set; }
        public Paddle Paddle { get; set; }
        public LevelCubes LevelCubes { get; set; }
        public BallPoolService BallPool { get; set; }

        public Action OnExtraLife { get; set; }
        public Action<int> OnMoneyEarned { get; set; }
    }
}
