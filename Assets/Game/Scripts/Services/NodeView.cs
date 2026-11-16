using System.Collections.Generic;
using Assets.Game.Scripts.Tools;
using UnityEngine;

namespace Assets.Game.Scripts.Services
{
    public class NodeView : MonoBehaviour
    {
        private readonly List<NeighborData> _nextNodes = new();
        private readonly List<NeighborData> _previousNodes = new();

        [SerializeField] private MeshRenderer[] _meshRenderers;
        [SerializeField] private SpriteRenderer[] _spriteRenderers;

        [field: SerializeField] public Transform TopCube { get; private set; }
        [field: SerializeField] public Transform BottomCube { get; private set; }

        public int LevelIndex { get; private set; }
        public string Name { get; private set; } = string.Empty;

        public IReadOnlyList<MeshRenderer> MeshRenderers => _meshRenderers;
        public IReadOnlyList<SpriteRenderer> SpriteRenderers => _spriteRenderers;

        public IReadOnlyList<NeighborData> NextNodes => _nextNodes;
        public IReadOnlyList<NeighborData> PreviousNodes => _previousNodes;

        public void SetData(string name, int levelIndex)
        {
            name.ThrowIfNull();
            levelIndex.ThrowIfNegative();

            if (string.IsNullOrEmpty(Name) == false)
            {
                return;
            }

            Name = name;
            LevelIndex = levelIndex;
        }

        public void AddNextNode(NodeView nodeView, LineRenderer line)
        {
            _nextNodes.Add(new(nodeView, line));
        }

        public void AddPreviousNode(NodeView previousNode, LineRenderer line)
        {
            _previousNodes.Add(new(previousNode, line));
        }

        public readonly struct NeighborData
        {
            public readonly NodeView NodeView;
            public readonly LineRenderer Line;

            public NeighborData(NodeView nodeView, LineRenderer line)
            {
                NodeView = nodeView.ThrowIfNull();
                Line = line.ThrowIfNull();
            }
        }
    }
}
