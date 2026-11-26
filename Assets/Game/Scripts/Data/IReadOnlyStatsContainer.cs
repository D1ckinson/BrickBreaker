using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Enums;

namespace Assets.Game.Scripts.Data
{
    public interface IReadOnlyStatsContainer
    {
        event Action<Stat, float> StatChanged;

        IReadOnlyDictionary<Stat, float> Stats { get; }
    }
}
