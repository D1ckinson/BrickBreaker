using System;
using Assets.Game.Scripts.Bonuses;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Elements;
using Assets.Game.Scripts.UI.Windows;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.UI.Presenters
{
    [Preserve]
    public class GameHUDPresenter : WindowPresenter<GameHUD>
    {
        private readonly BonusConfig _bonusConfig;

        private Pool<PowerupView> _pool;

        public GameHUDPresenter(BonusConfig bonusConfig)
        {
            _bonusConfig = bonusConfig.ThrowIfNull();
        }

        public event Action PauseButtonClicked;

        public void Update(int smashedBricksCount)
        {
            smashedBricksCount.ThrowIfNegative();

            Window.BricksSmashedCountText.SetText(smashedBricksCount);
        }

        public void View(BonusEffect effect)
        {
            if (Window == null)
            {
                return;
            }

            PowerupView powerupView = _pool.Get();
            powerupView.SetParent(Window.PowerupsGroup);
            powerupView.View(effect);
        }

        protected override void OnView()
        {
            _pool?.Dispose();
            _pool = new(_bonusConfig.PowerupPrefab.Instantiate);

            Update(0);
        }

        protected override void OnDispose()
        {
            _pool?.Dispose();
        }

        private void OnPauseButtonClicked()
        {
            PauseButtonClicked?.Invoke();
        }

        protected override void Subscribe()
        {
            Window.PauseButton.Subscribe(OnPauseButtonClicked);
        }

        protected override void Unsubscribe()
        {
            if (Window != null)
            {
                Window.PauseButton.Unsubscribe(OnPauseButtonClicked);
            }
        }
    }
}
