using System.Collections.Generic;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.Factories
{
    [Preserve]
    public class PaddleFactory
    {
        private readonly IReadOnlyList<PaddleConfig> _paddleConfigs;

        public PaddleFactory(GameConfig gameConfig)
        {
            gameConfig.ThrowIfNull();

            _paddleConfigs = gameConfig.PaddleConfigs;
        }

        public Paddle Create(int index)
        {
            index.ThrowIfNegative();

            return _paddleConfigs[index].Prefab.Instantiate();
        }
    }
}
