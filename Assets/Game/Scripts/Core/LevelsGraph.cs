using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Game.Scripts.Configs;
using UnityEngine;

namespace Assets.Game.Scripts.Core
{
    [Serializable]
    public class LevelsGraph
    {
        [SerializeField] private Node[] _nodes;

        public IReadOnlyList<Node> Nodes => _nodes;
        public int LevelsCount => _nodes.Sum(node => node.LevelConfigs.Count);

        [Serializable]
        public class Node
        {
            [SerializeField] private LevelConfig[] _levelConfigs;

            public IReadOnlyList<LevelConfig> LevelConfigs => _levelConfigs;
        }
    }
}
