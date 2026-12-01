using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Data;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Services;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Elements;
using Assets.Game.Scripts.UI.Windows;
using Assets.Game.Scripts.Views;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.UI.Presenters
{
    [Preserve]
    public class PaddleShopPresenter
    {
        private const float PaddleOffset = 2f;

        private readonly EconomySaver _economySaver;
        private readonly PaddleShopView _shopPrefab;
        private readonly PaddleShopItem _itemPrefab;
        private readonly ISaveData _saveData;

        private readonly List<PaddleShopItem> _items = new();
        private readonly IReadOnlyList<PaddleConfig> _configs;

        private int _index = -1;
        private MenuHUD _window;
        private PaddleShopView _shopView;

        public PaddleShopPresenter(GameConfig gameConfig, EconomySaver economySaver, ISaveData saveData)
        {
            gameConfig.ThrowIfNull();
            _saveData = saveData.ThrowIfNull();
            _economySaver = economySaver.ThrowIfNull();

            _configs = gameConfig.PaddleConfigs;
            _shopPrefab = gameConfig.PaddleShopView;
            _itemPrefab = gameConfig.PaddleShopItem;
        }

        public event Action MoneyChanged;

        public void View(MenuHUD window)
        {
            StopView();
            _window = window.ThrowIfNull();

            _shopView = _shopPrefab.Instantiate();
            _shopView.Disable();

            FillItems();
            Select(0);

            _window.BuyPaddleButton.Subscribe(OnBuy);
            _window.SelectPaddleButton.Subscribe(OnSelect);
            _window.DragReader.Dragged += OnDragged;
        }

        public void StopView()
        {
            if (_window != null)
            {
                _window.BuyPaddleButton.Unsubscribe(OnBuy);
                _window.SelectPaddleButton.Unsubscribe(OnSelect);
                _window.DragReader.Dragged -= OnDragged;
            }

            foreach (PaddleShopItem item in _items)
            {
                if (item != null)
                {
                    item.DestroyGameObject();
                }
            }

            _items.Clear();

            if (_shopView != null)
            {
                _shopView.DestroyGameObject();
            }

            _shopView = null;
            _window = null;
            _index = -1;
        }

        public void Show()
        {
            if (_shopView == null || _window == null)
            {
                return;
            }

            _shopView.Enable();
            _window.PaddleShopView.Enable();
        }

        public void Hide()
        {
            if (_shopView != null)
            {
                _shopView.Disable();
            }

            if (_window != null)
            {
                _window.PaddleShopView.Disable();
            }
        }

        private void FillItems()
        {
            Transform parent = _shopView.PaddleContainer;

            for (int i = 0; i < _configs.Count; i++)
            {
                Paddle paddle = _configs[i].Prefab.Instantiate();
                PaddleShopItem item = _itemPrefab.Instantiate(parent);

                item.transform.localPosition = new Vector3(i * PaddleOffset, 0f, 0f);
                item.SetPaddle(paddle.transform);
                _items.Add(item);
            }
        }

        private void OnBuy()
        {
            if (_economySaver.TrySpendMoney(_configs[_index].UnlockPrice) == false)
            {
                return;
            }

            _economySaver.UnlockPaddle(_index);
            Refresh();
            MoneyChanged?.Invoke();
        }

        private void OnSelect()
        {
            _economySaver.SetPaddle(_index);
            Refresh();
        }

        private void OnDragged(float deltaX)
        {
            if (_shopView == null)
            {
                return;
            }

            Transform container = _shopView.PaddleContainer;
            Vector3 position = container.position + deltaX * Vector3.left;

            int lastIndex = _configs.Count - 1;
            position.x = Mathf.Clamp(position.x, 0f, lastIndex * PaddleOffset);
            container.position = position;

            int index = Mathf.Clamp(Mathf.RoundToInt(position.x / PaddleOffset), 0, lastIndex);

            if (index != _index)
            {
                Select(index);
            }
        }

        private void Select(int index)
        {
            if (index != _index)
            {
                if (_index >= 0)
                {
                    _items[_index].ResetRotation();
                }

                _index = index;
                _items[_index].Rotate(_shopView.SelectedPaddlePoint);
            }

            Refresh();
        }

        private void Refresh()
        {
            PaddleConfig config = _configs[_index];
            bool isUnlock = _saveData.IsPaddleUnlock[_index];
            bool isActive = _index == _saveData.PaddleIndex;

            _window.PaddleActiveChoseMark.SetActive(isActive);
            _window.PaddlePriceText.SetText(config.UnlockPrice);
            _window.BuyPaddleButton.SetActive(isUnlock == false);
            _window.PaddlePassiveDescriptionText.SetText(config.PassiveDescription);
            _window.SelectPaddleButton.SetActive(isUnlock && isActive == false);
        }
    }
}
