using System;
using Assets.Game.Scripts.Extensions;
using Assets.Game.Scripts.Tools;
using DG.Tweening;
using UnityEngine;

namespace Assets.Game.Scripts.UI.Elements
{
    public class PaddleShopItem : MonoBehaviour
    {
        [SerializeField][Min(0f)] private float _moveDuration = 0.4f;
        [SerializeField][Min(0f)] private float _rotateDuration = 1f;
        [SerializeField][Range(-360f, 360f)] private float _rotationZ = 90f;

        private Tween _tween;
        private Transform _paddle;
        private Quaternion _defaultRotation;

        private void OnDestroy()
        {
            _tween?.Kill();
        }

        public void SetPaddle(Transform paddle)
        {
            _paddle = paddle.ThrowIfNull();

            _paddle.SetParent(this);
            _paddle.localPosition = Vector3.zero;
            _paddle.rotation = Quaternion.Euler(0f, 0f, _rotationZ);
            _defaultRotation = _paddle.rotation;
        }

        public void ResetRotation()
        {
            _paddle.SetParent(this);

            _tween?.Kill();
            _tween = DOTween.Sequence()
                .Append(_paddle.DOLocalMove(Vector3.zero, _moveDuration))
                .Join(_paddle.DORotate(_defaultRotation.eulerAngles, _rotateDuration));
        }

        public void Rotate(Transform at)
        {
            _paddle.SetParent();

            _tween?.Kill();
            _tween = _paddle.DOMove(at.position, _moveDuration)
                .OnComplete(StartRotation);
        }

        private void StartRotation()
        {
            _tween?.Kill();
            _tween = _paddle.DORotate(new(0f, 360f, _rotationZ), _rotateDuration, RotateMode.FastBeyond360)
                .SetEase(Ease.Linear)
                .SetLoops(-1);
        }
    }
}
