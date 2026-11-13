using System;
using Assets.Game.Scripts.Core;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Windows;

namespace Assets.Game.Scripts.UI.Presenters
{
    public class MenuWindowPresenter
    {
        private readonly ISaveData _saveData;

        private MenuWindow _window;

        public MenuWindowPresenter(ISaveData saveData)
        {
            _saveData = saveData.ThrowIfNull();
        }

        public event Action PlayButtonClicked;
        public event Action SettingsButtonClicked;

        public void View(MenuWindow window)
        {
            window.ThrowIfNull();

            Unsubscribe();

            _window = window;
            _window.Enable();
            _window.BricksSmashedValueText.SetText(_saveData.BricksSmashCount);

            Subscribe();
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

        private void Subscribe()
        {
            _window.PlayButton.Subscribe(OnPlayButtonClick);
            _window.SettingsButton.Subscribe(OnSettingsButtonClick);
        }

        private void Unsubscribe()
        {
            if (_window == null)
            {
                return;
            }

            _window.PlayButton.Unsubscribe(OnPlayButtonClick);
            _window.SettingsButton.Unsubscribe(OnSettingsButtonClick);
        }

        private void OnPlayButtonClick()
        {
            PlayButtonClicked?.Invoke();
        }

        private void OnSettingsButtonClick()
        {
            SettingsButtonClicked?.Invoke();
        }
    }
}
