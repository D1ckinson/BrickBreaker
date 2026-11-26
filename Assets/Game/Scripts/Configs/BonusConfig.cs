using System.Collections.Generic;
using Assets.Game.Scripts.Bonuses;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.UI.Elements;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace Assets.Game.Scripts.Configs
{
    [CreateAssetMenu(menuName = "Configs/Bonus Config")]
    public class BonusConfig : ScriptableObject
    {
        [SerializeField] private SerializedDictionary<Bonus, BonusSettings> _settings;

        [field: SerializeField] public BonusPickup PickupPrefab { get; private set; }
        [field: SerializeField] public PowerupView PowerupPrefab { get; private set; }

        public IReadOnlyDictionary<Bonus, BonusSettings> Settings => _settings;
    }
}
