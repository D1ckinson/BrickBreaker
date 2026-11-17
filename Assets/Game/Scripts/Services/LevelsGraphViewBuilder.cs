using System.Collections.Generic;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.Services
{
    [Preserve]
    public class LevelsGraphViewBuilder
    {
        private readonly LevelsGraph _levelsGraph;
        private readonly NodePainter _nodePainter;
        private readonly LevelsGraphViewBuilderSettings _settings;

        public LevelsGraphViewBuilder(GameConfig gameConfig, NodePainter nodePainter)
        {
            gameConfig.ThrowIfNull();
            _nodePainter = nodePainter.ThrowIfNull();

            _levelsGraph = gameConfig.LevelsGraph;
            _settings = gameConfig.LevelsGraphViewBuilderSettings;
        }

        public LevelsGraphView Build()
        {
            LevelsGraphView graphView = new GameObject(nameof(LevelsGraphView))
                .AddComponent<LevelsGraphView>()
                .SetCapacity(_levelsGraph.LevelsCount);

            int levelIndex = 0;
            List<NodeView> previousNodes = new();

            for (int i = 0; i < _levelsGraph.Nodes.Count; i++)
            {
                Node node = _levelsGraph.Nodes[i];
                int levelsInRow = node.LevelConfigs.Count;
                List<NodeView> currentNodes = new(levelsInRow);

                for (int j = 0; j < levelsInRow; j++)
                {
                    LevelConfig config = node.LevelConfigs[j];
                    LevelSlot slot = new(i, j, levelsInRow);

                    NodeView nodeView = CreateNodeView(config, slot, levelIndex, graphView);
                    ConnectWithPreviousNodes(nodeView, previousNodes);

                    currentNodes.Add(nodeView);
                    graphView.AddNode(nodeView);
                    _nodePainter.Paint(nodeView);

                    levelIndex++;
                }

                previousNodes = currentNodes;
            }

            return graphView;
        }

        private NodeView CreateNodeView(
            LevelConfig config,
            LevelSlot slot,
            int levelIndex,
            Component parent)
        {
            NodeView nodeView = _settings.NodeViewPrefab.Instantiate(parent);
            nodeView.SetData(BuildLevelName(config.Prefix, slot), levelIndex);
            nodeView.SetPosition(CalculateNodePosition(slot));

            return nodeView;
        }

        private string BuildLevelName(string prefix, LevelSlot slot)
        {
            char suffix = slot.LevelsInRow > 1 ? (char)('a' + slot.LevelOffset) : ' ';

            return $"{prefix}{slot.NodeIndex + 1}{suffix}";
        }

        private Vector3 CalculateNodePosition(LevelSlot slot)
        {
            Vector2 offset = _settings.NodeOffset;
            float startX = -(slot.LevelsInRow - 1) * offset.x / 2f;

            float positionX = startX + (offset.x * slot.LevelOffset);
            float positionZ = offset.y * slot.NodeIndex;

            return new(positionX, 0f, positionZ);
        }

        private void ConnectWithPreviousNodes(NodeView nodeView, List<NodeView> previousNodes)
        {
            foreach (NodeView previousNode in previousNodes)
            {
                if (ShouldConnect(previousNode, nodeView) == false)
                {
                    continue;
                }

                LineRenderer line = CreateConnectionLine(previousNode, nodeView);
                previousNode.AddNextNode(nodeView, line);
                nodeView.AddPreviousNode(previousNode, line);
            }
        }

        private bool ShouldConnect(NodeView from, NodeView to)
        {
            float difference = Mathf.Abs(from.transform.position.x - to.transform.position.x);

            return difference <= _settings.NodeOffset.x / 2f;
        }

        private LineRenderer CreateConnectionLine(NodeView from, NodeView to)
        {
            Vector3 fromPosition = from.transform.position;
            Vector3 toPosition = to.transform.position;
            Vector3 direction = (toPosition - fromPosition).normalized;

            Vector3 offset = direction * _settings.LineOffset;
            Vector3 startPosition = fromPosition + offset;
            Vector3 endPosition = toPosition - offset;

            LineRenderer line = _settings.LinePrefab.Instantiate();
            line.SetPosition(0, startPosition);
            line.SetPosition(1, endPosition);

            return line;
        }

        private readonly struct LevelSlot
        {
            public readonly int NodeIndex;
            public readonly int LevelOffset;
            public readonly int LevelsInRow;

            public LevelSlot(int nodeIndex, int levelOffset, int levelsInRow)
            {
                NodeIndex = nodeIndex;
                LevelOffset = levelOffset;
                LevelsInRow = levelsInRow;
            }
        }
    }
}
