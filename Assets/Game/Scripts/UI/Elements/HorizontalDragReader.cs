using System;
using Assets.Game.Scripts.Tools;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Game.Scripts.UI.Elements
{
    public class HorizontalDragReader : MonoBehaviour, IDragHandler
    {
        [SerializeField][Min(0f)] private float _dragSensitivity = 20f;

        private float _screenWidth;

        public event Action<float> Dragged;

        private void Awake()
        {
            _screenWidth = Screen.width;
        }

        public void OnDrag(PointerEventData eventData)
        {
            eventData.ThrowIfNull();

            float deltaX = eventData.delta.x / _screenWidth * _dragSensitivity;

            Dragged?.Invoke(deltaX);
        }
    }
}
