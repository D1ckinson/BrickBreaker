using System.Collections.Generic;
using Assets.Game.Scripts.Bonuses;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Enums;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Assets.Game.Scripts.Core
{
    public class BonusDebugSpawner : MonoBehaviour
    {
        [SerializeField] private TMP_Dropdown _dropdown;
        [SerializeField] private Button _spawnButton;

        private readonly List<Bonus> _available = new();

        private BonusDropService _bonusDrop;
        private BonusConfig _config;

        private void Start()
        {
            ResolveServices();

            if (_bonusDrop == null || _config == null)
            {
                Debug.LogError("BonusDebugSpawner: GameLifetimeScope not found or services missing");

                if (_spawnButton != null)
                {
                    _spawnButton.interactable = false;
                }

                return;
            }

            FillDropdown();
            _spawnButton.onClick.AddListener(OnSpawnClicked);
        }

        private void OnDestroy()
        {
            if (_spawnButton != null)
            {
                _spawnButton.onClick.RemoveListener(OnSpawnClicked);
            }
        }

        private void ResolveServices()
        {
            GameLifetimeScope scope = FindFirstObjectByType<GameLifetimeScope>(FindObjectsInactive.Include);

            if (scope == null || scope.Container == null)
            {
                return;
            }

            IObjectResolver container = scope.Container;
            container.TryResolve(out _bonusDrop);
            container.TryResolve(out _config);
        }

        private void FillDropdown()
        {
            _dropdown.ClearOptions();
            _available.Clear();

            List<string> options = new();

            foreach (Bonus bonus in _config.Settings.Keys)
            {
                _available.Add(bonus);
                options.Add(bonus.ToString());
            }

            _dropdown.AddOptions(options);
        }

        private void OnSpawnClicked()
        {
            if (_bonusDrop == null)
            {
                return;
            }

            if (_dropdown.value < 0 || _dropdown.value >= _available.Count)
            {
                return;
            }

            Bonus bonus = _available[_dropdown.value];
            _bonusDrop.SpawnDebug(bonus);
        }
    }
}
