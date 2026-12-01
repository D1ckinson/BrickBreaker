using System.Collections.Generic;
using Assets.Game.Scripts.UI.Elements;
using Assets.Game.Scripts.UI.Windows;
using UnityEngine;

namespace Assets.Game.Scripts.Configs
{
    [CreateAssetMenu(menuName = "Configs/UI Config")]
    public class UIConfig : ScriptableObject
    {
        [SerializeField] private Window[] _windows;

        [field: SerializeField] public GameCanvas Canvas { get; private set; }
        [field: SerializeField] public BallShopItem BallShopItem { get; private set; }

        public IReadOnlyList<Window> Windows => _windows;
    }
}
