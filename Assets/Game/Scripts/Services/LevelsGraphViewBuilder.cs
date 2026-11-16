using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Core;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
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

        public void Build()
        {
            LevelsGraphView levelsGraphView = new GameObject(nameof(LevelsGraphView))
                .AddComponent<LevelsGraphView>();

            int levelIndex = 0;
            int levelsCount = _levelsGraph.LevelsCount;

            List<NodeView> previousNodes = new();
            Vector2 nodeOffset = _settings.NodeOffset;

            for (int i = 0; i < _levelsGraph.Nodes.Count; i++)
            {
                List<NodeView> currentNodes = new();

                LevelsGraph.Node node = _levelsGraph.Nodes[i];
                int nodeLevelsCount = node.LevelConfigs.Count;
                float startPositionX = (nodeLevelsCount - 1) * nodeOffset.x / 2f * -1f;

                for (int j = 0; j < nodeLevelsCount; j++)
                {
                    LevelConfig levelConfig = node.LevelConfigs[j];

                    int number = i + 1;
                    char suffix = levelsCount > 1 ? (char)('a' + j) : ' ';
                    string name = $"{levelConfig.Prefix}{number}{suffix}";

                    NodeView nodeView = _settings.NodeViewPrefab.Instantiate(levelsGraphView);

                    float positionX = startPositionX + (nodeOffset.x * j);
                    Vector3 position = new(positionX, 0f, nodeOffset.y * i);

                    nodeView.SetData(name, levelIndex);
                    nodeView.SetPosition(position);

                    if (previousNodes.Count > 0)
                    {
                        foreach (NodeView previousNode in previousNodes)
                        {
                            Vector3 previousPosition = previousNode.transform.position;
                            float differenceX = Mathf.Abs(previousPosition.x - position.x);

                            if (differenceX <= nodeOffset.x / 2f)
                            {
                                LineRenderer line = _settings.LinePrefab.Instantiate();

                                Vector3 direction = (position - previousPosition).normalized;
                                float offset = _settings.LineOffset;

                                Vector3 startPosition = previousPosition + (direction * offset);
                                Vector3 endPosition = position - (direction * offset);

                                line.SetPosition(0, startPosition);
                                line.SetPosition(1, endPosition);

                                previousNode.AddNextNode(nodeView, line);
                                nodeView.AddPreviousNode(previousNode, line);
                            }
                        }
                    }

                    _nodePainter.Paint(nodeView);

                    currentNodes.Add(nodeView);
                    levelsGraphView.AddNode(nodeView);
                    levelIndex++;
                }

                previousNodes = currentNodes;
            }
        }
    }

    [Serializable]
    public class LevelsGraphViewBuilderSettings
    {
        [field: SerializeField] public Vector2 NodeOffset { get; private set; }
        [field: SerializeField] public NodeView NodeViewPrefab { get; private set; }
        [field: SerializeField] public LineRenderer LinePrefab { get; private set; }

        [field: Min(0f)]
        [field: SerializeField]
        public float LineOffset { get; private set; }
    }

    [Preserve]
    public class NodeAnimator
    {

    }

    [Preserve]
    public class NodePainter
    {
        private const string ColorProperty = "_Color";

        private readonly NodePainterSettings _settings;
        private readonly MaterialPropertyBlock _properties = new();

        private readonly ISaveData _saveData;

        public NodePainter(GameConfig gameConfig, ISaveData saveData)
        {
            gameConfig.ThrowIfNull();
            _saveData = saveData.ThrowIfNull();

            _settings = gameConfig.NodePainterSettings;
        }

        public void Paint(NodeView nodeView)
        {
            nodeView.ThrowIfNull();

            int levelIndex = nodeView.LevelIndex;
            Color color = GetColor(levelIndex);

            foreach (Renderer renderer in nodeView.MeshRenderers)
            {
                PaintRenderer(renderer, color);
            }

            foreach (SpriteRenderer renderer in nodeView.SpriteRenderers)
            {
                color.a = renderer.color.a;
                renderer.color = color;
            }

            foreach (NodeView.NeighborData neighbor in nodeView.PreviousNodes)
            {
                int previousIndex = neighbor.NodeView.LevelIndex;
                PaintRenderer(neighbor.Line, GetColor(levelIndex, previousIndex));
            }
        }

        private Color GetColor(params int[] levelIndex)
        {
            foreach (int index in levelIndex)
            {
                if (_saveData.LevelData[index].IsCompleted)
                {
                    continue;
                }

                return _settings.NotCompleteColor;
            }

            return _settings.CompleteColor;
        }

        private void PaintRenderer(Renderer renderer, Color color)
        {
            renderer.GetPropertyBlock(_properties);
            _properties.SetColor(ColorProperty, color);
            renderer.SetPropertyBlock(_properties);
        }
    }

    [Serializable]
    public class NodePainterSettings
    {
        [field: SerializeField] public Color CompleteColor { get; private set; }
        [field: SerializeField] public Color NotCompleteColor { get; private set; }
    }
}
