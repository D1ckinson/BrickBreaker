using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;

namespace Assets.Game.Scripts.Data
{
    public class StatsContainer : IReadOnlyStatsContainer
    {
        private readonly Dictionary<Stat, float> _stats;
        private readonly IReadOnlyDictionary<Stat, StatValue> _defaultStats;

        public StatsContainer(GameConfig gameConfig)
        {
            gameConfig.ThrowIfNull();

            _defaultStats = gameConfig.Stats;
            _stats = _defaultStats.ToDictionary(
                pair => pair.Key,
                pair => pair.Value.Value);
        }

        public event Action<Stat, float> StatChanged;

        public IReadOnlyDictionary<Stat, float> Stats => _stats;

        public void Add(Stat stat, float value)
        {
            stat.ThrowIfDefault();

            float result = _stats[stat] + value;
            result = result.Clamp(_defaultStats[stat].Clamp);

            SetStat(stat, result);
        }

        public void Add(PassiveData passiveData)
        {
            passiveData.ThrowIfNull();

            PlatformPassive platformPassive = passiveData.PlatformPassive;

            if (platformPassive == PlatformPassive.None)
            {
                return;
            }

            Stat stat = platformPassive switch
            {
                PlatformPassive.NotLose => Stat.NotLoseChance,
                PlatformPassive.DropChance => Stat.BonusDropChance,
                PlatformPassive.ResistNegative => Stat.ResistChance,
                PlatformPassive.ShieldOnHit => Stat.ShieldOnHitChance,
                PlatformPassive.MoneyMultiplier => Stat.MoneyMultiplier,
                _ => throw new ArgumentException(),
            };

            float result = _stats[stat] + passiveData.PassiveValue;
            result = result.Clamp(_defaultStats[stat].Clamp);

            SetStat(stat, result);
        }

        public void Set(Stat stat, float value)
        {
            stat.ThrowIfDefault();

            float result = value.Clamp(_defaultStats[stat].Clamp);
            SetStat(stat, result);
        }

        public void Reset()
        {
            _defaultStats.ForEach(pair => SetStat(pair.Key, pair.Value.Value));
        }

        private void SetStat(Stat stat, float result)
        {
            _stats[stat] = result;
            StatChanged?.Invoke(stat, _stats[stat]);
        }
    }
}
