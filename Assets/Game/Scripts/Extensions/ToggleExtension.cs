using UnityEngine.Events;
using UnityEngine.UI;

namespace Assets.Game.Scripts.Extensions
{
    public static class ToggleExtension
    {
        public static void Subscribe(this Toggle toggle, UnityAction<bool> action)
        {
            toggle.onValueChanged.AddListener(action);
        }

        public static void Unsubscribe(this Toggle toggle, UnityAction<bool> action)
        {
            toggle.onValueChanged.RemoveListener(action);
        }
    }
}
