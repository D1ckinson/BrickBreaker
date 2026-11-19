using System.Collections.Generic;
using Assets.Game.Scripts.Enums;

namespace Assets.Game.Scripts.Data
{
    public interface IReadOnlyStatsContainer
    {
        IReadOnlyDictionary<Stat, float> Stats { get; }
    }
}
