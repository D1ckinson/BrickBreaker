using System.Collections.Generic;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Data;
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

            bool[] isBallUnlock = new bool[_gameConfig.BallConfigs.Count];
            bool[] isPaddleUnlock = new bool[_gameConfig.PaddleConfigs.Count];

            isBallUnlock[0] = true;
            isPaddleUnlock[0] = true;

            saves.IsBallUnlock = isBallUnlock;
            saves.IsPaddleUnlock = isPaddleUnlock;
            saves.LevelData = InitializeLevelData();

            saves.IsFirstLaunch = false;
            _saveData.MarkDirty();
        }

        private LevelData[] InitializeLevelData()
        {
            LevelsGraph levelsGraph = _gameConfig.LevelsGraph;
            List<LevelData> levelData = new(levelsGraph.LevelsCount);

            for (int i = 0; i < levelsGraph.Nodes.Count; i++)
            {
                Node node = levelsGraph.Nodes[i];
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

            return levelData.ToArray();
        }
    }
}
