using System;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.UI.Windows;
using Assets.Game.Scripts.Views;

namespace Assets.Game.Scripts.UI.Presenters
{
    public class LevelPreviewWindowPresenter : WindowPresenter<LevelPreviewWindow>
    {
        private NodeView _node;

        public event Action<int> PlayPressed;

        public void View(NodeView node)
        {
            _node = node.ThrowIfNull();

            Window.Enable();
            Window.LevelNameText.SetText(node.Name);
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
