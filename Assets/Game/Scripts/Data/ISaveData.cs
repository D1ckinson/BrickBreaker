namespace Assets.Game.Scripts.Data
{
    public interface ISaveData
    {
        int BallIndex { get; }
        int MoneyCount { get; }
        int PaddleIndex { get; }
        int BricksSmashCount { get; }
        int SelectedLevelIndex { get; }
        int FirstLockLevelIndex { get; }

        bool IsSFXEnable { get; }
        bool IsMusicEnable { get; }

        IReadOnlyLevelData[] LevelData { get; }
    }
}
