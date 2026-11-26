using System;
using Assets.Game.Scripts.Bonuses;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Factories;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Elements;
using Assets.Game.Scripts.UI.Windows;

namespace Assets.Game.Scripts.UI.Presenters
{
    public class GameHUDPresenter : IDisposable
    {
        private readonly BonusConfig _bonusConfig;
        private readonly PowerupViewFactory _powerupViewFactory;

        private GameHUD _window;
        private Pool<PowerupView> _pool;

        public GameHUDPresenter(BonusConfig bonusConfig)
        {
            _bonusConfig = bonusConfig.ThrowIfNull();
            _powerupViewFactory = new(_bonusConfig.PowerupPrefab);
        }

        public event Action PauseButtonClicked;

        public void View(GameHUD window)
        {
            window.ThrowIfNull();

            Unsubscribe();

            _pool?.Dispose();
            _pool = new(_powerupViewFactory);

            _window = window;
            _window.Enable();

            Update(0);
            Subscribe();
        }

        public void Update(int smashedBricksCount)
        {
            smashedBricksCount.ThrowIfNegative();

            _window.BricksSmashedCountText.SetText(smashedBricksCount);
        }

        public void View(BonusEffect effect)
        {
            if (_window == null)
            {
                return;
            }

            PowerupView powerupView = _pool.Get();
            powerupView.SetParent(_window.PowerupsGroup);
            powerupView.View(effect);
        }

        public void StopView()
        {
            Unsubscribe();

            if (_window == null)
            {
                return;
            }

            _window.Disable();
            _window = null;
        }

        public void Dispose()
        {
            Unsubscribe();
            _pool?.Dispose();
        }

        private void OnPauseButtonClicked()
        {
            PauseButtonClicked?.Invoke();
        }

        private void Subscribe()
        {
            _window.PauseButton.Subscribe(OnPauseButtonClicked);
        }

        private void Unsubscribe()
        {
            if (_window != null)
            {
                _window.PauseButton.Unsubscribe(OnPauseButtonClicked);
            }
        }

        private class PowerupViewFactory : IFactory<PowerupView>
        {
            private readonly PowerupView _powerupViewPrefab;

            public PowerupViewFactory(PowerupView powerupViewPrefab)
            {
                _powerupViewPrefab = powerupViewPrefab;
            }

            public PowerupView Create()
            {
                return _powerupViewPrefab.Instantiate();
            }
        }
    }
}
