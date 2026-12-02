using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Enums;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Elements;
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

        private readonly EconomySaver _economySaver;
        private readonly PaddleShopPresenter _paddleShop;
        private readonly ShopItemFactory _shopItemFactory;
        private readonly ISaveData _saveData;

        private readonly List<ShopItem> _shopItems = new();

        private readonly IReadOnlyList<BallConfig> _ballConfigs;

        private Tween _tween;

        private Action _unsubscribeAction;
        private Action _shopUnsubscribeAction;

        public MenuHUDPresenter(
            GameConfig gameConfig,
            EconomySaver economySaver,
            PaddleShopPresenter paddleShop,
            ShopItemFactory shopItemFactory,
            ISaveData saveData)
        {
            _saveData = saveData.ThrowIfNull();
            _paddleShop = paddleShop.ThrowIfNull();
            _economySaver = economySaver.ThrowIfNull();
            _shopItemFactory = shopItemFactory.ThrowIfNull();
            gameConfig.ThrowIfNull();

            _ballConfigs = gameConfig.BallConfigs;

            _paddleShop.MoneyChanged += UpdateMoney;
        }

        public event Action TabOpened;
        public event Action TabClosed;
        public event Action BackButtonClicked;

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
            UpdateMoney();
            _paddleShop.View(Window);
            Window.CloseButton.Disable();
            Window.RaycastBlock.Disable();
        }

        protected override void OnStopView()
        {
            _tween?.Kill();
            _paddleShop.StopView();
        }

        protected override void OnDispose()
        {
            OnStopView();
            _paddleShop.MoneyChanged -= UpdateMoney;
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
                    Window.CloseButton.Enable();
                    Window.RaycastBlock.Enable();
                    ShowTab(pair.Key);

                    TabOpened?.Invoke();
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
            TabClosed?.Invoke();
        }

        private void UpdateMoney()
        {
            Window.MoneyValueText.SetText(_saveData.MoneyCount);
        }

        private void SetShopPosition(float positionX)
        {
            Vector2 shopViewPosition = Window.ShopView.anchoredPosition;

            if (Mathf.Approximately(shopViewPosition.x, positionX))
            {
                return;
            }

            _tween?.Kill();
            _tween = Window.ShopView
                .DOAnchorPos(new(positionX, shopViewPosition.y), ShowDuration)
                .SetLink(Window.ShopView.gameObject);
        }

        private void OnBackButtonClick()
        {
            BackButtonClicked?.Invoke();
        }

        private void ShowTab(MenuTab tab)
        {
            SetShopPosition(0f);

            switch (tab)
            {
                case MenuTab.Balls:
                    FillBallsShop();
                    break;

                case MenuTab.Paddles:
                    ShowPaddleShop();
                    break;

                case MenuTab.Powerups:
                    break;

                case MenuTab.None:
                default:
                    throw new ArgumentException();
            }
        }

        private void ShowPaddleShop()
        {
            ClearShopItems();
            _paddleShop.Show();
        }

        private void FillBallsShop()
        {
            ClearShopItems();
            _paddleShop.Hide();

            Transform shopParent = Window.BallShopParent;

            for (int i = 0; i < _ballConfigs.Count; i++)
            {
                BallShopItem shopItem = _shopItemFactory.Create(shopParent);
                BallConfig ballConfig = _ballConfigs[i];

                int index = i;
                int unlockPrice = ballConfig.UnlockPrice;

                shopItem.ShopIcon.sprite = ballConfig.Icon;
                shopItem.PriceText.SetText(unlockPrice);
                shopItem.ChoseMark.SetActive(_saveData.BallIndex == i);
                shopItem.LockView.SetActive(_saveData.IsBallUnlock[i] == false);

                shopItem.UnlockButton.Subscribe(Unlock);
                shopItem.SelectButton.Subscribe(SetBall);

                _shopItems.Add(shopItem);
                _shopUnsubscribeAction += Unsubscribe;

                void Unlock()
                {
                    UnlockBall(index, unlockPrice);
                    shopItem.LockView.Disable();
                }

                void SetBall()
                {
                    _economySaver.SetBall(index);
                    _shopItems.ForEach(item => item.ChoseMark.Disable());
                    _shopItems[index].ChoseMark.Enable();
                }

                void Unsubscribe()
                {
                    if (shopItem == null)
                    {
                        return;
                    }

                    shopItem.UnlockButton.Unsubscribe(Unlock);
                    shopItem.SelectButton.Unsubscribe(SetBall);
                }
            }
        }

        private void ClearShopItems()
        {
            _shopUnsubscribeAction?.Invoke();

            foreach (ShopItem item in _shopItems)
            {
                if (item != null)
                {
                    item.DestroyGameObject();
                }
            }

            _shopItems.Clear();
        }

        private void UnlockBall(int index, int unlockPrice)
        {
            if (_economySaver.TrySpendMoney(unlockPrice) == false)
            {
                return;
            }

            _economySaver.UnlockBall(index);
            UpdateMoney();
        }
    }
}
