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
using Assets.Game.Scripts.Views;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Scripting;
using UnityEngine.UI;

namespace Assets.Game.Scripts.UI.Presenters
{
    [Preserve]
    public class MenuHUDPresenter : WindowPresenter<MenuHUD>
    {
        private const float PaddleOffset = 2f;
        private const float ShowDuration = 0.5f;

        private readonly EconomySaver _economySaver;
        private readonly ShopItemFactory _shopItemFactory;
        private readonly PaddleShopView _paddleShopViewPrefab;
        private readonly PaddleShopItem _paddleShopItemPrefab;
        private readonly ISaveData _saveData;

        private readonly List<ShopItem> _shopItems = new();
        private readonly List<PaddleShopItem> _paddleShopItems = new();

        private readonly IReadOnlyList<BallConfig> _ballConfigs;
        private readonly IReadOnlyList<PaddleConfig> _paddleConfigs;

        private int _paddleIndex;

        private Tween _tween;
        private PaddleShopView _paddleShopView;

        private Action _unsubscribeAction;
        private Action _shopUnsubscribeAction;

        public MenuHUDPresenter(
            GameConfig gameConfig,
            EconomySaver economySaver,
            ShopItemFactory shopItemFactory,
            ISaveData saveData)
        {
            _saveData = saveData.ThrowIfNull();
            _economySaver = economySaver.ThrowIfNull();
            _shopItemFactory = shopItemFactory.ThrowIfNull();
            gameConfig.ThrowIfNull();

            _ballConfigs = gameConfig.BallConfigs;
            _paddleConfigs = gameConfig.PaddleConfigs;
            _paddleShopViewPrefab = gameConfig.PaddleShopView;
            _paddleShopItemPrefab = gameConfig.PaddleShopItem;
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
            _paddleIndex = -1;

            Update();
            Window.CloseButton.Disable();
            Window.RaycastBlock.Disable();

            _paddleShopView = _paddleShopViewPrefab.Instantiate();
            _paddleShopView.Disable();

            FillPaddleShopItems();
            HighlightPaddle(0);
        }

        protected override void OnStopView()
        {
            _tween?.Kill();

            if (_paddleShopView != null)
            {
                _paddleShopView.DestroyGameObject();
            }
        }

        protected override void OnDispose()
        {
            OnStopView();
        }

        protected override void Subscribe()
        {
            Window.BackButton.Subscribe(OnBackButtonClick);
            Window.CloseButton.Subscribe(OnCloseButtonClick);
            Window.BuyPaddleButton.Subscribe(OnBuyPaddleButtonClick);
            Window.SelectPaddleButton.Subscribe(OnSelectPaddleButtonClick);

            Window.DragReader.Dragged += OnDragged;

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
                Window.BuyPaddleButton.Unsubscribe(OnBuyPaddleButtonClick);
                Window.SelectPaddleButton.Unsubscribe(OnSelectPaddleButtonClick);

                Window.DragReader.Dragged -= OnDragged;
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

        private void OnSelectPaddleButtonClick()
        {
            _economySaver.SetPaddle(_paddleIndex);
            HighlightPaddle(_paddleIndex);
        }

        private void OnBuyPaddleButtonClick()
        {
            if (_economySaver.TrySpendMoney(_paddleConfigs[_paddleIndex].UnlockPrice) == false)
            {
                return;
            }

            _economySaver.UnlockPaddle(_paddleIndex);
            HighlightPaddle(_paddleIndex);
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

            switch (tab)
            {
                case MenuTab.Balls:
                    FillBallsShop();
                    break;

                case MenuTab.Paddles:
                    FillPaddleShop();
                    break;

                case MenuTab.Powerups:
                    break;

                case MenuTab.None:
                default:
                    throw new ArgumentException();
            }
        }

        private void OnDragged(float deltaX)
        {
            Transform paddleContainer = _paddleShopView.PaddleContainer;

            Vector3 additive = deltaX * Vector3.left;
            Vector3 position = paddleContainer.position + additive;

            int lstIndex = _paddleConfigs.Count - 1;
            float max = lstIndex * PaddleOffset;

            position.x = Mathf.Clamp(position.x, 0f, max);
            paddleContainer.position = position;

            int paddleIndex = Mathf.RoundToInt(position.x / PaddleOffset);
            paddleIndex = Mathf.Clamp(paddleIndex, 0, lstIndex);

            if (paddleIndex != _paddleIndex)
            {
                HighlightPaddle(paddleIndex);
            }
        }

        private void HighlightPaddle(int paddleIndex)
        {
            if (paddleIndex != _paddleIndex)
            {
                if (_paddleIndex >= 0)
                {
                    _paddleShopItems[_paddleIndex].ResetRotation();
                }

                _paddleIndex = paddleIndex;
                _paddleShopItems[_paddleIndex].Rotate(_paddleShopView.SelectedPaddlePoint);
            }

            PaddleConfig paddleConfig = _paddleConfigs[_paddleIndex];
            bool isPaddleUnlock = _saveData.IsPaddleUnlock[_paddleIndex];
            bool isActivePaddle = _paddleIndex == _saveData.PaddleIndex;

            Window.PaddleActiveChoseMark.SetActive(isActivePaddle);
            Window.PaddlePriceText.SetText(paddleConfig.UnlockPrice);
            Window.BuyPaddleButton.SetActive(isPaddleUnlock == false);
            Window.PaddlePassiveDescriptionText.SetText(paddleConfig.PassiveDescription);
            Window.SelectPaddleButton.SetActive(isPaddleUnlock && isActivePaddle == false);
        }

        private void FillPaddleShop()
        {
            ClearShopItems();
            _paddleShopView.Enable();
            Window.PaddleShopView.Enable();
        }

        private void FillPaddleShopItems()
        {
            foreach (PaddleShopItem shopItem in _paddleShopItems)
            {
                if (shopItem != null)
                {
                    shopItem.DestroyGameObject();
                }
            }

            _paddleShopItems.Clear();
            Transform parent = _paddleShopView.PaddleContainer;

            for (int i = 0; i < _paddleConfigs.Count; i++)
            {
                PaddleConfig paddleConfig = _paddleConfigs[i];

                Paddle paddle = paddleConfig.Prefab.Instantiate();
                PaddleShopItem item = _paddleShopItemPrefab.Instantiate(parent);

                item.transform.localPosition = new(i * PaddleOffset, 0f, 0f);
                item.SetPaddle(paddle.transform);

                _paddleShopItems.Add(item);
            }
        }

        private void FillBallsShop()
        {
            ClearShopItems();
            _paddleShopView.Disable();
            Window.PaddleShopView.Disable();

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

                    shopItem.UnlockButton.Subscribe(Unlock);
                    shopItem.SelectButton.Subscribe(SetBall);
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
            if (_economySaver.TrySpendMoney(unlockPrice))
            {
                _economySaver.UnlockBall(index);
            }
        }
    }
}
