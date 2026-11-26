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
    public class PaddleFactory
    {
        private readonly IObjectResolver _resolver;
        private readonly IReadOnlyList<PaddleConfig> _paddleConfigs;

        public PaddleFactory(GameConfig gameConfig, IObjectResolver resolver)
        {
            gameConfig.ThrowIfNull();

            _resolver = resolver.ThrowIfNull();
            _paddleConfigs = gameConfig.PaddleConfigs;
        }

        public Paddle Create(int index)
        {
            index.ThrowIfNegative();

            return _resolver.Instantiate(_paddleConfigs[index].Prefab);
        }
    }
}
