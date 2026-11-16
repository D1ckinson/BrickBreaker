using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Windows;
using UnityEngine.UI;

namespace Assets.Game.Scripts.UI.Presenters
{
    public class MenuHUDPresenter
    {
        private readonly ISaveData _saveData;

        private MenuHUD _window;
        private Action _unsubscribeAction;

        public MenuHUDPresenter(ISaveData saveData)
        {
            _saveData = saveData.ThrowIfNull();
        }

        public event Action BackButtonClicked;

        public void View(MenuHUD window)
        {
            _window = window.ThrowIfNull();
            _window.ThrowIfNull();

            Unsubscribe();

            _window = window;
            _window.Enable();

            Update();
            Subscribe();
        }

        public event Action<MenuTab> TabClicked;

        public void Update()
        {
            _window.MoneyValueText.SetText(_saveData.MoneyCount);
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

        public void ShowBackButton()
        {
            _window.BackButton.Enable();
        }

        public void HideBackButton()
        {
            _window.BackButton.Disable();
        }

        private void OnBackButtonClicked()
        {
            BackButtonClicked?.Invoke();
        }

        private void Subscribe()
        {
            _window.BackButton.Subscribe(OnBackButtonClicked);

            foreach (KeyValuePair<MenuTab, Button> pair in _window.TabButtons)
            {
                Button button = pair.Value;
                button.Subscribe(OnTabClicked);

                _unsubscribeAction += Unsubscribe;

                void OnTabClicked()
                {
                    TabClicked?.Invoke(pair.Key);
                }

                void Unsubscribe()
                {
                    if (button != null)
                    {
                        button.Unsubscribe(OnTabClicked);
                    }
                }
            }
        }

        private void Unsubscribe()
        {
            if (_window == null)
            {
                return;
            }

            _unsubscribeAction?.Invoke();
            _unsubscribeAction = null;
        }
    }
}
