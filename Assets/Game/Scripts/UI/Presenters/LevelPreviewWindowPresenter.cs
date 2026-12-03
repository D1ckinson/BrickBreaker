using System;
using System.Collections.Generic;
using Assets.Game.Scripts.Configs;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Elements;
using Assets.Game.Scripts.UI.Windows;
using Assets.Game.Scripts.Views;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.UI.Presenters
{
    [Preserve]
    public class LevelPreviewWindowPresenter : WindowPresenter<LevelPreviewWindow>
    {
        private readonly LevelPreview _levelPreviewPrefab;
        private readonly IReadOnlyList<LevelCubes> _levelCubes;

        private NodeView _node;
        private LevelPreview _levelPreview;

        public LevelPreviewWindowPresenter(GameConfig gameConfig)
        {
            gameConfig.ThrowIfNull();

            _levelCubes = gameConfig.LevelCubes;
            _levelPreviewPrefab = gameConfig.LevelPreview;
        }

        public event Action<int> PlayPressed;

        public void View(NodeView node)
        {
            _node = node.ThrowIfNull();

            Window.Enable();
            Window.LevelNameText.SetText(node.Name);

            if (_levelPreview == null)
            {
                _levelPreview = _levelPreviewPrefab.Instantiate();
            }

            _levelPreview.View(_levelCubes[_node.LevelIndex]);
        }

        protected override void OnView()
        {
            Window.Disable();
        }

        protected override void Subscribe()
        {
            Window.CloseButton.Subscribe(OnCloseButtonClicked);
            Window.StartButton.Subscribe(OnStartButtonClicked);
        }

        protected override void Unsubscribe()
        {
            if (Window == null)
            {
                return;
            }

            Window.CloseButton.Unsubscribe(OnCloseButtonClicked);
            Window.StartButton.Unsubscribe(OnStartButtonClicked);
        }

        protected override void OnDispose()
        {
            PlayPressed = null;
        }

        private void OnStartButtonClicked()
        {
            PlayPressed?.Invoke(_node.LevelIndex);
        }

        private void OnCloseButtonClicked()
        {
            Window.Disable();
        }
    }
}
