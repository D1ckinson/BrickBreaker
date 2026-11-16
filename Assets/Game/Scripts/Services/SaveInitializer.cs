using System.Collections.Generic;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Core;
using Assets.Game.Scripts.Tools;
using UnityEngine.Scripting;
using YG;

namespace Assets.Game.Scripts.Services
{
    [Preserve]
    public class SaveInitializer
    {
        private readonly SaveData _saveData;
        private readonly GameConfig _gameConfig;

        public SaveInitializer(SaveData saveData, GameConfig gameConfig)
        {
            _saveData = saveData.ThrowIfNull();
            _gameConfig = gameConfig.ThrowIfNull();
        }

        public void Initialize()
        {
            SavesYG saves = _saveData.Saves;

            if (saves.IsFirstLaunch == false)
            {
                return;
            }

            LevelsGraph levelsGraph = _gameConfig.LevelsGraph;
            List<LevelData> levelData = new(levelsGraph.LevelsCount);

            for (int i = 0; i < levelsGraph.Nodes.Count; i++)
            {
                LevelsGraph.Node node = levelsGraph.Nodes[i];
                int configsCount = node.LevelConfigs.Count;

                for (int j = 0; j < configsCount; j++)
                {
                    LevelConfig levelConfig = node.LevelConfigs[j];
                    LevelData data = new()
                    {
                        IsOpen = levelConfig.IsOpen,
                    };

                    levelData.Add(data);
                }
            }

            saves.IsFirstLaunch = false;
            saves.LevelData = levelData.ToArray();

            _saveData.MarkDirty();
        }
    }
}
