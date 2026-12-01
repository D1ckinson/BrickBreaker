using System.Collections.Generic;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.UI.Elements;
using AYellowpaper.SerializedCollections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.UI.Windows
{
    public class MenuHUD : Window
    {
        [SerializeField] private SerializedDictionary<MenuTab, Button> _tabButtons;

        [field: SerializeField] public HorizontalDragReader DragReader { get; private set; }

        [field: SerializeField] public RectTransform ShopView { get; private set; }
        [field: SerializeField] public RectTransform TabsGroup { get; private set; }

        [field: SerializeField] public TMP_Text MoneyValueText { get; private set; }
        [field: SerializeField] public TMP_Text PaddlePriceText { get; private set; }
        [field: SerializeField] public TMP_Text PaddlePassiveDescriptionText { get; private set; }

        [field: SerializeField] public Button BackButton { get; private set; }
        [field: SerializeField] public Button CloseButton { get; private set; }
        [field: SerializeField] public Button BuyPaddleButton { get; private set; }
        [field: SerializeField] public Button SelectPaddleButton { get; private set; }

        [field: SerializeField] public Transform RaycastBlock { get; private set; }
        [field: SerializeField] public Transform BallShopParent { get; private set; }
        [field: SerializeField] public Transform PaddleShopView { get; private set; }
        [field: SerializeField] public Transform PaddleActiveChoseMark { get; private set; }

        public IReadOnlyDictionary<MenuTab, Button> TabButtons => _tabButtons;
    }
}
