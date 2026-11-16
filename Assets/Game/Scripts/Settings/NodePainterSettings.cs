using System;
using UnityEngine;

namespace Assets.Game.Scripts.Settings
{
    [Serializable]
    public class NodePainterSettings
    {
        [field: SerializeField]
        public Color CompleteColor { get; private set; } = Color.red;

        [field: SerializeField]
        public Color NotCompleteColor { get; private set; } = Color.blue;
    }
}
