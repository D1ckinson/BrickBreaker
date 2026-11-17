using System;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Windows;
using Assets.Game.Scripts.Views;

namespace Assets.Game.Scripts.UI.Presenters
{
    public class LevelPreviewWindowPresenter : IDisposable
    {
        private NodeView _node;
        private LevelPreviewWindow _window;

        public event Action<int> PlayPressed;

        public void View(LevelPreviewWindow window)
        {
            window.ThrowIfNull();

            Unsubscribe();

            _window = window;
            _window.Disable();

            Subscribe();
        }

        public void View(NodeView node)
        {
            _node = node.ThrowIfNull();

            _window.Enable();
            _window.LevelNameText.SetText(node.Name);
        }

        public void Dispose()
        {
            Unsubscribe();

            _window = null;
            PlayPressed = null;
        }

        private void Unsubscribe()
        {
            if (_window == null)
            {
                return;
            }

            _window.CloseButton.Unsubscribe(OnCloseButtonClicked);
            _window.StartButton.Unsubscribe(OnStartButtonClicked);
        }

        private void Subscribe()
        {
            _window.CloseButton.Subscribe(OnCloseButtonClicked);
            _window.StartButton.Subscribe(OnStartButtonClicked);
        }

        private void OnStartButtonClicked()
        {
            PlayPressed?.Invoke(_node.LevelIndex);
        }

        private void OnCloseButtonClicked()
        {
            _window.Disable();
        }
    }
}
