using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Core;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.Services
{
    [Preserve]
    public class LevelsGraphViewBuilder
    {
        private readonly LevelsGraphViewBuilderSettings _settings;
        private readonly ISaveData _saveData;

        public LevelsGraphViewBuilder(GameConfig settings, ISaveData saveData)
        {
            _settings = settings.LevelsGraphViewBuilderSettings;
            _saveData = saveData;
        }

        public void Build(Transform parent)
        {
            // 1. Группируем уровни по номеру (слой за слоем)
            var layers = _saveData.LevelData
                .GroupBy(level => level.Number)
                .OrderBy(group => group.Key)
                .Select(group => group.ToList())
                .ToList();

            // Словарь для хранения созданных View (чтобы потом рисовать линии)
            var nodeViews = new Dictionary<IReadOnlyLevelData, NodeView>();

            // 2. Создаем узлы и расставляем их
            for (int i = 0; i < layers.Count; i++)
            {
                var layer = layers[i];
                float yPos = i * _settings.NodeOffset.y; // Высота зависит от слоя

                for (int j = 0; j < layer.Count; j++)
                {
                    var levelData = layer[j];
                    int countInLayer = layer.Count;

                    // Вычисляем X: центрируем слой
                    float xPos = (j - (countInLayer - 1) / 2f) * _settings.NodeOffset.x;

                    Vector3 spawnPos = new Vector3(xPos, yPos, 0f);
                    NodeView view = UnityEngine.Object.Instantiate(_settings.ViewPrefab, spawnPos, Quaternion.identity, parent);

                    // Красим сам узел (внутри NodeView)
                    view.SetCompletedState(levelData.IsCompleted);

                    nodeViews.Add(levelData, view);
                }
            }

            // 3. Соединяем слои линиями
            for (int i = 0; i < layers.Count - 1; i++)
            {
                var currentLayer = layers[i];
                var nextLayer = layers[i + 1];

                int n = currentLayer.Count;
                int m = nextLayer.Count;

                for (int a = 0; a < n; a++)
                {
                    var currentNodeData = currentLayer[a];
                    var currentNodeView = nodeViews[currentNodeData];

                    // Вычисляем диапазон связей в следующем слое
                    int startIndex = Mathf.FloorToInt((float)a * m / n);
                    int endIndex = Mathf.CeilToInt((float)(a + 1) * m / n) - 1;

                    for (int b = startIndex; b <= endIndex; b++)
                    {
                        var nextNodeData = nextLayer[b];
                        var nextNodeView = nodeViews[nextNodeData];

                        // Логика цвета: если ОБА узла пройдены, линия красная. 
                        // Если нет - стандартная (например, синяя).
                        bool isLineCompleted = currentNodeData.IsCompleted && nextNodeData.IsCompleted;
                        Color lineColor = isLineCompleted ? _settings.CompletedLineColor : _settings.DefaultLineColor;

                        currentNodeView.AddNeighbor(nextNodeView, lineColor, _settings.LineOffset);
                    }
                }
            }
        }
    }

    [Serializable]
    public class LevelsGraphViewBuilderSettings
    {
        [field: SerializeField] public Vector2 NodeOffset { get; private set; }
        [field: SerializeField] public NodeView ViewPrefab { get; private set; }

        [field: SerializeField] public Color DefaultLineColor { get; private set; } = Color.cyan;
        [field: SerializeField] public Color CompletedLineColor { get; private set; } = Color.red;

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

    }

    [Serializable]
    public class NodePainterSettings
    {
        [field: SerializeField] public Color CompleteColor { get; private set; }
        [field: SerializeField] public Color NotCompleteColor { get; private set; }
    }
}
