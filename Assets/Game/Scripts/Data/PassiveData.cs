using System;
using Assets.Game.Scripts.Enums;
using UnityEngine;

namespace Assets.Game.Scripts.Data
{
    [Serializable]
    public class PassiveData
    {
        [field: SerializeField] public PlatformPassive PlatformPassive { get; private set; }
        [field: SerializeField][field: Min(0f)] public float PassiveValue { get; private set; }
    }
}
