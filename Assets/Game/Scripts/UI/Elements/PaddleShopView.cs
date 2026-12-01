using UnityEngine;

namespace Assets.Game.Scripts.UI.Elements
{
    public class PaddleShopView : MonoBehaviour
    {
        [field: SerializeField] public Transform PaddleContainer { get; private set; }
        [field: SerializeField] public Transform SelectedPaddlePoint { get; private set; }
    }
}
