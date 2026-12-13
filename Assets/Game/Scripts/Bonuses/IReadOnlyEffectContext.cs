using System;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.Views;
using Unity.Cinemachine;

namespace Assets.Game.Scripts.Bonuses
{
    public interface IReadOnlyEffectContext
    {
        Arena Arena { get; }
        Paddle Paddle { get; }
        LevelCubes LevelCubes { get; }
        BallPoolService BallPool { get; }
        CinemachineCamera Camera { get; }

        Action OnExtraLife { get; }
        Action<int> OnMoneyEarned { get; }
    }
}