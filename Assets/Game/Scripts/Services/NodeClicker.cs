using System;
using Assets.Game.Scripts.Tools;
using Assets.Game.Scripts.Views;
using UnityEngine;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.Services
{
    [Preserve]
    public class NodeClicker : IDisposable
    {
        private readonly IReadOnlyInputReader _inputReader;

        private Camera _camera;

        public NodeClicker(IReadOnlyInputReader inputReader)
        {
            _inputReader = inputReader.ThrowIfNull();
        }

        public event Action<NodeView> NodeClicked;

        public void Enable(Camera camera)
        {
            _camera = camera.ThrowIfNull();
            _inputReader.Click += OnClick;
        }

        public void Disable()
        {
            _inputReader.Click -= OnClick;
            _camera = null;
        }

        public void Dispose()
        {
            Disable();
            NodeClicked = null;
        }

        private void OnClick(Vector2 point)
        {
            Ray ray = _camera.ScreenPointToRay(point);

            if (Physics.Raycast(ray, out RaycastHit hit) == false ||
                hit.collider.TryGetComponent(out NodeView node) == false)
            {
                return;
            }

            NodeClicked?.Invoke(node);
        }
    }
}
