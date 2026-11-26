using System;
using Assets.Game.Scripts.Bonuses;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Game.Scripts.UI.Elements
{
    public class PowerupView : MonoBehaviour, IPoolable<PowerupView>
    {
        [SerializeField] private Image _icon;
        [SerializeField] private RectTransform _fadeMask;

        private Tween _tween;
        private Vector2 _offsetMin;

        public event Action<PowerupView> Deactivated;

        private void Awake()
        {
            _offsetMin = _fadeMask.offsetMin;
        }

        private void OnDisable()
        {
            _tween?.Kill();
            Deactivated?.Invoke(this);
        }

        public void View(BonusEffect effect)
        {
            _tween?.Kill();

            _fadeMask.offsetMin = _offsetMin;
            _icon.sprite = effect.Icon;

            _tween = DOTween.To(
                () => _fadeMask.offsetMin.y,
                value => _fadeMask.offsetMin = new(_fadeMask.offsetMin.x, value),
                0f,
                effect.Duration)
                .OnComplete(this.Disable);
        }
    }
}
