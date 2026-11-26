using System;
using UnityEngine;

namespace Assets.Game.Scripts.Data
{
    [Serializable]
    public sealed class StatValue
    {
        [field: SerializeField] public float Value { get; private set; }
        [field: SerializeField] public Vector2 Clamp { get; private set; }
    }
}
