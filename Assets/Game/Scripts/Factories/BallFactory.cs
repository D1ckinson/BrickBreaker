using System.Collections.Generic;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using VContainer;
using VContainer.Unity;

namespace Assets.Game.Scripts.Factories
{
    [UnityEngine.Scripting.Preserve]
    public class BallFactory : IFactory<Ball>
    {
        private readonly ISaveData _saveData;
        private readonly IObjectResolver _resolver;
        private readonly IReadOnlyList<BallConfig> _balls;

        public BallFactory(
            GameConfig gameConfig,
            ISaveData saveData,
            IObjectResolver resolver)
        {
            gameConfig.ThrowIfNull();
            _saveData = saveData.ThrowIfNull();
            _resolver = resolver.ThrowIfNull();

            _balls = gameConfig.BallConfigs;
        }

        public Ball Create()
        {
            return _resolver.Instantiate(_balls[_saveData.BallIndex].Prefab);
        }
    }
}
