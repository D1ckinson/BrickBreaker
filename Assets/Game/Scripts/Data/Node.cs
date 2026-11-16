using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Configs;
using UnityEngine;

namespace Assets.Game.Scripts.Data
{
    [Serializable]
    public class Node
    {
        [SerializeField] private LevelConfig[] _levelConfigs;

        public IReadOnlyList<LevelConfig> LevelConfigs => _levelConfigs;
    }
}
