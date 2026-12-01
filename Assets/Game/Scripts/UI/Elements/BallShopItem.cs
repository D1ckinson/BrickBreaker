using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.UI.Elements
{
    public class BallShopItem : ShopItem
    {
        [field: SerializeField] public Image ShopIcon { get; private set; }
        [field: SerializeField] public TMP_Text PriceText { get; private set; }
        [field: SerializeField] public Transform LockView { get; private set; }
        [field: SerializeField] public Button SelectButton { get; private set; }
    }
}
