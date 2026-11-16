using System;
using Assets.Game.Scripts.Views;
using UnityEngine;

namespace Assets.Game.Scripts.Settings
{
    [Serializable]
    public class LevelsGraphViewBuilderSettings
    {
        [field: Min(0f)]
        [field: SerializeField]
        public float LineOffset { get; private set; }

        [field: SerializeField] public Vector2 NodeOffset { get; private set; }

        [field: Space]
        [field: SerializeField] public NodeView NodeViewPrefab { get; private set; }
        [field: SerializeField] public LineRenderer LinePrefab { get; private set; }
    }
}
