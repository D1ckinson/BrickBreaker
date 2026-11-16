using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.Services
{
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

            foreach (NeighborData neighbor in nodeView.PreviousNodes)
            {
                int previousIndex = neighbor.NodeView.LevelIndex;
                PaintRenderer(neighbor.Line, GetColor(levelIndex, previousIndex));
            }
        }

        private Color GetColor(params int[] levelIndex)
        {
            foreach (int index in levelIndex)
            {
                if (_saveData.LevelData[index].IsCompleted == false)
                {
                    return _settings.NotCompleteColor;
                }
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
}
