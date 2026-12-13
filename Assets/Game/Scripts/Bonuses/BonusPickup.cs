using System;
using Assets.Game.Scripts.Components;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.Settings;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using AYellowpaper.SerializedCollections;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Assets.Game.Scripts.Bonuses
{
    public class BonusPickup : MonoBehaviour, IPoolable<BonusPickup>
    {
        [SerializeField] private Image _icon;
        [SerializeField] private Image _background;
        [SerializeField][Min(0f)] private float _speed = 2f;

        [SerializeField] private SerializedDictionary<BonusType, Color> _colors;

        private PaddleState _state;
        private BonusConfig _config;
        private ActiveEffectsService _activeEffects;

        public event Action<BonusPickup> Deactivated;

        public Bonus Bonus { get; private set; } = Bonus.None;

        [Inject]
        public void Construct(
            PaddleState state,
            BonusConfig config,
            ActiveEffectsService activeEffects)
        {
            _state = state.ThrowIfNull();
            _config = config.ThrowIfNull();
            _activeEffects = activeEffects.ThrowIfNull();
        }

        private void Update()
        {
            transform.position += _speed * Time.deltaTime * Vector3.back;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out DeathWall _))
            {
                this.Disable();

                return;
            }

            if (other.TryGetComponent(out Paddle _) == false ||
                _state.IsAuto)
            {
                return;
            }

            _activeEffects.Apply(Bonus);
            this.Disable();
        }

        private void OnDisable()
        {
            Deactivated?.Invoke(this);
        }

        public void Initialize(Bonus bonus)
        {
            Bonus = bonus.ThrowIfDefault();

            BonusSettings bonusSettings = _config.Settings[bonus];

            _icon.sprite = bonusSettings.Icon;
            _background.color = _colors[bonusSettings.Type];
        }
    }
}
