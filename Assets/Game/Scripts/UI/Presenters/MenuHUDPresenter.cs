using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Windows;
using UnityEngine.Scripting;
using UnityEngine.UI;

namespace Assets.Game.Scripts.UI.Presenters
{
    [Preserve]
    public class MenuHUDPresenter : WindowPresenter<MenuHUD>
    {
        private readonly ISaveData _saveData;

        private Action _unsubscribeAction;

        public MenuHUDPresenter(ISaveData saveData)
        {
            _saveData = saveData.ThrowIfNull();
        }

        public event Action BackButtonClicked;
        public event Action<MenuTab> TabClicked;

        public void Update()
        {
            Window.MoneyValueText.SetText(_saveData.MoneyCount);
        }

        public void ShowBackButton()
        {
            Window.BackButton.Enable();
        }

        public void HideBackButton()
        {
            Window.BackButton.Disable();
        }

        protected override void OnView()
        {
            Update();
        }

        protected override void OnStopView()
        {
            Unsubscribe();
        }

        protected override void Subscribe()
        {
            Window.BackButton.Subscribe(OnBackButtonClicked);

            foreach (KeyValuePair<MenuTab, Button> pair in Window.TabButtons)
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

        protected override void Unsubscribe()
        {
            if (Window != null)
            {
                Window.BackButton.Unsubscribe(OnBackButtonClicked);
            }

            _unsubscribeAction?.Invoke();
            _unsubscribeAction = null;
        }

        private void OnBackButtonClicked()
        {
            BackButtonClicked?.Invoke();
        }
    }
}
