namespace Assets.Game.Scripts.Core
{
    public interface ISaveData
    {
        int MoneyCount { get; }
        int BricksSmashCount { get; }

        bool IsSFXEnable { get; }
        bool IsMusicEnable { get; }

        IReadOnlyLevelData[] LevelData { get; }
    }
}
