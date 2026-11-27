using System;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Tools;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.Services
{
    [Preserve]
    public class ProgressSaver
    {
        private readonly SaveData _saveData;

        public ProgressSaver(SaveData saveData)
        {
            _saveData = saveData.ThrowIfNull();
        }

        public void SaveSelectedLevelIndex(int index)
        {
            index.ThrowIfNegative();

            _saveData.Saves.SelectedLevelIndex = index;
            _saveData.MarkDirty();
        }

        public void AddSmashedBricksCount(int count)
        {
            count.ThrowIfNegative();

            _saveData.Saves.BricksSmashCount += count;
            _saveData.MarkDirty();
        }

        public void CompleteLevel()
        {
            int levelIndex = _saveData.SelectedLevelIndex;
            int nextLevelIndex = levelIndex + 1;

            LevelData[] levelData = _saveData.Saves.LevelData;
            levelData[levelIndex].IsCompleted = true;

            if (nextLevelIndex < levelData.Length)
            {
                levelData[nextLevelIndex].IsOpen = true;
            }

            _saveData.MarkDirty();
        }

        public void AddMoney(int money)
        {
            money.ThrowIfNegative();

            _saveData.Saves.MoneyCount+= money;

            _saveData.MarkDirty();
        }
    }
}
