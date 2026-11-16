using System;

namespace Assets.Game.Scripts.Core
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
