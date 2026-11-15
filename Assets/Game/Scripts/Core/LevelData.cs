using System;

namespace Assets.Game.Scripts.Core
{
    [Serializable]
    public class LevelData : IReadOnlyLevelData
    {
        public bool IsOpen;
        public bool IsCompleted;

        public int Number;
        public char Suffix;
        public string Prefix;

        bool IReadOnlyLevelData.IsOpen => IsOpen;
        bool IReadOnlyLevelData.IsCompleted => IsCompleted;

        int IReadOnlyLevelData.Number => Number;
        char IReadOnlyLevelData.Suffix => Suffix;
        string IReadOnlyLevelData.Prefix => Prefix;
    }
}
