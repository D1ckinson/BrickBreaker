using System.Collections.Generic;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;
using UnityEngine;

namespace Assets.Game.Scripts.Bonuses
{
    public sealed class BonusRandomService
    {
        private readonly BonusConfig _config;

        public BonusRandomService(BonusConfig config)
        {
            _config = config.ThrowIfNull();
        }

        public Bonus GetRandom()
        {
            List<Bonus> bonuses = new();
            List<float> weights = new();
            float total = 0f;

            foreach (KeyValuePair<Bonus, BonusSettings> pair in _config.Settings)
            {
                if (pair.Key == Bonus.RandomBonus || pair.Value.Weight <= 0f)
                {
                    continue;
                }

                bonuses.Add(pair.Key);
                weights.Add(pair.Value.Weight);
                total += pair.Value.Weight;
            }

            if (total <= 0f)
            {
                return Bonus.None;
            }

            float roll = Random.value * total;
            float acc = 0f;

            for (int i = 0; i < bonuses.Count; i++)
            {
                acc += weights[i];

                if (roll <= acc)
                {
                    return bonuses[i];
                }
            }

            return bonuses[^1];
        }
    }
}
