using System;
using Assets.Game.Scripts.Generated;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting;

namespace Assets.Game.Scripts.Services
{
    [Preserve]
    public class InputReader : IReadOnlyInputReader, IDisposable
    {
        private readonly PlayerControls _inputs = new();

        private Vector2 _pointerPosition;

        public event Action<Vector2> Click;
        public event Action<Vector2> Dragging;
        public event Action<Vector2> Hovering;

        public void Enable()
        {
            Subscribe();
            _inputs.Enable();
        }

        public void Disable()
        {
            Unsubscribe();
            _inputs.Disable();
        }

        public void Dispose()
        {
            Unsubscribe();

            _inputs?.Disable();
            _inputs?.Dispose();

            Click = null;
            Dragging = null;
            Hovering = null;
        }

        private void Subscribe()
        {
            _inputs.Actionmap.Drag.canceled += OnDrag;
            _inputs.Actionmap.Drag.performed += OnDrag;

            _inputs.Actionmap.Click.canceled += OnClickCanceled;
            _inputs.Actionmap.Click.performed += OnClickPerformed;

            _inputs.Actionmap.Hover.performed += OnHoverPerformed;
        }

        private void Unsubscribe()
        {
            _inputs.Actionmap.Drag.canceled -= OnDrag;
            _inputs.Actionmap.Drag.performed -= OnDrag;

            _inputs.Actionmap.Click.canceled -= OnClickCanceled;
            _inputs.Actionmap.Click.performed -= OnClickPerformed;

            _inputs.Actionmap.Hover.performed -= OnHoverPerformed;
        }

        private void OnDrag(InputAction.CallbackContext context)
        {
            Vector2 delta = context.ReadValue<Vector2>();

            Dragging?.Invoke(delta);
        }

        private void OnHoverPerformed(InputAction.CallbackContext context)
        {
            Vector2 position = context.ReadValue<Vector2>();

            Hovering?.Invoke(position);
        }

        private void OnClickCanceled(InputAction.CallbackContext _)
        {
            Click?.Invoke(_pointerPosition);
            _pointerPosition = Vector2.zero;
        }

        private void OnClickPerformed(InputAction.CallbackContext context)
        {
            if (_pointerPosition == Vector2.zero)
            {
                Dragging?.Invoke(Vector2.zero);
            }

            _pointerPosition = context.ReadValue<Vector2>();
        }
    }
}
