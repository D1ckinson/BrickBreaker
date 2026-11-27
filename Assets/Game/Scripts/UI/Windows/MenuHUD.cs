using System.Collections.Generic;
using Assets.Game.Scripts.Enums;
using AYellowpaper.SerializedCollections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.UI.Windows
{
    public class MenuHUD : Window
    {
        [SerializeField] private SerializedDictionary<MenuTab, Button> _tabButtons;

        [field: SerializeField] public Button BackButton { get; private set; }
        [field: SerializeField] public Button CloseButton { get; private set; }

        [field: SerializeField] public RectTransform ShopView { get; private set; }
        [field: SerializeField] public RectTransform TabsGroup { get; private set; }

        [field: SerializeField] public Transform RaycastBlock { get; private set; }
        [field: SerializeField] public Transform BallShopParent { get; private set; }

        [field: SerializeField] public TMP_Text MoneyValueText { get; private set; }

        public IReadOnlyDictionary<MenuTab, Button> TabButtons => _tabButtons;
    }
}
