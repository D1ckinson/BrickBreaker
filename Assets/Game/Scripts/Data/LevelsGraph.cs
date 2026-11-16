using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Game.Scripts.Data
{
    [Serializable]
    public class LevelsGraph
    {
        [SerializeField] private Node[] _nodes;

        public IReadOnlyList<Node> Nodes => _nodes;
        public int LevelsCount => _nodes.Sum(node => node.LevelConfigs.Count);
    }
}
