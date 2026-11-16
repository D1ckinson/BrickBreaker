namespace Assets.Game.Scripts.Data
{
    public interface IReadOnlyLevelData
    {
        bool IsOpen { get; }
        bool IsCompleted { get; }
    }
}
