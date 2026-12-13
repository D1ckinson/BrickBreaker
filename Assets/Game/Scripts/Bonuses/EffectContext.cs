using System;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.Views;
using Unity.Cinemachine;

namespace Assets.Game.Scripts.Bonuses
{
    public class EffectContext : IReadOnlyEffectContext
    {
        public Arena Arena { get; set; }
        public Paddle Paddle { get; set; }
        public LevelCubes LevelCubes { get; set; }
        public BallPoolService BallPool { get; set; }
        public CinemachineCamera Camera { get; set; }

        public Action OnExtraLife { get; set; }
        public Action<int> OnMoneyEarned { get; set; }
    }
}
