using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Core;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Windows;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.UI.Presenters
{
    public class MenuWindowPresenter
    {
        private readonly ISaveData _saveData;

        public MenuWindowPresenter(ISaveData saveData)
        {
            _saveData = saveData.ThrowIfNull();
        }

        private MenuWindow _window;
        private Action _unsubscribeAction;

        public event Action PlayButtonClicked;
        public event Action SettingsButtonClicked;

        public event Action<MenuTab> TabClicked;

        public void View(MenuWindow window)
        {
            window.ThrowIfNull();

            Unsubscribe();

            _window = window;

            Update();
            Subscribe();
        }

        public void Update()
        {
            _window.MoneyValueText.SetText(_saveData.MoneyCount);
            _window.BricksSmashedValueText.SetText(_saveData.BricksSmashCount);
        }

        public void StopView()
        {
            Unsubscribe();
            _window = null;
        }

        private void Subscribe()
        {
            _window.PlayButton.Subscribe(OnPlayButtonClick);
            _window.SettingsButton.Subscribe(OnSettingsButtonClick);

            int counter = 0;//

            foreach (KeyValuePair<MenuTab, Button> pair in _window.TabButtons)
            {
                int index = counter++;//
                Button button = pair.Value;
                button.Subscribe(OnTabClicked);

                _unsubscribeAction += Unsubscribe;

                void OnTabClicked()
                {
                    TabClicked?.Invoke(pair.Key);
                }

                void Unsubscribe()
                {
                    Debug.Log(index);//
                    if (button != null)
                    {
                        button.Unsubscribe(OnTabClicked);
                    }
                }
            }
        }

        private void Unsubscribe()
        {
            if (_window != null)
            {
                _window.PlayButton.Unsubscribe(OnPlayButtonClick);
                _window.SettingsButton.Unsubscribe(OnSettingsButtonClick);
            }

            _unsubscribeAction?.Invoke();
            _unsubscribeAction = null;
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
