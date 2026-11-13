using Assets.Game.Scripts.Enums;
using UnityEngine;

namespace Assets.Game.Scripts.UI.Windows
{
    public abstract class Window : MonoBehaviour
    {
        [field: SerializeField]
        public WindowLayer WindowLayer { get; private set; } = WindowLayer.Main;
    }
}
