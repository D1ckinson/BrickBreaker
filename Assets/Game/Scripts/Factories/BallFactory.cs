using System.Collections.Generic;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using VContainer;
using VContainer.Unity;

namespace Assets.Game.Scripts.Factories
{
    [UnityEngine.Scripting.Preserve]
    public class BallFactory
    {
        private readonly IObjectResolver _resolver;
        private readonly IReadOnlyList<Ball> _balls;

        public BallFactory(GameConfig gameConfig, IObjectResolver resolver)
        {
            gameConfig.ThrowIfNull();
            _resolver = resolver.ThrowIfNull();

            _balls = gameConfig.BallPrefabs;
        }

        public Ball Create(int ballIndex)
        {
            ballIndex.ThrowIfNegative();

            return _resolver.Instantiate(_balls[ballIndex]);
        }
    }
}
