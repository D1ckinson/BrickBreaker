namespace Assets.Game.Scripts.Core
{
    public interface IReadOnlyLevelData
    {
        bool IsOpen { get; }
        bool IsCompleted { get; }

        int Number { get; }
        char Suffix { get; }
        string Prefix { get; }
    }
}
