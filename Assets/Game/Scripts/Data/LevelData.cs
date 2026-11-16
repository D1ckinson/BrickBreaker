using System;

namespace Assets.Game.Scripts.Data
{
    [Serializable]
    public class LevelData : IReadOnlyLevelData
    {
        public bool IsOpen;
        public bool IsCompleted;

        bool IReadOnlyLevelData.IsOpen => IsOpen;
        bool IReadOnlyLevelData.IsCompleted => IsCompleted;
    }
}
