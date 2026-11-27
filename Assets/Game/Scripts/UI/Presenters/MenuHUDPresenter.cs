using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Windows;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Scripting;
using UnityEngine.UI;

namespace Assets.Game.Scripts.UI.Presenters
{
    [Preserve]
    public class MenuHUDPresenter : WindowPresenter<MenuHUD>
    {
        private const float ShowDuration = 0.5f;

        private readonly ISaveData _saveData;

        private Tween _tween;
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
            Window.CloseButton.Disable();
            Window.RaycastBlock.Disable();
        }

        protected override void OnStopView()
        {
            _tween?.Kill();
        }

        protected override void OnDispose()
        {
            OnStopView();
        }

        protected override void Subscribe()
        {
            Window.BackButton.Subscribe(OnBackButtonClick);
            Window.CloseButton.Subscribe(OnCloseButtonClick);

            foreach (KeyValuePair<MenuTab, Button> pair in Window.TabButtons)
            {
                Button button = pair.Value;
                button.Subscribe(OnTabClicked);

                _unsubscribeAction += Unsubscribe;

                void OnTabClicked()
                {
                    TabClicked?.Invoke(pair.Key);

                    Window.CloseButton.Enable();
                    Window.RaycastBlock.Enable();
                    ShowTab(pair.Key);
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
                Window.BackButton.Unsubscribe(OnBackButtonClick);
                Window.CloseButton.Unsubscribe(OnCloseButtonClick);
            }

            _unsubscribeAction?.Invoke();
            _unsubscribeAction = null;
        }

        private void OnCloseButtonClick()
        {
            Window.CloseButton.Disable();
            Window.RaycastBlock.Disable();
            float positionX = Window.ShopView.rect.width - Window.TabsGroup.rect.width;

            SetShopPosition(positionX);
        }

        private void SetShopPosition(float positionX)
        {
            Vector2 shopViewPosition = Window.ShopView.anchoredPosition;

            if (Mathf.Approximately(shopViewPosition.x, positionX))
            {
                return;
            }

            _tween?.Kill();
            _tween = Window.ShopView.DOAnchorPos(new(positionX, shopViewPosition.y), ShowDuration);
        }

        private void OnBackButtonClick()
        {
            BackButtonClicked?.Invoke();
        }

        private void ShowTab(MenuTab tab)
        {
            SetShopPosition(0f);
        }
    }
}
