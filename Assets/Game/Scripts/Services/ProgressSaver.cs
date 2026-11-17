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
    }
}
