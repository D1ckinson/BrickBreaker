using System.Collections.Generic;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Tools;

namespace Assets.Game.Scripts.Data
{
    public class StatsContainer : IReadOnlyStatsContainer
    {
        private readonly Dictionary<Stat, float> _stats;
        private readonly IReadOnlyDictionary<Stat, float> _defaultStats;

        public StatsContainer(GameConfig gameConfig)
        {
            gameConfig.ThrowIfNull();

            _defaultStats = gameConfig.DefaultStats;
            _stats = new(_defaultStats);
        }

        public void SetStat(Stat stat, float value)
        {
            stat.ThrowIfDefault();

            _stats[stat] = value;
        }

        public IReadOnlyDictionary<Stat, float> Stats => _stats;
    }
}
