using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.UI.Elements
{
    public abstract class ShopItem : MonoBehaviour
    {
        [field: SerializeField] public Button UnlockButton { get; private set; }
        [field: SerializeField] public Transform ChoseMark { get; private set; }
    }
}
