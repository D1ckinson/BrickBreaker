using System;
using Assets.Game.Scripts.Enums;
using UnityEngine;

namespace Assets.Game.Scripts.UI.Elements
{
    public class GameCanvas : MonoBehaviour
    {
        [field: SerializeField] public Transform Main { get; private set; }
        [field: SerializeField] public Transform MenuHud { get; private set; }

        public Transform GetParent(WindowLayer layer)
        {
            return layer switch
            {
                WindowLayer.None => throw new ArgumentException(),
                WindowLayer.Main => Main,
                WindowLayer.MenuHud => MenuHud,
                _ => throw new ArgumentException(),
            };
        }
    }
}
