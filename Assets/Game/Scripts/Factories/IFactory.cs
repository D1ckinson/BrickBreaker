using UnityEngine;

namespace Assets.Game.Scripts.Factories
{
    public interface IFactory<T> 
        where T : Component
    {
        T Create();
    }
}
