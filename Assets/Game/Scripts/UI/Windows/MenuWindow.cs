using System.Collections.Generic;
using Assets.Game.Scripts.Enums;
using AYellowpaper.SerializedCollections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.UI.Windows
{
    public class MenuWindow : Window
    {
        [SerializeField] private SerializedDictionary<MenuTab, Button> _tabButtons;

        [field: SerializeField] public TMP_Text MoneyValueText { get; private set; }
        [field: SerializeField] public TMP_Text BricksSmashedValueText { get; private set; }

        [field: SerializeField] public Button PlayButton { get; private set; }
        [field: SerializeField] public Button SettingsButton { get; private set; }

        public IReadOnlyDictionary<MenuTab, Button> TabButtons => _tabButtons;
    }
}
