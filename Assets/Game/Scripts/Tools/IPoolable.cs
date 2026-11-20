using System;

namespace Assets.Game.Scripts.Tools
{
    public interface IPoolable<T>
        where T : IPoolable<T>
    {
        event Action<T> Deactivated;
    }
}
