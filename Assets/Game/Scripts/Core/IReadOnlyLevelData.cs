namespace Assets.Game.Scripts.Core
{
    public interface IReadOnlyLevelData
    {
        bool IsOpen { get; }
        bool IsCompleted { get; }
    }
}
