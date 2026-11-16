using System;
using UnityEngine;

namespace Assets.Game.Scripts.Services
{
    public interface IReadOnlyInputReader
    {
        event Action<Vector2> Dragging;
        event Action<Vector2> Hovering;
    }
}
